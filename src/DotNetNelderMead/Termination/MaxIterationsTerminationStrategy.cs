namespace DotNetNelderMead.Termination;

/// <summary>
/// Stops once a maximum number of iterations has been reached.
/// </summary>
public sealed class MaxIterationsTerminationStrategy : ITerminationStrategy
{
    private readonly int _maxIterations;

    /// <summary>
    /// Initializes a new instance of the <see cref="MaxIterationsTerminationStrategy"/> class.
    /// </summary>
    /// <param name="maxIterations">The maximum number of iterations (must be positive).</param>
    public MaxIterationsTerminationStrategy(
        int maxIterations)
    {
        if (maxIterations <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxIterations), "Maximum iterations must be positive.");

        _maxIterations = maxIterations;
    }

    /// <inheritdoc />
    public bool ShouldTerminate(
        NelderMeadState state) => state.Iteration >= _maxIterations;
}
