using DotNetNelderMead.Bounds;
using DotNetNelderMead.Simplex;
using DotNetNelderMead.Termination;

namespace DotNetNelderMead;

/// <summary>
/// The fully-resolved configuration of a Nelder–Mead run, produced by <see cref="NelderMeadBuilder"/>
/// and consumed by <see cref="NelderMead"/>. Bound arrays are empty for an unconstrained problem.
/// </summary>
internal sealed class NelderMeadConfiguration
{
    public required IFitnessFunctionEvaluator Evaluator { get; init; }

    public required int Dimension { get; init; }

    public required double[] LowerBound { get; init; }

    public required double[] UpperBound { get; init; }

    public required IBoundHandler BoundHandler { get; init; }

    public required double[] Start { get; init; }

    public required double[] Steps { get; init; }

    public required ISimplexInitializer SimplexInitializer { get; init; }

    public required NelderMeadCoefficients Coefficients { get; init; }

    public required double DomainTolerance { get; init; }

    public required double FunctionTolerance { get; init; }

    public required int MaxIterations { get; init; }

    public required long MaxEvaluations { get; init; }

    public required int MaxRestarts { get; init; }

    /// <summary>The number of stagnant iterations that triggers a stop, or 0 to disable.</summary>
    public int StagnationWindow { get; init; }

    public double StagnationTolerance { get; init; }

    /// <summary>An optional user-supplied termination strategy consulted in addition to the built-ins.</summary>
    public ITerminationStrategy? Termination { get; init; }

    public required int MultiStartCount { get; init; }

    public required BaseRandomProvider RandomProvider { get; init; }
}
