namespace Task4;

public enum Outcome { Draw, Win, Lose }

public static class Rules
{
    public const int MaxMoves = 99;
    public const int MaxNameLength = 24;

    // Outcome for the player: d = (j - i + n) % n, the computer wins when 1 <= d <= (n - 1) / 2.
    public static Outcome Play(int player, int computer, int count)
    {
        if (count < 3 || count % 2 == 0)
            throw new ArgumentException("Number of moves must be odd and at least 3.", nameof(count));
        ArgumentOutOfRangeException.ThrowIfNegative(player);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(player, count);
        ArgumentOutOfRangeException.ThrowIfNegative(computer);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(computer, count);

        var d = (computer - player + count) % count;
        if (d == 0) return Outcome.Draw;
        return d <= (count - 1) / 2 ? Outcome.Lose : Outcome.Win;
    }

    public static string? Validate(IReadOnlyList<string>? moves)
    {
        if (moves is null || moves.Count < 3)
            return "At least 3 moves are needed.";
        if (moves.Count % 2 == 0)
            return $"The number of moves must be odd, now it is {moves.Count}.";
        if (moves.Count > MaxMoves)
            return $"No more than {MaxMoves} moves, please.";

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var move in moves)
        {
            if (string.IsNullOrWhiteSpace(move))
                return "Move names can't be empty.";
            if (move != move.Trim())
                return $"\"{move}\" has extra spaces around it.";
            if (move.Length > MaxNameLength)
                return $"\"{move}\" is too long (max {MaxNameLength} characters).";
            if (!seen.Add(move))
                return $"\"{move}\" is used twice.";
        }
        return null;
    }
}
