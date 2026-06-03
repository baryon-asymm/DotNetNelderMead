using DotNetNelderMead;
using DotNetNelderMead.Bounds;
using DotNetNelderMead.Simplex;
using DotNetNelderMead.Termination;

namespace DotNetNelderMead.UnitTests;

[Trait("Category", "Unit")]
public class CoreComponentsTests
{
    [Fact]
    public void AxisSimplexInitializer_PlacesOneVertexPerAxis()
    {
        var initializer = new AxisSimplexInitializer();
        var vertices = new[] { new double[2], new double[2], new double[2] };

        initializer.Initialize(new[] { 1.0, 2.0 }, new[] { 0.5, 0.25 }, vertices);

        Assert.Equal(new[] { 1.0, 2.0 }, vertices[0]);
        Assert.Equal(new[] { 1.5, 2.0 }, vertices[1]);
        Assert.Equal(new[] { 1.0, 2.25 }, vertices[2]);
    }

    [Fact]
    public void ClampBoundHandler_ProjectsOntoBounds()
    {
        var handler = new ClampBoundHandler();
        var point = new[] { -10.0, 0.5, 10.0 };

        handler.Apply(point, new[] { -5.0, -5.0, -5.0 }, new[] { 5.0, 5.0, 5.0 });

        Assert.Equal(new[] { -5.0, 0.5, 5.0 }, point);
    }

    [Fact]
    public void ClampBoundHandler_WithEmptyBounds_LeavesPointUnchanged()
    {
        var handler = new ClampBoundHandler();
        var point = new[] { -10.0, 10.0 };

        handler.Apply(point, ReadOnlySpan<double>.Empty, ReadOnlySpan<double>.Empty);

        Assert.Equal(new[] { -10.0, 10.0 }, point);
    }

    [Theory]
    [InlineData(1e-9, true)]
    [InlineData(1e-7, false)]
    public void SimplexSizeTerminationStrategy_FiresBelowTolerance(double domainSize, bool expected)
    {
        var strategy = new SimplexSizeTerminationStrategy(1e-8);
        var state = new NelderMeadState { DomainSize = domainSize };

        Assert.Equal(expected, strategy.ShouldTerminate(state));
    }

    [Fact]
    public void FunctionSpreadTerminationStrategy_UsesWorstMinusBest()
    {
        var strategy = new FunctionSpreadTerminationStrategy(1e-6);

        Assert.True(strategy.ShouldTerminate(new NelderMeadState { BestValue = 1.0, WorstValue = 1.0 + 1e-7 }));
        Assert.False(strategy.ShouldTerminate(new NelderMeadState { BestValue = 1.0, WorstValue = 1.0 + 1e-3 }));
    }

    [Fact]
    public void MaxIterationsAndEvaluations_FireAtTheirLimits()
    {
        Assert.True(new MaxIterationsTerminationStrategy(5).ShouldTerminate(new NelderMeadState { Iteration = 5 }));
        Assert.False(new MaxIterationsTerminationStrategy(5).ShouldTerminate(new NelderMeadState { Iteration = 4 }));
        Assert.True(new MaxEvaluationsTerminationStrategy(100).ShouldTerminate(new NelderMeadState { EvaluationCount = 100 }));
    }

    [Fact]
    public void CompositeTerminationStrategy_StopsWhenAnyFires()
    {
        var composite = new CompositeTerminationStrategy(
            new MaxIterationsTerminationStrategy(1000),
            new FunctionSpreadTerminationStrategy(1e-6));

        Assert.True(composite.ShouldTerminate(new NelderMeadState { BestValue = 0.0, WorstValue = 1e-9 }));
        Assert.False(composite.ShouldTerminate(new NelderMeadState { Iteration = 10, BestValue = 0.0, WorstValue = 1.0 }));
    }
}
