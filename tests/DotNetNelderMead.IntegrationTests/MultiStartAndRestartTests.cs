using DotNetNelderMead;
using DotNetNelderMead.Tests.Shared.Fakes;
using DotNetNelderMead.Tests.Shared.FitnessFunctionEvaluators;

namespace DotNetNelderMead.IntegrationTests;

[Trait("Category", "Integration")]
public class MultiStartAndRestartTests
{
    [Fact]
    public void MultiStart_OnRastrigin_FindsAStrongMinimum()
    {
        var evaluator = new RastriginEvaluator(2);

        var result = NelderMeadBuilder.ForFunction(evaluator)
            .WithBounds(evaluator.GetLowerBounds(), evaluator.GetUpperBounds())
            .WithUniformStart()
            .WithRandomProvider(new DeterministicRandomProvider(12345))
            .WithMultiStart(150)
            .WithConvergence(1e-10, 1e-10)
            .Build()
            .Run();

        // With many starts on the multimodal Rastrigin, the best chain reaches the global basin
        // (value 0) or, at worst, a unit-cell local minimum (value 1).
        Assert.True(result.Best.FitnessFunctionValue < 1.0 + 1e-6, $"value = {result.Best.FitnessFunctionValue}");
    }

    [Fact]
    public void Restarts_AreExhaustedThenTheRunConverges()
    {
        var result = NelderMeadBuilder.ForFunction(new SphereEvaluator(2))
            .StartingFrom(new[] { 3.0, 3.0 })
            .WithConvergence(1e-10, 1e-10)
            .WithRestarts(3)
            .Build()
            .Run();

        Assert.Equal(3, result.RestartCount);
        Assert.Equal(TerminationReason.Converged, result.TerminationReason);
        Assert.True(result.Best.FitnessFunctionValue < 1e-8, $"value = {result.Best.FitnessFunctionValue}");
    }

    [Fact]
    public void MultiStart_SumsEvaluationsAndConvergesOnSphere()
    {
        var evaluator = new SphereEvaluator(2);

        var result = NelderMeadBuilder.ForFunction(evaluator)
            .WithBounds(evaluator.GetLowerBounds(), evaluator.GetUpperBounds())
            .WithUniformStart()
            .WithRandomProvider(new DeterministicRandomProvider(7))
            .WithMultiStart(8)
            .Build()
            .Run();

        Assert.True(result.EvaluationCount > 8, "evaluations should accumulate across all chains");
        Assert.True(result.Best.FitnessFunctionValue < 1e-6, $"value = {result.Best.FitnessFunctionValue}");
    }
}
