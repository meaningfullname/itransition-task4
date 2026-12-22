using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Task4.Tests;

public class ApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private static readonly string[] Classic = ["Rock", "Paper", "Scissors"];
    private readonly HttpClient client = factory.CreateClient();

    private async Task<JsonElement> Post(string url, object body, HttpStatusCode expected = HttpStatusCode.OK)
    {
        var res = await client.PostAsJsonAsync(url, body);
        Assert.Equal(expected, res.StatusCode);
        return await res.Content.ReadFromJsonAsync<JsonElement>();
    }

    [Theory]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(7)]
    public async Task Revealed_key_matches_hmac_shown_before_the_move(int n)
    {
        var moves = new List<string>();
        while (moves.Count < n)
            moves.Add(MoveNames.Next(moves));

        var round = await Post("/api/rounds", new { moves });
        var hmac = round.GetProperty("hmac").GetString()!;
        Assert.Matches("^[0-9a-f]{64}$", hmac);

        var player = n - 1;
        var result = await Post($"/api/rounds/{round.GetProperty("id").GetString()}/play", new { move = player });
        var key = result.GetProperty("key").GetString()!;
        var index = result.GetProperty("computerIndex").GetInt32();
        var computer = result.GetProperty("computerMove").GetString()!;

        Assert.Matches("^[0-9a-f]{64}$", key);
        Assert.Equal(moves[index], computer);
        Assert.Equal(hmac, Fairness.Hmac(Convert.FromHexString(key), computer));
        Assert.Equal(Rules.Play(player, index, n).ToString().ToLowerInvariant(), result.GetProperty("outcome").GetString());
    }

    [Fact]
    public async Task Start_response_has_only_id_and_hmac()
    {
        var round = await Post("/api/rounds", new { moves = Classic });
        Assert.Equal(new[] { "hmac", "id" }, round.EnumerateObject().Select(p => p.Name).Order());
    }

    [Fact]
    public async Task Round_can_be_played_only_once()
    {
        var id = (await Post("/api/rounds", new { moves = Classic })).GetProperty("id").GetString();
        await Post($"/api/rounds/{id}/play", new { move = 1 });
        await Post($"/api/rounds/{id}/play", new { move = 2 }, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Parallel_requests_cannot_replay_a_round()
    {
        for (var i = 0; i < 100; i++)
        {
            var id = (await Post("/api/rounds", new { moves = Classic })).GetProperty("id").GetString();
            var plays = await Task.WhenAll(Enumerable.Range(0, 8).Select(n =>
                Task.Run(() => client.PostAsJsonAsync($"/api/rounds/{id}/play", new { move = n % 3 }))));
            Assert.Equal(1, plays.Count(r => r.StatusCode == HttpStatusCode.OK));
        }
    }

    [Theory]
    [InlineData("Rock,Paper")]
    [InlineData("Rock,Paper,Scissors,Fire")]
    [InlineData("Rock,Rock,Paper")]
    public async Task Bad_move_sets_are_rejected(string list)
    {
        var res = await Post("/api/rounds", new { moves = list.Split(',') }, HttpStatusCode.BadRequest);
        Assert.False(string.IsNullOrEmpty(res.GetProperty("error").GetString()));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(3)]
    public async Task Unknown_move_index_is_rejected(int move)
    {
        var id = (await Post("/api/rounds", new { moves = Classic })).GetProperty("id").GetString();
        await Post($"/api/rounds/{id}/play", new { move }, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Next_name_is_unused()
    {
        var name = (await Post("/api/names/next", new { moves = Classic })).GetProperty("name").GetString();
        Assert.Contains(name, MoveNames.Pool);
    }

    [Fact]
    public async Task Next_name_rejects_null_names() =>
        await Post("/api/names/next", new { moves = new string?[] { "Rock", null } }, HttpStatusCode.BadRequest);

    [Fact]
    public async Task Serves_the_game_page()
    {
        var html = await client.GetStringAsync("/");
        Assert.Contains("Rock Paper Scissors+", html);
    }
}
