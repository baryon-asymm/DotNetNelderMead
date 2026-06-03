namespace DotNetNelderMead;

/// <summary>
/// An immutable solution: a parameter vector (genes) and its fitness value (lower is better).
/// Implements <see cref="ISolution"/> so a Nelder–Mead result can seed another optimizer in the
/// DotNetOptimization family directly.
/// </summary>
public sealed class Solution : ISolution
{
    private readonly ReadOnlyMemory<double> _genes;

    /// <inheritdoc />
    public ReadOnlyMemory<double> Genes => _genes;

    /// <inheritdoc />
    public double FitnessFunctionValue { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Solution"/> class.
    /// </summary>
    /// <param name="fitnessFunctionValue">The fitness value of the solution.</param>
    /// <param name="genes">The genes (parameter vector) of the solution.</param>
    public Solution(
        double fitnessFunctionValue,
        ReadOnlyMemory<double> genes)
    {
        FitnessFunctionValue = fitnessFunctionValue;
        _genes = genes;
    }

    /// <summary>
    /// Returns a snapshot of this solution, optionally with an independent (deep) copy of the genes.
    /// </summary>
    /// <param name="deepCopy">When <see langword="true"/>, copies the genes into a new array.</param>
    /// <returns>A snapshot solution.</returns>
    public Solution GetSnapshot(
        bool deepCopy = false)
    {
        return new Solution(
            FitnessFunctionValue,
            deepCopy ? _genes.ToArray() : _genes);
    }
}
