namespace DotNetNelderMead.Termination;

/// <summary>
/// Stops when the vertex values have converged: the simplex's
/// <see cref="NelderMeadState.FunctionSpread"/> (worst − best) falls to or below a tolerance.
/// </summary>
public sealed class FunctionSpreadTerminationStrategy : ITerminationStrategy
{
    private readonly double _tolerance;

    /// <summary>
    /// Initializes a new instance of the <see cref="FunctionSpreadTerminationStrategy"/> class.
    /// </summary>
    /// <param name="tolerance">The function-spread tolerance (must be positive).</param>
    public FunctionSpreadTerminationStrategy(
        double tolerance)
    {
        if (tolerance <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(tolerance), "Tolerance must be positive.");

        _tolerance = tolerance;
    }

    /// <inheritdoc />
    public bool ShouldTerminate(
        NelderMeadState state) => state.FunctionSpread <= _tolerance;
}
