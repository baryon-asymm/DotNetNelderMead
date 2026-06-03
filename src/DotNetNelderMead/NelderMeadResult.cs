namespace DotNetNelderMead;

/// <summary>
/// The outcome of a Nelder–Mead run: the best solution found plus run statistics.
/// </summary>
public sealed class NelderMeadResult
{
    /// <summary>Gets the best solution found (the lowest-fitness simplex vertex across the run).</summary>
    public Solution Best { get; }

    /// <summary>Gets the number of iterations performed (cumulative across restarts).</summary>
    public int IterationCount { get; }

    /// <summary>Gets the total number of fitness-function evaluations performed.</summary>
    public long EvaluationCount { get; }

    /// <summary>Gets the number of restarts performed.</summary>
    public int RestartCount { get; }

    /// <summary>Gets the reason the run stopped.</summary>
    public TerminationReason TerminationReason { get; }

    /// <summary>Gets a value indicating whether the run stopped because the simplex converged.</summary>
    public bool Converged => TerminationReason == TerminationReason.Converged;

    internal NelderMeadResult(
        Solution best,
        int iterationCount,
        long evaluationCount,
        int restartCount,
        TerminationReason terminationReason)
    {
        Best = best;
        IterationCount = iterationCount;
        EvaluationCount = evaluationCount;
        RestartCount = restartCount;
        TerminationReason = terminationReason;
    }
}
