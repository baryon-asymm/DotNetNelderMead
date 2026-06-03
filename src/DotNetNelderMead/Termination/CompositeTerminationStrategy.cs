namespace DotNetNelderMead.Termination;

/// <summary>
/// Combines several termination strategies with OR semantics: the run stops as soon as any one of
/// them fires.
/// </summary>
public sealed class CompositeTerminationStrategy : ITerminationStrategy
{
    private readonly ITerminationStrategy[] _strategies;

    /// <summary>
    /// Initializes a new instance of the <see cref="CompositeTerminationStrategy"/> class.
    /// </summary>
    /// <param name="strategies">The strategies to combine (none may be <see langword="null"/>).</param>
    public CompositeTerminationStrategy(
        params ITerminationStrategy[] strategies)
    {
        ArgumentNullException.ThrowIfNull(strategies);

        _strategies = (ITerminationStrategy[])strategies.Clone();
        foreach (var strategy in _strategies)
            ArgumentNullException.ThrowIfNull(strategy);
    }

    /// <inheritdoc />
    public bool ShouldTerminate(
        NelderMeadState state)
    {
        foreach (var strategy in _strategies)
        {
            if (strategy.ShouldTerminate(state))
                return true;
        }

        return false;
    }
}
