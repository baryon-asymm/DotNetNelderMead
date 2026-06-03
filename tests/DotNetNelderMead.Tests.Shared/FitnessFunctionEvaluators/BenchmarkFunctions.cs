namespace DotNetNelderMead.Tests.Shared.FitnessFunctionEvaluators;

/// <summary>
/// Base class for the benchmark objective functions used across the test suite. Each exposes its
/// box bounds, its known global optimum point, and the optimal value.
/// </summary>
public abstract class BenchmarkFunction : IFitnessFunctionEvaluator
{
    private readonly double _lower;
    private readonly double _upper;
    private readonly double[] _optimumPoint;

    protected BenchmarkFunction(
        int dimension,
        double lower,
        double upper,
        double optimumValue,
        double[] optimumPoint)
    {
        Dimension = dimension;
        _lower = lower;
        _upper = upper;
        OptimumValue = optimumValue;
        _optimumPoint = optimumPoint;
    }

    /// <summary>Gets the problem dimension.</summary>
    public int Dimension { get; }

    /// <summary>Gets the optimal (minimum) value of the function.</summary>
    public double OptimumValue { get; }

    /// <summary>Returns a fresh array of per-dimension lower bounds.</summary>
    public double[] GetLowerBounds() => Filled(_lower);

    /// <summary>Returns a fresh array of per-dimension upper bounds.</summary>
    public double[] GetUpperBounds() => Filled(_upper);

    /// <summary>Returns a copy of the global optimum point.</summary>
    public double[] GetOptimumPoint() => (double[])_optimumPoint.Clone();

    /// <inheritdoc />
    public abstract double Evaluate(ReadOnlySpan<double> genes);

    /// <inheritdoc />
    public double Evaluate(int workerIndex, ReadOnlySpan<double> genes) => Evaluate(genes);

    private double[] Filled(double value)
    {
        var array = new double[Dimension];
        Array.Fill(array, value);
        return array;
    }
}

/// <summary>The Sphere function: convex, unimodal, optimum 0 at the origin.</summary>
public sealed class SphereEvaluator : BenchmarkFunction
{
    public SphereEvaluator(int dimension = 2)
        : base(dimension, -5.12, 5.12, 0.0, new double[dimension])
    {
    }

    public override double Evaluate(ReadOnlySpan<double> genes)
    {
        var sum = 0.0;
        for (int i = 0; i < genes.Length; i++) sum += genes[i] * genes[i];
        return sum;
    }
}

/// <summary>The 2-D Rosenbrock function: a curved valley, optimum 0 at (1, 1).</summary>
public sealed class RosenbrockEvaluator : BenchmarkFunction
{
    public RosenbrockEvaluator()
        : base(2, -5.0, 5.0, 0.0, new[] { 1.0, 1.0 })
    {
    }

    public override double Evaluate(ReadOnlySpan<double> genes)
    {
        var x = genes[0];
        var y = genes[1];
        return Math.Pow(1.0 - x, 2) + 100.0 * Math.Pow(y - x * x, 2);
    }
}

/// <summary>The Rastrigin function: highly multimodal, optimum 0 at the origin.</summary>
public sealed class RastriginEvaluator : BenchmarkFunction
{
    public RastriginEvaluator(int dimension = 2)
        : base(dimension, -5.12, 5.12, 0.0, new double[dimension])
    {
    }

    public override double Evaluate(ReadOnlySpan<double> genes)
    {
        var sum = 10.0 * genes.Length;
        for (int i = 0; i < genes.Length; i++)
            sum += genes[i] * genes[i] - 10.0 * Math.Cos(2.0 * Math.PI * genes[i]);
        return sum;
    }
}

/// <summary>The 2-D Ackley function: many local minima, optimum 0 at the origin.</summary>
public sealed class AckleyEvaluator : BenchmarkFunction
{
    public AckleyEvaluator()
        : base(2, -5.0, 5.0, 0.0, new[] { 0.0, 0.0 })
    {
    }

    public override double Evaluate(ReadOnlySpan<double> genes)
    {
        var x = genes[0];
        var y = genes[1];
        return -20.0 * Math.Exp(-0.2 * Math.Sqrt(0.5 * (x * x + y * y)))
               - Math.Exp(0.5 * (Math.Cos(2.0 * Math.PI * x) + Math.Cos(2.0 * Math.PI * y)))
               + Math.E + 20.0;
    }
}

/// <summary>The 2-D Beale function: optimum 0 at (3, 0.5).</summary>
public sealed class BealeEvaluator : BenchmarkFunction
{
    public BealeEvaluator()
        : base(2, -4.5, 4.5, 0.0, new[] { 3.0, 0.5 })
    {
    }

    public override double Evaluate(ReadOnlySpan<double> genes)
    {
        var x = genes[0];
        var y = genes[1];
        return Math.Pow(1.5 - x + x * y, 2)
               + Math.Pow(2.25 - x + x * y * y, 2)
               + Math.Pow(2.625 - x + x * y * y * y, 2);
    }
}
