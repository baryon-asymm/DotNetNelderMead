// Integration tests touch process-wide / timing-sensitive behavior (parallel multi-start, the DE
// engine). Disable xUnit's assembly-level parallelization so these runs are deterministic.
[assembly: Xunit.CollectionBehavior(DisableTestParallelization = true)]
