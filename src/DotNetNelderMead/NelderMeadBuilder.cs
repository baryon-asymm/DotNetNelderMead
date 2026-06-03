using DotNetNelderMead.Bounds;
using DotNetNelderMead.Simplex;
using DotNetNelderMead.Termination;

namespace DotNetNelderMead;

/// <summary>
/// A fluent builder for <see cref="NelderMead"/>. Start with <see cref="ForFunction"/>, optionally
/// set bounds and a starting point, tune coefficients / termination / restarts / multi-start, then
/// call <see cref="Build"/>.
/// </summary>
public sealed class NelderMeadBuilder
{
    private const double DefaultTolerance = 1e-8;

    private readonly IFitnessFunctionEvaluator _evaluator;

    private double[]? _lowerBound;
    private double[]? _upperBound;
    private double[]? _start;
    private bool _uniformStart;
    private double[]? _steps;
    private double? _uniformStep;

    private NelderMeadCoefficients? _coefficients;
    private bool _adaptiveCoefficients;

    private double _domainTolerance = DefaultTolerance;
    private double _functionTolerance = DefaultTolerance;
    private int? _maxIterations;
    private long? _maxEvaluations;
    private int _maxRestarts;
    private int _stagnationWindow;
    private double _stagnationTolerance;
    private ITerminationStrategy? _termination;

    private ISimplexInitializer? _simplexInitializer;
    private IBoundHandler? _boundHandler;
    private BaseRandomProvider? _randomProvider;
    private int _multiStartCount = 1;

    private NelderMeadBuilder(
        IFitnessFunctionEvaluator evaluator)
    {
        _evaluator = evaluator;
    }

    /// <summary>
    /// Creates a builder for the given objective (minimized; lower is better).
    /// </summary>
    /// <param name="evaluator">The objective evaluator.</param>
    /// <returns>A new builder.</returns>
    public static NelderMeadBuilder ForFunction(
        IFitnessFunctionEvaluator evaluator)
    {
        ArgumentNullException.ThrowIfNull(evaluator);
        return new NelderMeadBuilder(evaluator);
    }

    /// <summary>Sets box bounds. Candidate points are projected into <c>[lower, upper]</c>.</summary>
    /// <param name="lowerBound">The per-dimension lower bounds.</param>
    /// <param name="upperBound">The per-dimension upper bounds.</param>
    /// <returns>This builder.</returns>
    public NelderMeadBuilder WithBounds(
        ReadOnlyMemory<double> lowerBound,
        ReadOnlyMemory<double> upperBound)
    {
        if (lowerBound.Length != upperBound.Length)
            throw new ArgumentException("Lower and upper bounds must have the same length.");
        if (lowerBound.Length == 0)
            throw new ArgumentException("Bounds must be non-empty.", nameof(lowerBound));

        for (int i = 0; i < lowerBound.Length; i++)
        {
            if (lowerBound.Span[i] > upperBound.Span[i])
                throw new ArgumentException("Each lower bound must be less than or equal to its upper bound.");
        }

        _lowerBound = lowerBound.ToArray();
        _upperBound = upperBound.ToArray();
        return this;
    }

    /// <summary>Sets the starting point (its length defines the problem dimension).</summary>
    /// <param name="start">The starting point.</param>
    /// <returns>This builder.</returns>
    public NelderMeadBuilder StartingFrom(
        ReadOnlyMemory<double> start)
    {
        if (start.Length == 0)
            throw new ArgumentException("Starting point must be non-empty.", nameof(start));

        _start = start.ToArray();
        _uniformStart = false;
        return this;
    }

    /// <summary>Starts from an existing solution (e.g. the result of another optimizer).</summary>
    /// <param name="solution">The solution whose genes seed the run.</param>
    /// <returns>This builder.</returns>
    public NelderMeadBuilder StartingFrom(
        ISolution solution)
    {
        ArgumentNullException.ThrowIfNull(solution);
        return StartingFrom(solution.Genes);
    }

