namespace DotNetNelderMead.Bounds;

/// <summary>
/// Maps a candidate point into the feasible region defined by box bounds. Applied to every point
/// the simplex produces (reflection, expansion, contraction, shrink, and the initial vertices)
/// before it is evaluated.
/// </summary>
public interface IBoundHandler
{
    /// <summary>
    /// Adjusts <paramref name="point"/> in place so it respects the bounds. When the bounds are
    /// empty (an unconstrained problem) the point is left unchanged.
    /// </summary>
    /// <param name="point">The candidate point to adjust in place.</param>
    /// <param name="lowerBound">The per-dimension lower bounds, or empty if unconstrained.</param>
    /// <param name="upperBound">The per-dimension upper bounds, or empty if unconstrained.</param>
    public void Apply(
        Span<double> point,
        ReadOnlySpan<double> lowerBound,
        ReadOnlySpan<double> upperBound);
}
