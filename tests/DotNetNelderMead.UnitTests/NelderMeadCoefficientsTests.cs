using DotNetNelderMead;

namespace DotNetNelderMead.UnitTests;

[Trait("Category", "Unit")]
public class NelderMeadCoefficientsTests
{
    [Fact]
    public void Standard_HasTextbookValues()
    {
        var c = NelderMeadCoefficients.Standard;

        Assert.Equal(1.0, c.Reflection);
        Assert.Equal(2.0, c.Expansion);
        Assert.Equal(0.5, c.Contraction);
        Assert.Equal(0.5, c.Shrink);
    }

    [Fact]
    public void Adaptive_BelowTwoDimensions_FallsBackToStandard()
    {
        Assert.Equal(NelderMeadCoefficients.Standard, NelderMeadCoefficients.Adaptive(1));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(5)]
    [InlineData(10)]
    [InlineData(30)]
    public void Adaptive_MatchesGaoHanFormulae(int n)
    {
        var c = NelderMeadCoefficients.Adaptive(n);

        Assert.Equal(1.0, c.Reflection);
        Assert.Equal(1.0 + 2.0 / n, c.Expansion, 12);
        Assert.Equal(0.75 - 1.0 / (2.0 * n), c.Contraction, 12);
        Assert.Equal(1.0 - 1.0 / n, c.Shrink, 12);
    }

    [Theory]
    [InlineData(0.0, 2.0, 0.5, 0.5)]   // reflection must be > 0
    [InlineData(1.0, 1.0, 0.5, 0.5)]   // expansion must be > reflection
    [InlineData(1.0, 2.0, 0.0, 0.5)]   // contraction must be in (0, 1)
    [InlineData(1.0, 2.0, 1.0, 0.5)]
    [InlineData(1.0, 2.0, 0.5, 0.0)]   // shrink must be in (0, 1)
    [InlineData(1.0, 2.0, 0.5, 1.0)]
    public void Constructor_RejectsInvalidCoefficients(
        double reflection, double expansion, double contraction, double shrink)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new NelderMeadCoefficients(reflection, expansion, contraction, shrink));
    }
}
