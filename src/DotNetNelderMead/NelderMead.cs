namespace DotNetNelderMead;

/// <summary>
/// A configured Nelder–Mead optimizer. Create one with <see cref="NelderMeadBuilder"/> and run it
/// with <see cref="Run"/> or <see cref="RunAsync"/>. Instances are immutable and may be run more
/// than once; each run is independent.
/// </summary>
public sealed class NelderMead
{
    private readonly NelderMeadConfiguration _config;

    internal NelderMead(
        NelderMeadConfiguration config)
    {
        _config = config;
    }

    /// <summary>
    /// Runs the optimization synchronously and returns the best solution found. With multi-start
    /// enabled, runs the independent simplices in parallel and returns the best across them.
    /// </summary>
    /// <returns>The result of the run.</returns>
    public NelderMeadResult Run()
    {
        var count = _config.MultiStartCount;

        if (count <= 1)
        {
            var single = RunChain(_config.Start, workerIndex: 0);
            return new NelderMeadResult(
                new Solution(single.BestValue, single.BestGenes),
                single.Iterations, single.Evaluations, single.Restarts, single.Reason);
        }

        var starts = BuildStartPoints(count);
        var chains = new ChainOutcome[count];
        Parallel.For(0, count, k => chains[k] = RunChain(starts[k], k));

        var bestIndex = 0;
        long totalEvaluations = 0;
        for (int k = 0; k < count; k++)
        {
            totalEvaluations += chains[k].Evaluations;
            if (chains[k].BestValue < chains[bestIndex].BestValue)
                bestIndex = k;
        }

        var winner = chains[bestIndex];
        return new NelderMeadResult(
            new Solution(winner.BestValue, winner.BestGenes),
            winner.Iterations, totalEvaluations, winner.Restarts, winner.Reason);
    }

    /// <summary>
    /// Runs the optimization on a background thread.
    /// </summary>
    /// <returns>A task that completes with the result of the run.</returns>
    public Task<NelderMeadResult> RunAsync() => Task.Run(Run);

    private ChainOutcome RunChain(
        double[] start,
        int workerIndex)
    {
        var n = _config.Dimension;
        var coeff = _config.Coefficients;
        var lower = _config.LowerBound;
        var upper = _config.UpperBound;
        var boundHandler = _config.BoundHandler;
        var evaluator = _config.Evaluator;

        var vertices = new double[n + 1][];
        for (int i = 0; i <= n; i++) vertices[i] = new double[n];
        var values = new double[n + 1];
        var order = new int[n + 1];
        var sortKeys = new double[n + 1];
        var centroid = new double[n];
        var reflected = new double[n];
        var candidate = new double[n];

        long evals = 0;
        int restarts = 0;
        int iteration = 0;

        var stagnationEnabled = _config.StagnationWindow > 0;
        var stagnationBest = double.PositiveInfinity;
        var stagnationCounter = 0;

        double Eval(double[] point)
        {
            evals++;
            var value = evaluator.Evaluate(workerIndex, point);
            return double.IsNaN(value) ? double.PositiveInfinity : value;
        }

        void InitFrom(double[] seed)
        {
            _config.SimplexInitializer.Initialize(seed, _config.Steps, vertices);
            for (int i = 0; i <= n; i++)
            {
                boundHandler.Apply(vertices[i], lower, upper);
                values[i] = Eval(vertices[i]);
            }
        }

        void ReplaceWorst(int worstIndex, double[] point, double value)
        {
            point.CopyTo(vertices[worstIndex], 0);
            values[worstIndex] = value;
        }

        void Shrink(int bestIndex)
        {
            var best = vertices[bestIndex];
            for (int i = 0; i <= n; i++)
            {
                if (i == bestIndex) continue;
                var vertex = vertices[i];
                for (int j = 0; j < n; j++) vertex[j] = best[j] + coeff.Shrink * (vertex[j] - best[j]);
                boundHandler.Apply(vertex, lower, upper);
                values[i] = Eval(vertex);
            }
        }

        InitFrom(start);

        var reason = TerminationReason.Terminated;

        while (true)
        {
            for (int i = 0; i <= n; i++) { order[i] = i; sortKeys[i] = values[i]; }
            Array.Sort(sortKeys, order);
            var best = order[0];
            var worst = order[n];
            var secondWorst = order[n - 1];

            var domain = ComputeDomainSize(vertices, best, n);
            var state = new NelderMeadState
            {
                Iteration = iteration,
                EvaluationCount = evals,
                RestartCount = restarts,
                Dimension = n,
                BestValue = values[best],
                WorstValue = values[worst],
                DomainSize = domain,
            };

            var collapsed = domain <= _config.DomainTolerance && state.FunctionSpread <= _config.FunctionTolerance;

            if (_config.MaxRestarts > 0 && restarts < _config.MaxRestarts && collapsed)
            {
                InitFrom((double[])vertices[best].Clone());
                restarts++;
                stagnationBest = double.PositiveInfinity;
                stagnationCounter = 0;
                continue;
            }

            if (evals >= _config.MaxEvaluations) { reason = TerminationReason.MaxEvaluations; break; }
            if (iteration >= _config.MaxIterations) { reason = TerminationReason.MaxIterations; break; }
            if (collapsed) { reason = TerminationReason.Converged; break; }

            if (stagnationEnabled)
            {
                if (values[best] < stagnationBest - _config.StagnationTolerance)
                {
                    stagnationBest = values[best];
                    stagnationCounter = 0;
                }
                else if (++stagnationCounter >= _config.StagnationWindow)
                {
                    reason = TerminationReason.Stagnation;
                    break;
                }
            }

            if (_config.Termination is not null && _config.Termination.ShouldTerminate(state))
            {
                reason = TerminationReason.Terminated;
                break;
            }

            ComputeCentroid(vertices, order, n, centroid);

            var worstVertex = vertices[worst];
            for (int j = 0; j < n; j++)
                reflected[j] = centroid[j] + coeff.Reflection * (centroid[j] - worstVertex[j]);
            boundHandler.Apply(reflected, lower, upper);
            var fr = Eval(reflected);

            var fBest = values[best];
            var fSecondWorst = values[secondWorst];
            var fWorst = values[worst];

            if (fr < fBest)
            {
                for (int j = 0; j < n; j++)
                    candidate[j] = centroid[j] + coeff.Expansion * (reflected[j] - centroid[j]);
                boundHandler.Apply(candidate, lower, upper);
                var fe = Eval(candidate);
                if (fe < fr) ReplaceWorst(worst, candidate, fe);
                else ReplaceWorst(worst, reflected, fr);
            }
            else if (fr < fSecondWorst)
            {
                ReplaceWorst(worst, reflected, fr);
            }
            else if (fr < fWorst)
            {
                for (int j = 0; j < n; j++)
                    candidate[j] = centroid[j] + coeff.Contraction * (reflected[j] - centroid[j]);
                boundHandler.Apply(candidate, lower, upper);
                var fc = Eval(candidate);
                if (fc <= fr) ReplaceWorst(worst, candidate, fc);
                else Shrink(best);
            }
            else
            {
                for (int j = 0; j < n; j++)
                    candidate[j] = centroid[j] + coeff.Contraction * (worstVertex[j] - centroid[j]);
                boundHandler.Apply(candidate, lower, upper);
                var fcc = Eval(candidate);
                if (fcc < fWorst) ReplaceWorst(worst, candidate, fcc);
                else Shrink(best);
            }

            iteration++;
        }

        var finalBest = 0;
        for (int i = 1; i <= n; i++)
            if (values[i] < values[finalBest]) finalBest = i;

        return new ChainOutcome(
            (double[])vertices[finalBest].Clone(), values[finalBest], iteration, evals, restarts, reason);
    }