    /// <summary>Samples the starting point uniformly at random within the bounds (requires bounds).</summary>
    /// <returns>This builder.</returns>
    public NelderMeadBuilder WithUniformStart()
    {
        _uniformStart = true;
        _start = null;
        return this;
    }

    /// <summary>Sets a single initial step size used along every axis of the initial simplex.</summary>
    /// <param name="step">The step size (must be positive).</param>
    /// <returns>This builder.</returns>
    public NelderMeadBuilder WithInitialStep(
        double step)
    {
        if (step <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(step), "Step must be positive.");

        _uniformStep = step;
        _steps = null;
        return this;
    }

    /// <summary>Sets per-dimension initial step sizes for the initial simplex.</summary>
    /// <param name="steps">The per-dimension steps (all positive).</param>
    /// <returns>This builder.</returns>
    public NelderMeadBuilder WithInitialSteps(
        ReadOnlyMemory<double> steps)
    {
        if (steps.Length == 0)
            throw new ArgumentException("Steps must be non-empty.", nameof(steps));

        for (int i = 0; i < steps.Length; i++)
        {
            if (steps.Span[i] <= 0.0)
                throw new ArgumentException("Every step must be positive.", nameof(steps));
        }

        _steps = steps.ToArray();
        _uniformStep = null;
        return this;
    }

    /// <summary>Uses the standard coefficients (α=1, γ=2, ρ=0.5, σ=0.5). This is the default.</summary>
    /// <returns>This builder.</returns>
    public NelderMeadBuilder WithStandardCoefficients()
    {
        _coefficients = NelderMeadCoefficients.Standard;
        _adaptiveCoefficients = false;
        return this;
    }

    /// <summary>Uses the dimension-adaptive coefficients (Gao–Han, 2012).</summary>
    /// <returns>This builder.</returns>
    public NelderMeadBuilder WithAdaptiveCoefficients()
    {
        _adaptiveCoefficients = true;
        return this;
    }

    /// <summary>Uses an explicit coefficient set.</summary>
    /// <param name="coefficients">The coefficients.</param>
    /// <returns>This builder.</returns>
    public NelderMeadBuilder WithCoefficients(
        NelderMeadCoefficients coefficients)
    {
        _coefficients = coefficients;
        _adaptiveCoefficients = false;
        return this;
    }

    /// <summary>Sets the convergence tolerances for the built-in convergence test.</summary>
    /// <param name="domainTolerance">The simplex domain-size tolerance.</param>
    /// <param name="functionTolerance">The vertex-value spread tolerance.</param>
    /// <returns>This builder.</returns>
    public NelderMeadBuilder WithConvergence(
        double domainTolerance,
        double functionTolerance)
    {
        if (domainTolerance <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(domainTolerance), "Tolerance must be positive.");
        if (functionTolerance <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(functionTolerance), "Tolerance must be positive.");

        _domainTolerance = domainTolerance;
        _functionTolerance = functionTolerance;
        return this;
    }

    /// <summary>Caps the number of iterations.</summary>
    /// <param name="maxIterations">The maximum iterations (must be positive).</param>
    /// <returns>This builder.</returns>
    public NelderMeadBuilder WithMaxIterations(
        int maxIterations)
    {
        if (maxIterations <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxIterations), "Maximum iterations must be positive.");

