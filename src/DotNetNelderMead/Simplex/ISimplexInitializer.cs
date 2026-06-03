namespace DotNetNelderMead.Simplex;

/// <summary>
/// Builds the initial simplex (n+1 vertices for an n-dimensional problem) from a starting point and
/// per-dimension step sizes. Invoked once at the start of a run and again on every restart.
/// </summary>
public interface ISimplexInitializer
{
    /// <summary>
    /// Fills <paramref name="vertices"/> with the n+1 simplex vertices around <paramref name="start"/>.
    /// </summary>
    /// <param name="start">The starting point (length n).</param>
    /// <param name="steps">The per-dimension step sizes (length n).</param>
    /// <param name="vertices">
    /// A preallocated jagged array of n+1 rows, each of length n, to fill with the vertices.
    /// </param>
    public void Initialize(
        ReadOnlySpan<double> start,
        ReadOnlySpan<double> steps,
        double[][] vertices);
}
