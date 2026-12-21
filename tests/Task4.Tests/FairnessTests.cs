using System.Security.Cryptography;
using System.Text;

namespace Task4.Tests;

public class FairnessTests
{
    [Theory]
    [InlineData("0b0b0b0b0b0b0b0b0b0b0b0b0b0b0b0b0b0b0b0b", "Hi There", "b0344c61d8db38535ca8afceaf0bf12b881dc200c9833da726e9376c2e32cff7")]
    [InlineData("4a656665", "what do ya want for nothing?", "5bdcc146bf60754e6a042426089575c75a003f089d2739839dec58b964ec3843")]
    public void Hmac_matches_rfc4231(string keyHex, string message, string expected) =>
        Assert.Equal(expected, Fairness.Hmac(Convert.FromHexString(keyHex), message));

    [Fact]
    public void Hmac_uses_utf8_message()
    {
        var key = Convert.FromHexString("00112233445566778899aabbccddeeff00112233445566778899aabbccddeeff");
        var expected = Convert.ToHexStringLower(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes("Ножницы")));
        Assert.Equal(expected, Fairness.Hmac(key, "Ножницы"));
    }

    [Fact]
    public void Key_is_256_bits_and_random()
    {
        var a = Fairness.NewKey();
        Assert.Equal(32, a.Length);
        Assert.NotEqual(a, Fairness.NewKey());
    }

    [Fact]
    public void Picked_move_covers_the_whole_range()
    {
        var seen = Enumerable.Range(0, 500).Select(_ => Fairness.PickMove(5)).ToHashSet();
        Assert.Equal(new[] { 0, 1, 2, 3, 4 }, seen.Order());
    }
}
