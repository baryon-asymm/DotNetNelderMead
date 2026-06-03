using DotNetDifferentialEvolution;
using DotNetDifferentialEvolution.TerminationStrategies;
using DotNetNelderMead;
using DotNetNelderMead.DifferentialEvolution;
using DotNetNelderMead.Tests.Shared.FitnessFunctionEvaluators;

namespace DotNetNelderMead.IntegrationTests;

[Trait("Category", "Integration")]
public class HybridWithDifferentialEvolutionTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(60);

    [Fact]
    public async Task SequentialHandoff_RefinesDifferentialEvolutionResult()
    {
        var evaluator = new RosenbrockEvaluator();
        var lower = evaluator.GetLowerBounds();
        var upper = evaluator.GetUpperBounds();

        using var de = DifferentialEvolutionBuilder.ForFunction(evaluator)
            .WithBounds(lower, upper)
            .WithPopulationSize(50)
            .WithUniformPopulationSampling()
            .WithJde()
            .WithTerminationCondition(new LimitGenerationNumberTerminationStrategy(300))
            .UseProcessors(1)
            .Build();

        var refined = await HybridOptimizer
            .RunThenRefineAsync(de, evaluator,
                builder => builder.WithBounds(lower, upper).WithConvergence(1e-12, 1e-12).WithMaxIterations(2000))
            .WaitAsync(Timeout);

        Assert.True(refined.Best.FitnessFunctionValue < 1e-4, $"value = {refined.Best.FitnessFunctionValue}");
    }

    [Fact]
    public async Task MemeticLocalSearch_DrivesThePopulationToTheOptimum()
    {
        var evaluator = new RosenbrockEvaluator();
        var lower = evaluator.GetLowerBounds();
        var upper = evaluator.GetUpperBounds();

        using var de = DifferentialEvolutionBuilder.ForFunction(evaluator)
            .WithBounds(lower, upper)
            .WithPopulationSize(50)
            .WithUniformPopulationSampling()
            .WithJde()
            .WithTerminationCondition(new LimitGenerationNumberTerminationStrategy(200))
            .UseProcessors(1)
            .WithNelderMeadLocalSearch(evaluator, everyNGenerations: 20, maxEvaluationsPerCall: 400)
            .Build();

        var result = await de.RunAsync().WaitAsync(Timeout);
        result.MoveCursorToBestIndividual();

        Assert.True(result.IndividualCursor.FitnessFunctionValue < 1e-4,
            $"value = {result.IndividualCursor.FitnessFunctionValue}");
    }
}
