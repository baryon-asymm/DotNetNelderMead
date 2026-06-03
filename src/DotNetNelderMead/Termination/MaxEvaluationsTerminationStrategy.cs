namespace DotNetNelderMead.Termination;

/// <summary>
/// Stops once a budget of fitness-function evaluations has been reached.
/// </summary>
public sealed class MaxEvaluationsTerminationStrategy : ITerminationStrategy
{
    private readonly long _maxEvaluations;

    /// <summary>
    /// Initializes a new instance of the <see cref="MaxEvaluationsTerminationStrategy"/> class.
    /// </summary>
    /// <param name="maxEvaluations">The maximum number of evaluations (must be positive).</param>
    public MaxEvaluationsTerminationStrategy(
        long maxEvaluations)
    {
        if (maxEvaluations <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxEvaluations), "Maximum evaluations must be positive.");

        _maxEvaluations = maxEvaluations;
    }

    /// <inheritdoc />
    public bool ShouldTerminate(
        NelderMeadState state) => state.EvaluationCount >= _maxEvaluations;
}
