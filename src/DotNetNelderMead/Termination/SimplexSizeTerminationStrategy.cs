namespace DotNetNelderMead.Termination;

/// <summary>
/// Stops when the simplex has collapsed in the domain: its <see cref="NelderMeadState.DomainSize"/>
/// (largest Chebyshev distance from any vertex to the best) falls to or below a tolerance.
/// </summary>
public sealed class SimplexSizeTerminationStrategy : ITerminationStrategy
{
    private readonly double _tolerance;

    /// <summary>
    /// Initializes a new instance of the <see cref="SimplexSizeTerminationStrategy"/> class.
    /// </summary>
    /// <param name="tolerance">The domain-size tolerance (must be positive).</param>
    public SimplexSizeTerminationStrategy(
        double tolerance)
    {
        if (tolerance <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(tolerance), "Tolerance must be positive.");

        _tolerance = tolerance;
    }

    /// <inheritdoc />
    public bool ShouldTerminate(
        NelderMeadState state) => state.DomainSize <= _tolerance;
}
