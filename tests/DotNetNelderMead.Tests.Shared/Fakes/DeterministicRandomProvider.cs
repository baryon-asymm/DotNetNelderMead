namespace DotNetNelderMead.Tests.Shared.Fakes;

/// <summary>
/// A seeded, reproducible <see cref="BaseRandomProvider"/> for tests. Wraps <see cref="Random"/>,
/// which is not thread-safe, so it must only be used where draws happen single-threaded (the
/// optimizer samples multi-start seeds on one thread before fanning out).
/// </summary>
public sealed class DeterministicRandomProvider : BaseRandomProvider
{
    private readonly Random _random;

    public DeterministicRandomProvider(int seed) => _random = new Random(seed);

    public override int Next(int maxValue) => _random.Next(maxValue);

    public override double NextDouble() => _random.NextDouble();
}
