using Reparationstavlan.Api.Auth;

namespace Reparationstavlan.Tests;

// Enhetstester för aktiveringskoder.
public class ActivationCodesTests
{
    [Fact]
    public void Kod_har_ratt_langd_och_bara_tillatna_tecken()
    {
        var code = ActivationCodes.Generate();

        Assert.Equal(ActivationCodes.Length, code.Length);
        Assert.All(code, c => Assert.Contains(c, ActivationCodes.Alphabet));
    }

    [Fact]
    public void Koder_ar_slumpmassiga()
    {
        var codes = Enumerable.Range(0, 100).Select(_ => ActivationCodes.Generate()).ToList();

        Assert.Equal(100, codes.Distinct().Count());
    }
}
