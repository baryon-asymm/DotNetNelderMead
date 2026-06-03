# DotNetNelderMead

[![NuGet](https://img.shields.io/nuget/v/DotNetNelderMead.svg)](https://www.nuget.org/packages/DotNetNelderMead/)
[![Downloads](https://img.shields.io/nuget/dt/DotNetNelderMead.svg)](https://www.nuget.org/packages/DotNetNelderMead/)
[![CI](https://github.com/baryon-asymm/DotNetNelderMead/actions/workflows/ci.yml/badge.svg)](https://github.com/baryon-asymm/DotNetNelderMead/actions/workflows/ci.yml)
[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4.svg)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://github.com/baryon-asymm/DotNetNelderMead/blob/main/LICENSE)

## Introduction

DotNetNelderMead is a .NET implementation of the **Nelder–Mead simplex** method — a derivative-free
local optimizer for continuous functions. It is a sibling of
[DotNetDifferentialEvolution](https://github.com/baryon-asymm/DotNetDifferentialEvolution): both
share the [`DotNetOptimization.Abstractions`](https://www.nuget.org/packages/DotNetOptimization.Abstractions/)
contracts, so **a single objective implementation drives either optimizer**, and the two compose
into a hybrid (memetic) pipeline.

All objectives are **minimized** (lower fitness is better).

## Features

- **Standard and adaptive coefficients** — classic Nelder–Mead (1965), or the dimension-adaptive
  set of Gao &amp; Han (2012) for better behavior in higher dimensions.
- **Automatic restarts** — reinitialize the simplex around the best vertex on convergence to escape
  premature collapse.
- **Bounded domains** — box constraints handled by projecting candidates into range.
- **Parallel multi-start** — run many independent simplices across processors and keep the best.
- **Composable termination** — built-in convergence / iteration / evaluation / stagnation limits,
  plus a pluggable `ITerminationStrategy`.
- **Hybrid with Differential Evolution** — a sequential DE→Nelder–Mead handoff and an in-pipeline
  memetic refiner (`DotNetNelderMead.DifferentialEvolution`).

## Installation

Requires the .NET SDK 8.0 or higher.

```sh
dotnet add package DotNetNelderMead
```

## Usage

Implement the shared objective contract (`IFitnessFunctionEvaluator` from
`DotNetOptimization.Abstractions`):

```csharp
using DotNetOptimization.Abstractions;

public sealed class RosenbrockEvaluator : IFitnessFunctionEvaluator
{
    public double Evaluate(ReadOnlySpan<double> g)
        => Math.Pow(1.0 - g[0], 2) + 100.0 * Math.Pow(g[1] - g[0] * g[0], 2);

    public double Evaluate(int workerIndex, ReadOnlySpan<double> g) => Evaluate(g);
}
```

Then build and run the optimizer:

```csharp
using DotNetNelderMead;

var result = NelderMeadBuilder
    .ForFunction(new RosenbrockEvaluator())
    .StartingFrom(new[] { -1.2, 1.0 })
    .WithAdaptiveCoefficients()          // or WithStandardCoefficients() (default)
    .WithConvergence(domainTolerance: 1e-10, functionTolerance: 1e-10)
    .Build()
    .Run();                              // or await ...RunAsync()

Console.WriteLine($"f = {result.Best.FitnessFunctionValue} after {result.IterationCount} iters");
```

`result.Best` is an `ISolution` (`Genes` + `FitnessFunctionValue`); `result` also reports
`IterationCount`, `EvaluationCount`, `RestartCount`, `Converged`, and `TerminationReason`.

### Bounds, restarts, and parallel multi-start

```csharp
var result = NelderMeadBuilder
    .ForFunction(evaluator)
    .WithBounds(lowerBound, upperBound)
    .WithUniformStart()                  // sample the start within the bounds
    .WithRestarts(maxRestarts: 5)
    .WithMultiStart(16)                  // 16 independent simplices, parallel; or UseAllProcessors()
    .WithMaxEvaluations(200_000)
    .Build()
    .Run();
```

## Hybridizing with Differential Evolution

Install the integration package:

```sh
dotnet add package DotNetNelderMead.DifferentialEvolution
```

**Sequential handoff** — polish a global-search result with a local Nelder–Mead refinement. Because
the DE result is an `ISolution`, it seeds the simplex directly:

```csharp
using DotNetNelderMead;

var de = DifferentialEvolutionBuilder.ForFunction(evaluator) /* ... */ .Build();
var deResult = await de.RunAsync();
deResult.MoveCursorToBestIndividual();

var refined = NelderMeadBuilder
    .ForFunction(evaluator)
    .WithBounds(lowerBound, upperBound)
    .StartingFrom(deResult.IndividualCursor)   // ISolution → start point
    .Build()
    .Run();
```

**Memetic / in-pipeline** — run a Nelder–Mead polish every *N* generations *inside* the DE loop,
feeding the improvement straight back into the population (SHADE / L-SHADE adaptive state is
preserved):

```csharp
using DotNetNelderMead.DifferentialEvolution;

var de = DifferentialEvolutionBuilder
    .ForFunction(evaluator)
    .WithBounds(lowerBound, upperBound)
    .WithPopulationSize(60)
    .WithUniformPopulationSampling()
    .WithJde()
    .WithTerminationCondition(new LimitGenerationNumberTerminationStrategy(500))
    .UseAllProcessors()
    .WithNelderMeadLocalSearch(evaluator, everyNGenerations: 25)
    .Build();

var result = await de.RunAsync();
```

## License

This project is licensed under the MIT License. See the `LICENSE` file for more details.
