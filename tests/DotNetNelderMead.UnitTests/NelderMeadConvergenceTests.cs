using DotNetNelderMead;
using DotNetNelderMead.Tests.Shared.FitnessFunctionEvaluators;

namespace DotNetNelderMead.UnitTests;

/// <summary>
/// Deterministic single-start convergence checks (no randomness involved).
/// </summary>
[Trait("Category", "Unit")]
public class NelderMeadConvergenceTests
{
    [Fact]
    public void ConvergesOnSphere()
    {
        var result = NelderMeadBuilder.ForFunction(new SphereEvaluator(2))
            .StartingFrom(new[] { 3.0, -4.0 })
            .WithConvergence(1e-12, 1e-12)
            .WithMaxIterations(2000)
            .Build()
            .Run();

        Assert.True(result.Best.FitnessFunctionValue < 1e-8, $"value = {result.Best.FitnessFunctionValue}");
        Assert.Equal(TerminationReason.Converged, result.TerminationReason);
    }

    [Fact]
    public void ConvergesOnRosenbrockWithAdaptiveCoefficients()
    {
        var result = NelderMeadBuilder.ForFunction(new RosenbrockEvaluator())
            .StartingFrom(new[] { -1.2, 1.0 })
            .WithAdaptiveCoefficients()
            .WithConvergence(1e-12, 1e-12)
            .WithMaxIterations(5000)
            .Build()
            .Run();

        Assert.True(result.Best.FitnessFunctionValue < 1e-6, $"value = {result.Best.FitnessFunctionValue}");

        var genes = result.Best.Genes.Span;
        Assert.Equal(1.0, genes[0], 3);
        Assert.Equal(1.0, genes[1], 3);
    }

    [Fact]
    public void RespectsBounds_ConvergingToTheConstrainedOptimum()
    {
        // Sphere's optimum is the origin, but the bounds keep every coordinate ≥ 2, so the
        // constrained optimum is (2, 2) with value 8.
        var result = NelderMeadBuilder.ForFunction(new SphereEvaluator(2))
            .WithBounds(new[] { 2.0, 2.0 }, new[] { 5.0, 5.0 })
            .StartingFrom(new[] { 4.0, 4.0 })
            .WithConvergence(1e-10, 1e-10)
            .Build()
            .Run();

        var genes = result.Best.Genes.Span;
        Assert.True(genes[0] >= 2.0 - 1e-9 && genes[1] >= 2.0 - 1e-9, "solution left the feasible region");
        Assert.True(result.Best.FitnessFunctionValue < 8.1, $"value = {result.Best.FitnessFunctionValue}");
    }
}
