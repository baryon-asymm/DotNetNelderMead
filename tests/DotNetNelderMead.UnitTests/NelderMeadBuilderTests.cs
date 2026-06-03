using DotNetNelderMead;
using DotNetNelderMead.Tests.Shared.FitnessFunctionEvaluators;

namespace DotNetNelderMead.UnitTests;

[Trait("Category", "Unit")]
public class NelderMeadBuilderTests
{
    private static SphereEvaluator Evaluator => new(2);

    [Fact]
    public void ForFunction_ThrowsOnNullEvaluator()
    {
        Assert.Throws<ArgumentNullException>(() => NelderMeadBuilder.ForFunction(null!));
    }

    [Fact]
    public void Build_WithoutStartOrBounds_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => NelderMeadBuilder.ForFunction(Evaluator).Build());
    }

    [Fact]
    public void WithBounds_MismatchedLengths_Throws()
    {
        Assert.Throws<ArgumentException>(
            () => NelderMeadBuilder.ForFunction(Evaluator).WithBounds(new[] { 0.0 }, new[] { 1.0, 2.0 }));
    }

    [Fact]
    public void WithUniformStart_WithoutBounds_Throws()
    {
        Assert.Throws<InvalidOperationException>(
            () => NelderMeadBuilder.ForFunction(Evaluator).WithUniformStart().Build());
    }

    [Fact]
    public void StartingFrom_EmptyPoint_Throws()
    {
        Assert.Throws<ArgumentException>(
            () => NelderMeadBuilder.ForFunction(Evaluator).StartingFrom(ReadOnlyMemory<double>.Empty));
    }

    [Fact]
    public void Build_BoundsLengthMismatchWithStart_Throws()
    {
        Assert.Throws<InvalidOperationException>(
            () => NelderMeadBuilder.ForFunction(Evaluator)
                .WithBounds(new[] { 0.0, 0.0, 0.0 }, new[] { 1.0, 1.0, 1.0 })
                .StartingFrom(new[] { 0.5, 0.5 })
                .Build());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void WithMaxIterations_NotPositive_Throws(int maxIterations)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => NelderMeadBuilder.ForFunction(Evaluator).WithMaxIterations(maxIterations));
    }

    [Fact]
    public void WithRestarts_Negative_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => NelderMeadBuilder.ForFunction(Evaluator).WithRestarts(-1));
    }

    [Fact]
    public void Build_WithBoundsOnly_UsesMidpointStartAndSucceeds()
    {
        var nelderMead = NelderMeadBuilder.ForFunction(Evaluator)
            .WithBounds(new[] { -5.0, -5.0 }, new[] { 5.0, 5.0 })
            .Build();

        Assert.NotNull(nelderMead);
    }
}
