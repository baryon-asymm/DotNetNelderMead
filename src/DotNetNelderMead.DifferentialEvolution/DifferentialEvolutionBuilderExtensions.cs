using DotNetDifferentialEvolution;

namespace DotNetNelderMead.DifferentialEvolution;

/// <summary>
/// Builder extensions that plug a Nelder–Mead local search into the Differential Evolution pipeline.
/// </summary>
public static class DifferentialEvolutionBuilderExtensions
{
    /// <summary>
    /// Registers a Nelder–Mead refiner that polishes the best individual every
    /// <paramref name="everyNGenerations"/> generations (memetic optimization).
    /// </summary>
    /// <param name="builder">The Differential Evolution builder.</param>
    /// <param name="evaluator">The objective evaluator (the same one the DE run minimizes).</param>
    /// <param name="everyNGenerations">The generation interval at which the refiner runs.</param>
    /// <param name="maxEvaluationsPerCall">The per-call Nelder–Mead evaluation budget.</param>
    /// <param name="configure">An optional hook to further configure the per-call Nelder–Mead builder.</param>
    /// <returns>The builder, for chaining.</returns>
    public static IDifferentialEvolutionBuilder WithNelderMeadLocalSearch(
        this IDifferentialEvolutionBuilder builder,
        IFitnessFunctionEvaluator evaluator,
        int everyNGenerations = 1,
        long maxEvaluationsPerCall = 200,
        Func<NelderMeadBuilder, NelderMeadBuilder>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(builder);

        var refiner = new NelderMeadLocalSearchRefiner(evaluator, maxEvaluationsPerCall, configure);
        return builder.WithLocalSearch(refiner, everyNGenerations);
    }
}
