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
    if (!cache.TryGetValue(id, out Round? round) || round is null)
        return Results.NotFound(new { error = "This round has expired. Start a new one." });
    if (req.Move < 0 || req.Move >= round.Moves.Length)
        return Results.BadRequest(new { error = "Unknown move." });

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
    req.Moves is { Count: > Rules.MaxMoves }
        ? Results.BadRequest(new { error = $"No more than {Rules.MaxMoves} moves, please." })
        : Results.Ok(new { name = MoveNames.Next(req.Moves ?? []) }));

app.Run();

record MovesRequest(List<string>? Moves);
record PlayRequest(int Move);
record Round(string[] Moves, int Computer, byte[] Key);

public partial class Program;
