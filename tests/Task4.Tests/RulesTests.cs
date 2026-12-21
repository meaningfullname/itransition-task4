namespace Task4.Tests;

public class RulesTests
{
    [Theory]
    [InlineData(1, 0, Outcome.Win)]
    [InlineData(2, 1, Outcome.Win)]
    [InlineData(0, 2, Outcome.Win)]
    [InlineData(0, 1, Outcome.Lose)]
    [InlineData(1, 2, Outcome.Lose)]
    [InlineData(2, 0, Outcome.Lose)]
    [InlineData(1, 1, Outcome.Draw)]
    public void Rock_paper_scissors(int player, int computer, Outcome expected) =>
        Assert.Equal(expected, Rules.Play(player, computer, 3));

    [Theory]
    [InlineData(0, 1, Outcome.Lose)]
    [InlineData(0, 2, Outcome.Lose)]
    [InlineData(0, 3, Outcome.Win)]
    [InlineData(0, 4, Outcome.Win)]
    [InlineData(3, 0, Outcome.Lose)]
    [InlineData(4, 1, Outcome.Lose)]
    [InlineData(2, 0, Outcome.Win)]
    [InlineData(4, 4, Outcome.Draw)]
    public void Five_moves(int player, int computer, Outcome expected) =>
        Assert.Equal(expected, Rules.Play(player, computer, 5));

    [Theory]
    [InlineData(0, 3, Outcome.Lose)]
    [InlineData(0, 4, Outcome.Win)]
    [InlineData(6, 0, Outcome.Lose)]
    [InlineData(6, 2, Outcome.Lose)]
    [InlineData(6, 3, Outcome.Win)]
    [InlineData(5, 5, Outcome.Draw)]
    public void Seven_moves(int player, int computer, Outcome expected) =>
        Assert.Equal(expected, Rules.Play(player, computer, 7));

    [Theory]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(7)]
    [InlineData(21)]
    public void Every_move_beats_half_and_loses_to_half(int n)
    {
        for (var i = 0; i < n; i++)
        {
            var row = Enumerable.Range(0, n).Select(j => Rules.Play(i, j, n)).ToList();
            Assert.Equal(1, row.Count(r => r == Outcome.Draw));
            Assert.Equal(n / 2, row.Count(r => r == Outcome.Win));
            Assert.Equal(n / 2, row.Count(r => r == Outcome.Lose));
            for (var j = 0; j < n; j++)
                Assert.Equal(row[j] switch { Outcome.Win => Outcome.Lose, Outcome.Lose => Outcome.Win, _ => Outcome.Draw }, Rules.Play(j, i, n));
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(6)]
    public void Play_rejects_even_or_too_small_count(int n) =>
        Assert.Throws<ArgumentException>(() => Rules.Play(0, 0, n));

    [Fact]
    public void Play_rejects_index_out_of_range()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Rules.Play(3, 0, 3));
        Assert.Throws<ArgumentOutOfRangeException>(() => Rules.Play(0, -1, 3));
    }

    [Fact]
    public void Validate_accepts_good_sets()
    {
        Assert.Null(Rules.Validate(["Rock", "Paper", "Scissors"]));
        Assert.Null(Rules.Validate(["Rock", "Paper", "Scissors", "Osiris", "Fire"]));
        Assert.Null(Rules.Validate(["Камень", "Бумага", "Ножницы"]));
    }

    public static TheoryData<string[]?> BadSets => new()
    {
        null,
        Array.Empty<string>(),
        new[] { "Rock" },
        new[] { "Rock", "Paper" },
        new[] { "Rock", "Paper", "Scissors", "Fire" },
        new[] { "Rock", "Paper", "" },
        new[] { "Rock", "Paper", "   " },
        new[] { "Rock", "Paper", " Scissors" },
        new[] { "Rock", "Paper", "rock" },
        new[] { "Rock", "Paper", new string('x', Rules.MaxNameLength + 1) },
        Enumerable.Range(0, Rules.MaxMoves + 2).Select(i => $"M{i}").ToArray()
    };

    [Theory]
    [MemberData(nameof(BadSets))]
    public void Validate_rejects_bad_sets(string[]? moves) => Assert.NotNull(Rules.Validate(moves));
}
