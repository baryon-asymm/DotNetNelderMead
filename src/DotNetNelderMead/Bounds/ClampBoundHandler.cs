namespace DotNetNelderMead.Bounds;

/// <summary>
/// The default <see cref="IBoundHandler"/>: projects each out-of-range coordinate onto the nearest
/// bound (clamping). Simple and robust; the simplex continues to operate on the bound face.
/// </summary>
public sealed class ClampBoundHandler : IBoundHandler
{
    /// <inheritdoc />
    public void Apply(
        Span<double> point,
        ReadOnlySpan<double> lowerBound,
        ReadOnlySpan<double> upperBound)
    {
        if (lowerBound.IsEmpty)
            return;

        for (int i = 0; i < point.Length; i++)
            point[i] = Math.Clamp(point[i], lowerBound[i], upperBound[i]);
    }
}