    private double[][] BuildStartPoints(
        int count)
    {
        var n = _config.Dimension;
        var random = _config.RandomProvider;
        var bounded = _config.LowerBound.Length > 0;

        var starts = new double[count][];
        starts[0] = (double[])_config.Start.Clone();

        for (int k = 1; k < count; k++)
        {
            var seed = new double[n];
            if (bounded)
            {
                for (int j = 0; j < n; j++)
                    seed[j] = _config.LowerBound[j] + random.NextDouble() * (_config.UpperBound[j] - _config.LowerBound[j]);
            }
            else
            {
                for (int j = 0; j < n; j++)
                    seed[j] = _config.Start[j] + (random.NextDouble() * 2.0 - 1.0) * _config.Steps[j];
            }

            starts[k] = seed;
        }

        return starts;
    }

    private static void ComputeCentroid(
        double[][] vertices,
        int[] order,
        int n,
        double[] centroid)
    {
        Array.Clear(centroid);
        for (int k = 0; k < n; k++)
        {
            var vertex = vertices[order[k]];
            for (int j = 0; j < n; j++) centroid[j] += vertex[j];
        }

        for (int j = 0; j < n; j++) centroid[j] /= n;
    }

    private static double ComputeDomainSize(
        double[][] vertices,
        int best,
        int n)
    {
        var bestVertex = vertices[best];
        var maxDistance = 0.0;
        for (int i = 0; i <= n; i++)
        {
            if (i == best) continue;
            var vertex = vertices[i];
            var distance = 0.0;
            for (int j = 0; j < n; j++)
            {
                var difference = Math.Abs(vertex[j] - bestVertex[j]);
                if (difference > distance) distance = difference;
            }

            if (distance > maxDistance) maxDistance = distance;
        }

        return maxDistance;
    }

    private readonly struct ChainOutcome
    {
        public ChainOutcome(
            double[] bestGenes,
            double bestValue,
            int iterations,
            long evaluations,
            int restarts,
            TerminationReason reason)
        {
            BestGenes = bestGenes;
            BestValue = bestValue;
            Iterations = iterations;
            Evaluations = evaluations;
            Restarts = restarts;
            Reason = reason;
        }

        public double[] BestGenes { get; }

        public double BestValue { get; }

        public int Iterations { get; }

        public long Evaluations { get; }

        public int Restarts { get; }

        public TerminationReason Reason { get; }
    }
}
