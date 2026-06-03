namespace DotNetNelderMead.DifferentialEvolution;

/// <summary>
/// Helpers for composing Differential Evolution with Nelder–Mead.
/// </summary>
public static class HybridOptimizer
{
    /// <summary>
    /// Runs a Differential Evolution search to completion, then refines its best individual with a
    /// Nelder–Mead local search seeded from that solution (a sequential global→local handoff).
    /// </summary>
    /// <param name="differentialEvolution">The configured (built) Differential Evolution instance.</param>
    /// <param name="evaluator">The objective evaluator (the same one the DE run minimized).</param>
    /// <param name="configureRefinement">
    /// A hook to configure the Nelder–Mead refinement builder (bounds, coefficients, termination, …).
    /// The start point is already seeded from the DE result.
    /// </param>
    /// <returns>The refined Nelder–Mead result.</returns>
    public static async Task<NelderMeadResult> RunThenRefineAsync(
        global::DotNetDifferentialEvolution.DifferentialEvolution differentialEvolution,
        IFitnessFunctionEvaluator evaluator,
        Func<NelderMeadBuilder, NelderMeadBuilder> configureRefinement)
    {
        ArgumentNullException.ThrowIfNull(differentialEvolution);
        ArgumentNullException.ThrowIfNull(evaluator);
        ArgumentNullException.ThrowIfNull(configureRefinement);

        var population = await differentialEvolution.RunAsync().ConfigureAwait(false);
        population.MoveCursorToBestIndividual();
        var seed = population.IndividualCursor.GetSnapshot(deepCopy: true);

        var builder = configureRefinement(NelderMeadBuilder.ForFunction(evaluator).StartingFrom(seed));

        return await builder.Build().RunAsync().ConfigureAwait(false);
    }
}
