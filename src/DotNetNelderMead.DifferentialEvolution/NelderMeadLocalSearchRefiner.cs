using DotNetDifferentialEvolution.LocalSearch;
using DotNetDifferentialEvolution.Models;

namespace DotNetNelderMead.DifferentialEvolution;

/// <summary>
/// A Differential Evolution local-search refiner (<see cref="ILocalSearchRefiner"/>) backed by
/// Nelder–Mead. Every time it runs, it seeds a simplex at the population's best individual, polishes
/// it under a small per-call evaluation budget, writes the improvement back into the population, and
/// folds its evaluations into the run's <see cref="ProblemContext.EvaluationCount"/>.
/// </summary>
public sealed class NelderMeadLocalSearchRefiner : ILocalSearchRefiner
{
    private readonly IFitnessFunctionEvaluator _evaluator;
    private readonly long _maxEvaluationsPerCall;
    private readonly Func<NelderMeadBuilder, NelderMeadBuilder>? _configure;

    /// <summary>
    /// Initializes a new instance of the <see cref="NelderMeadLocalSearchRefiner"/> class.
    /// </summary>
    /// <param name="evaluator">The objective evaluator (the same one the DE run minimizes).</param>
    /// <param name="maxEvaluationsPerCall">The per-call Nelder–Mead evaluation budget.</param>
    /// <param name="configure">An optional hook to further configure the per-call builder
    /// (coefficients, convergence tolerances, …). Bounds and the start point are set automatically.</param>
    public NelderMeadLocalSearchRefiner(
        IFitnessFunctionEvaluator evaluator,
        long maxEvaluationsPerCall = 200,
        Func<NelderMeadBuilder, NelderMeadBuilder>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(evaluator);
        if (maxEvaluationsPerCall <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxEvaluationsPerCall), "Budget must be positive.");

        _evaluator = evaluator;
        _maxEvaluationsPerCall = maxEvaluationsPerCall;
        _configure = configure;
    }

    /// <inheritdoc />
    public void Refine(
        ProblemContext context,
        int generationNumber)
    {
        ArgumentNullException.ThrowIfNull(context);

        var genomeSize = context.GenomeSize;
        var bestIndex = context.BestIndividualIndex;
        var bestSlice = context.Population.Span.Slice(bestIndex * genomeSize, genomeSize);
        var startGenes = bestSlice.ToArray();

        var builder = NelderMeadBuilder
            .ForFunction(_evaluator)
            .WithBounds(context.GenesLowerBound, context.GenesUpperBound)
            .StartingFrom(startGenes)
            .WithMaxEvaluations(_maxEvaluationsPerCall);

        if (_configure is not null)
            builder = _configure(builder);

        var result = builder.Build().Run();

        if (result.Best.FitnessFunctionValue < context.PopulationFfValues.Span[bestIndex])
        {
            result.Best.Genes.Span.CopyTo(context.Population.Span.Slice(bestIndex * genomeSize, genomeSize));
            context.PopulationFfValues.Span[bestIndex] = result.Best.FitnessFunctionValue;
        }

        context.EvaluationCount += result.EvaluationCount;
    }
}
