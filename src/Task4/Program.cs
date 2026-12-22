using Microsoft.Extensions.Caching.Memory;
using Task4;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls($"http://0.0.0.0:{Environment.GetEnvironmentVariable("PORT") ?? "8080"}");
builder.Services.AddMemoryCache(o => o.SizeLimit = 100_000);
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

var roundTtl = TimeSpan.FromMinutes(10);

app.MapPost("/api/rounds", (MovesRequest req, IMemoryCache cache) =>
{
    if (Rules.Validate(req.Moves) is { } error)
        return Results.BadRequest(new { error });

    var moves = req.Moves!.ToArray();
    var round = new Round(moves, Fairness.PickMove(moves.Length), Fairness.NewKey());
    var id = Guid.NewGuid().ToString("N");
    cache.Set(id, round, new MemoryCacheEntryOptions { Size = 1, AbsoluteExpirationRelativeToNow = roundTtl });

    return Results.Ok(new { id, hmac = Fairness.Hmac(round.Key, moves[round.Computer]) });
});

app.MapPost("/api/rounds/{id}/play", (string id, PlayRequest req, IMemoryCache cache) =>
{
    var gone = Results.NotFound(new { error = "That round is over. Here is a new one." });
    if (!cache.TryGetValue(id, out Round? round) || round is null)
        return gone;
    if (req.Move < 0 || req.Move >= round.Moves.Length)
        return Results.BadRequest(new { error = "Unknown move." });
    if (Interlocked.Exchange(ref round.Played, 1) == 1)
        return gone;

    cache.Remove(id);
    return Results.Ok(new
    {
        computerIndex = round.Computer,
        computerMove = round.Moves[round.Computer],
        outcome = Rules.Play(req.Move, round.Computer, round.Moves.Length).ToString().ToLowerInvariant(),
        key = Convert.ToHexStringLower(round.Key)
    });
});

app.MapPost("/api/names/next", (MovesRequest req) =>
{
    var taken = req.Moves ?? [];
    if (taken.Count > Rules.MaxMoves)
        return Results.BadRequest(new { error = $"No more than {Rules.MaxMoves} moves, please." });
    if (taken.Any(name => name is null))
        return Results.BadRequest(new { error = "Move names can't be null." });

    return Results.Ok(new { name = MoveNames.Next(taken) });
});

app.Run();

record MovesRequest(List<string>? Moves);
record PlayRequest(int Move);
record Round(string[] Moves, int Computer, byte[] Key)
{
    public int Played;
}

public partial class Program;
