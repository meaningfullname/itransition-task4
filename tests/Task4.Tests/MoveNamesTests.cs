namespace Task4.Tests;

public class MoveNamesTests
{
    [Fact]
    public void Pool_has_no_duplicates_and_fits_limits()
    {
        Assert.Equal(MoveNames.Pool.Length, MoveNames.Pool.Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.All(MoveNames.Pool, n => Assert.InRange(n.Length, 2, Rules.MaxNameLength - 3));
        Assert.True(MoveNames.Pool.Length >= Rules.MaxMoves);
    }

    [Fact]
    public void Zodiac_signs_come_first()
    {
        var moves = new List<string> { "Rock", "Paper", "Scissors" };
        for (var i = 0; i < 12; i++)
            moves.Add(MoveNames.Next(moves));

        Assert.Equal(MoveNames.Zodiac.Order(), moves.Skip(3).Order());
        Assert.Contains(MoveNames.Next(moves), MoveNames.Stars);
        Assert.Null(Rules.Validate(moves));
    }

    [Fact]
    public void Next_name_is_not_already_taken()
    {
        var moves = new List<string> { "Rock", "Paper", "Scissors" };
        for (var i = 0; i < 40; i++)
        {
            var name = MoveNames.Next(moves);
            Assert.DoesNotContain(name, moves, StringComparer.OrdinalIgnoreCase);
            Assert.Contains(name, MoveNames.Pool);
            moves.Add(name);
        }
    }

    [Fact]
    public void Next_name_ignores_case_of_taken_names()
    {
        var taken = MoveNames.Pool.Where(n => n != "Orion").Select(n => n.ToUpperInvariant());
        Assert.Equal("Orion", MoveNames.Next(taken));
    }

    [Fact]
    public void Generated_sets_stay_valid_up_to_the_limit()
    {
        var moves = new List<string>();
        while (moves.Count < Rules.MaxMoves)
            moves.Add(MoveNames.Next(moves));
        Assert.Null(Rules.Validate(moves));
    }

    [Fact]
    public void Adds_a_number_when_pool_is_used_up()
    {
        var name = MoveNames.Next(MoveNames.Pool);
        Assert.EndsWith(" 2", name);
        Assert.True(name.Length <= Rules.MaxNameLength);
    }
}
