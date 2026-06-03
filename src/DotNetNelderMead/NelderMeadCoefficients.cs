namespace DotNetNelderMead;

/// <summary>
/// The four coefficients that parameterize the Nelder–Mead simplex transformations: reflection
/// (α), expansion (γ), contraction (ρ), and shrink (σ).
/// </summary>
public readonly record struct NelderMeadCoefficients
{
    /// <summary>Gets the reflection coefficient (α &gt; 0).</summary>
    public double Reflection { get; }

    /// <summary>Gets the expansion coefficient (γ &gt; α).</summary>
    public double Expansion { get; }

    /// <summary>Gets the contraction coefficient (0 &lt; ρ &lt; 1).</summary>
    public double Contraction { get; }

    /// <summary>Gets the shrink coefficient (0 &lt; σ &lt; 1).</summary>
    public double Shrink { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="NelderMeadCoefficients"/> struct.
    /// </summary>
    /// <param name="reflection">The reflection coefficient (α &gt; 0).</param>
    /// <param name="expansion">The expansion coefficient (γ &gt; α).</param>
    /// <param name="contraction">The contraction coefficient (0 &lt; ρ &lt; 1).</param>
    /// <param name="shrink">The shrink coefficient (0 &lt; σ &lt; 1).</param>
    public NelderMeadCoefficients(
        double reflection,
        double expansion,
        double contraction,
        double shrink)
    {
        if (reflection <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(reflection), "Reflection (α) must be positive.");
        if (expansion <= reflection)
            throw new ArgumentOutOfRangeException(nameof(expansion), "Expansion (γ) must be greater than reflection (α).");
        if (contraction is <= 0.0 or >= 1.0)
            throw new ArgumentOutOfRangeException(nameof(contraction), "Contraction (ρ) must lie in (0, 1).");
        if (shrink is <= 0.0 or >= 1.0)
            throw new ArgumentOutOfRangeException(nameof(shrink), "Shrink (σ) must lie in (0, 1).");

        Reflection = reflection;
        Expansion = expansion;
        Contraction = contraction;
        Shrink = shrink;
    }

    /// <summary>
    /// Gets the standard coefficients (Nelder &amp; Mead, 1965): α=1, γ=2, ρ=0.5, σ=0.5.
    /// </summary>
    public static NelderMeadCoefficients Standard => new(1.0, 2.0, 0.5, 0.5);

    /// <summary>
    /// Gets the dimension-adaptive coefficients (Gao &amp; Han, 2012), which improve robustness in
    /// higher dimensions: α=1, γ=1+2/n, ρ=0.75−1/(2n), σ=1−1/n. For <paramref name="dimension"/>
    /// below 2 (where the adaptive shrink would degenerate) the <see cref="Standard"/> set is returned.
    /// </summary>
    /// <param name="dimension">The problem dimension (n).</param>
    /// <returns>The adaptive coefficient set for the given dimension.</returns>
    public static NelderMeadCoefficients Adaptive(
        int dimension)
    {
        if (dimension < 2)
            return Standard;

        double n = dimension;
        return new NelderMeadCoefficients(
            reflection: 1.0,
            expansion: 1.0 + 2.0 / n,
            contraction: 0.75 - 1.0 / (2.0 * n),
            shrink: 1.0 - 1.0 / n);
    }
}
