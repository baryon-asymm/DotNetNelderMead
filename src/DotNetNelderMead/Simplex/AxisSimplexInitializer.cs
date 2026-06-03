namespace DotNetNelderMead.Simplex;

/// <summary>
/// The default <see cref="ISimplexInitializer"/>: places the first vertex at the starting point and
/// each remaining vertex one step along a single coordinate axis (vertexᵢ₊₁ = start + stepᵢ·eᵢ).
/// </summary>
public sealed class AxisSimplexInitializer : ISimplexInitializer
{
    /// <inheritdoc />
    public void Initialize(
        ReadOnlySpan<double> start,
        ReadOnlySpan<double> steps,
        double[][] vertices)
    {
        ArgumentNullException.ThrowIfNull(vertices);

        var n = start.Length;

        start.CopyTo(vertices[0]);

        for (int i = 0; i < n; i++)
        {
            start.CopyTo(vertices[i + 1]);
            vertices[i + 1][i] += steps[i];
        }
    }
}