        _maxIterations = maxIterations;
        return this;
    }

    /// <summary>Caps the number of fitness-function evaluations.</summary>
    /// <param name="maxEvaluations">The evaluation budget (must be positive).</param>
    /// <returns>This builder.</returns>
    public NelderMeadBuilder WithMaxEvaluations(
        long maxEvaluations)
    {
        if (maxEvaluations <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxEvaluations), "Maximum evaluations must be positive.");

        _maxEvaluations = maxEvaluations;
        return this;
    }

    /// <summary>Stops once the best value fails to improve by <paramref name="tolerance"/> for
    /// <paramref name="window"/> consecutive iterations.</summary>
    /// <param name="window">The number of stagnant iterations that triggers a stop (must be positive).</param>
    /// <param name="tolerance">The minimum improvement that counts as progress (must be positive).</param>
    /// <returns>This builder.</returns>
    public NelderMeadBuilder WithStagnation(
        int window,
        double tolerance)
    {
        if (window <= 0)
            throw new ArgumentOutOfRangeException(nameof(window), "Stagnation window must be positive.");
        if (tolerance <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(tolerance), "Tolerance must be positive.");

        _stagnationWindow = window;
        _stagnationTolerance = tolerance;
        return this;
    }

    /// <summary>Enables automatic restarts: on convergence, reinitialize the simplex around the best
    /// vertex (up to <paramref name="maxRestarts"/> times) before stopping.</summary>
    /// <param name="maxRestarts">The maximum number of restarts (must be non-negative).</param>
    /// <returns>This builder.</returns>
    public NelderMeadBuilder WithRestarts(
        int maxRestarts)
    {
        if (maxRestarts < 0)
            throw new ArgumentOutOfRangeException(nameof(maxRestarts), "Maximum restarts must be non-negative.");

        _maxRestarts = maxRestarts;
        return this;
    }

    /// <summary>Adds a custom termination strategy, consulted in addition to the built-in limits.</summary>
    /// <param name="termination">The termination strategy.</param>
    /// <returns>This builder.</returns>
    public NelderMeadBuilder WithTermination(
        ITerminationStrategy termination)
    {
        ArgumentNullException.ThrowIfNull(termination);
        _termination = termination;
        return this;
    }

    /// <summary>Overrides the simplex initializer (default: <see cref="AxisSimplexInitializer"/>).</summary>
    /// <param name="initializer">The simplex initializer.</param>
    /// <returns>This builder.</returns>
    public NelderMeadBuilder WithSimplexInitializer(
        ISimplexInitializer initializer)
    {
        ArgumentNullException.ThrowIfNull(initializer);
        _simplexInitializer = initializer;
        return this;
    }

    /// <summary>Overrides the bound handler (default: <see cref="ClampBoundHandler"/>).</summary>
    /// <param name="boundHandler">The bound handler.</param>
    /// <returns>This builder.</returns>
    public NelderMeadBuilder WithBoundHandler(
        IBoundHandler boundHandler)
    {
        ArgumentNullException.ThrowIfNull(boundHandler);
        _boundHandler = boundHandler;
        return this;
    }

    /// <summary>Overrides the random provider used for uniform starts and multi-start jitter.</summary>
    /// <param name="randomProvider">The random provider.</param>
    /// <returns>This builder.</returns>
    public NelderMeadBuilder WithRandomProvider(
        BaseRandomProvider randomProvider)
    {
        ArgumentNullException.ThrowIfNull(randomProvider);
        _randomProvider = randomProvider;
        return this;
    }

    /// <summary>Runs <paramref name="count"/> independent simplices (parallel multi-start) and keeps
    /// the best. The first starts from the configured point; the rest are sampled within the bounds
    /// (or jittered around the start when unconstrained).</summary>
    /// <param name="count">The number of independent starts (must be positive).</param>
    /// <returns>This builder.</returns>
    public NelderMeadBuilder WithMultiStart(
        int count)
    {
        if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count), "Multi-start count must be positive.");

        _multiStartCount = count;
        return this;
    }

    /// <summary>Uses one independent simplex per available processor (parallel multi-start).</summary>
    /// <returns>This builder.</returns>
    public NelderMeadBuilder UseAllProcessors()
    {
        _multiStartCount = Environment.ProcessorCount;
        return this;
    }

    /// <summary>Validates the configuration and builds the optimizer.</summary>
    /// <returns>A configured <see cref="NelderMead"/> instance.</returns>
    public NelderMead Build()
    {
        var dimension = ResolveDimension();

        var (lower, upper) = ResolveBounds(dimension);
        var random = _randomProvider ?? new RandomProvider();
        var start = ResolveStart(dimension, lower, upper, random);

        var boundHandler = _boundHandler ?? new ClampBoundHandler();
        boundHandler.Apply(start, lower, upper);

        var steps = ResolveSteps(dimension, lower, upper, start);
        var coefficients = _adaptiveCoefficients
            ? NelderMeadCoefficients.Adaptive(dimension)
            : _coefficients ?? NelderMeadCoefficients.Standard;

        var configuration = new NelderMeadConfiguration
        {
            Evaluator = _evaluator,
            Dimension = dimension,
            LowerBound = lower,
            UpperBound = upper,
            BoundHandler = boundHandler,
            Start = start,
            Steps = steps,
            SimplexInitializer = _simplexInitializer ?? new AxisSimplexInitializer(),
            Coefficients = coefficients,
            DomainTolerance = _domainTolerance,
            FunctionTolerance = _functionTolerance,
            MaxIterations = _maxIterations ?? 1000 * dimension,
            MaxEvaluations = _maxEvaluations ?? long.MaxValue,
            MaxRestarts = _maxRestarts,
            StagnationWindow = _stagnationWindow,
            StagnationTolerance = _stagnationTolerance,
            Termination = _termination,
            MultiStartCount = _multiStartCount,
            RandomProvider = random,
        };

        return new NelderMead(configuration);
    }

    private int ResolveDimension()
    {
        if (_start is not null)
            return _start.Length;
        if (_lowerBound is not null)
            return _lowerBound.Length;

        throw new InvalidOperationException(
            "Provide a starting point with StartingFrom(...), or bounds with WithBounds(...).");
    }

    private (double[] Lower, double[] Upper) ResolveBounds(
        int dimension)
    {
        if (_lowerBound is null)
            return (Array.Empty<double>(), Array.Empty<double>());

        if (_lowerBound.Length != dimension)
            throw new InvalidOperationException(
                $"Bounds length {_lowerBound.Length} does not match the problem dimension {dimension}.");

        return (_lowerBound, _upperBound!);
    }

    private double[] ResolveStart(
        int dimension,
        double[] lower,
        double[] upper,
        BaseRandomProvider random)
    {
        if (_start is not null)
        {
            if (_start.Length != dimension)
                throw new InvalidOperationException("Starting point length does not match the problem dimension.");
            return (double[])_start.Clone();
        }

        if (_uniformStart)
        {
            if (lower.Length == 0)
                throw new InvalidOperationException("WithUniformStart() requires bounds set via WithBounds(...).");

            var sampled = new double[dimension];
            for (int j = 0; j < dimension; j++)
                sampled[j] = lower[j] + random.NextDouble() * (upper[j] - lower[j]);
            return sampled;
        }

        if (lower.Length != 0)
        {
            // No explicit start: default to the midpoint of the bounds.
            var midpoint = new double[dimension];
            for (int j = 0; j < dimension; j++)
                midpoint[j] = 0.5 * (lower[j] + upper[j]);
            return midpoint;
        }

        throw new InvalidOperationException(
            "Provide a starting point with StartingFrom(...) or WithUniformStart() with bounds.");
    }

    private double[] ResolveSteps(
        int dimension,
        double[] lower,
        double[] upper,
        double[] start)
    {
        if (_steps is not null)
        {
            if (_steps.Length != dimension)
                throw new InvalidOperationException("Steps length does not match the problem dimension.");
            return (double[])_steps.Clone();
        }

        var steps = new double[dimension];
        var bounded = lower.Length != 0;
        for (int j = 0; j < dimension; j++)
        {
            double step;
            if (_uniformStep.HasValue)
                step = _uniformStep.Value;
            else if (bounded)
                step = 0.05 * (upper[j] - lower[j]);
            else
                step = Math.Abs(start[j]) > 1e-10 ? 0.05 * Math.Abs(start[j]) : 0.00025;

            steps[j] = step > 0.0 ? step : 1e-4;
        }

        return steps;
    }
}
