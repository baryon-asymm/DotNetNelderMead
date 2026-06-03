namespace DotNetNelderMead.Termination;

/// <summary>
/// Decides, once per iteration, whether a Nelder–Mead run should stop. Implementations passed to
/// the builder are consulted in addition to the engine's built-in convergence, iteration, and
/// evaluation limits. For parallel multi-start, an implementation must be stateless / thread-safe
/// (all strategies shipped in this namespace are).
/// </summary>
public interface ITerminationStrategy
{
    /// <summary>
    /// Returns <see langword="true"/> if the run should stop given the current state.
    /// </summary>
    /// <param name="state">The current optimizer state.</param>
    public bool ShouldTerminate(
        NelderMeadState state);
}
