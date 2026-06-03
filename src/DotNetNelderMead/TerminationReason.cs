namespace DotNetNelderMead;

/// <summary>
/// Identifies why a Nelder–Mead run stopped.
/// </summary>
public enum TerminationReason
{
    /// <summary>The simplex converged: both its domain size and its function spread fell below tolerance.</summary>
    Converged,

    /// <summary>The maximum number of iterations was reached.</summary>
    MaxIterations,

    /// <summary>The fitness-evaluation budget was reached.</summary>
    MaxEvaluations,

    /// <summary>A stagnation criterion (no sufficient improvement for a number of iterations) fired.</summary>
    Stagnation,

    /// <summary>A custom termination strategy requested the stop.</summary>
    Terminated,
}
