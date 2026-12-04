---
title: Testing
---

# Testing

Tickwright is built to make game rules testable without a running engine, a clock or a network.

## Testing your game

- **Drive ticks directly.** Call `host.StepOnce()` instead of `Advance`: no clocks, no flaky timing.
- **Script the network.** Use `SimulatedLink<T>` with a fixed seed. The same seed gives the same latency, jitter and loss every run.
- **Guard determinism.** Add a replay test: record a scripted session with `RecordingSimulation`, verify it with `ReplayVerifier`, and assert `report.Matched`. When it fails, `DivergedAtTick` tells you where to start.
- **Keep the rules engine-free.** An `IAuthoritativeSimulation` with no `UnityEngine` or Godot types runs in plain `dotnet test`.

A test of the [getting started](/guide/getting-started) rules needs no clock or network. This one is compiled and run in CI; `Check` is the example's own assertion helper, so in xUnit or NUnit write `Assert.True` instead:

<<< @/../examples/DocSnippets/Program.cs#rules-test{csharp}

The [multiplayer example](/examples/multiplayer) is a complete session test: it exits with code 1 if the honest player is ever refused, the cheater is not held to the rules, or the replay diverges. CI runs it on every change.

## Tickwright's own tests

```bash
git clone https://github.com/charliebrock2004/tickwright.git
cd tickwright
dotnet test -c Release
```

| Project | Covers |
| --- | --- |
| `Tickwright.Core.Tests` | Tick rates, stepping edge cases (float drift, hitches, NaN), the pinned random sequence, scatter, event log, hashing |
| `Tickwright.Authority.Tests` | Intent ordering and merging, host lifecycle, every movement verdict, walls and gates, rewind buffer, interest filter |
| `Tickwright.Networking.Tests` | Loopback endpoint rules (protocol, stale sequence, leave, dispose, event cap), send pacing, reconciliation, interpolation, simulated link determinism |
| `Tickwright.Diagnostics.Tests` | Timing statistics, record and replay, divergence detection at the exact tick |
| `Tickwright.Integration.Tests` | A full server with two networked clients over latency, jitter and loss |

There are 117 tests. CI runs them on Linux, Windows and macOS, along with the examples, a formatting check, a vulnerable-package audit and package validation.

### Coverage

```bash
dotnet test -c Release --collect:"XPlat Code Coverage" --results-directory coverage
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:"coverage/**/coverage.cobertura.xml" -targetdir:coverage/report -reporttypes:"Html;TextSummary"
```
