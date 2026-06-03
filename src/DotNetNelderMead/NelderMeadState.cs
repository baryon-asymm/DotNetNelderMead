namespace DotNetNelderMead;

/// <summary>
/// A read-only snapshot of the optimizer state at the start of a Nelder–Mead iteration, passed to
/// <see cref="Termination.ITerminationStrategy"/> implementations to decide whether to stop.
/// </summary>
public readonly record struct NelderMeadState
{
    /// <summary>Gets the number of iterations completed so far (cumulative across restarts).</summary>
    public int Iteration { get; init; }

    /// <summary>Gets the number of fitness-function evaluations performed so far.</summary>
    public long EvaluationCount { get; init; }

    /// <summary>Gets the number of restarts performed so far.</summary>
    public int RestartCount { get; init; }

    /// <summary>Gets the problem dimension (n).</summary>
    public int Dimension { get; init; }

    /// <summary>Gets the best (lowest) vertex value in the current simplex.</summary>
    public double BestValue { get; init; }

    /// <summary>Gets the worst (highest) vertex value in the current simplex.</summary>
    public double WorstValue { get; init; }

    /// <summary>
    /// Gets the simplex domain size: the largest Chebyshev distance from any vertex to the best vertex.
    /// </summary>
    public double DomainSize { get; init; }

    /// <summary>Gets the spread of vertex values (<see cref="WorstValue"/> − <see cref="BestValue"/>).</summary>
    public double FunctionSpread => WorstValue - BestValue;
}
