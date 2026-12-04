---
title: Diagnostics
---

# Diagnostics

Besides [recording and replay](/docs/recording-and-replay), `Tickwright.Diagnostics` measures how long your ticks take, so you find out that a tick is too expensive before players feel it.

## Tick timings

Time each `Step` with a `Stopwatch` and add the result in milliseconds:

<<< @/../examples/DocSnippets/Program.cs#timings{csharp}

| Type | Window | Use |
| --- | --- | --- |
| `RollingTimings` | The last N samples (`capacity`) | Live overlays and server health: `Median`, `P95`, `Max`, `Mean`, `OverBudgetShare` against `budgetMs` |
| `TimingHistogram` | The whole session, in fixed-width buckets | End-of-session reports: `Percentile(p)`, `CountAbove(ms)`, `MeanMs` |

Both use fixed memory however long the session runs.

A budget is the time one tick may take. At 20 Hz a tick happens every 50 ms, but the server also has to receive, serialise and send, and may host several worlds, so set the budget well below the tick interval.

The [basic simulation example](/examples/basic-simulation) times every tick and prints the median, p95 and maximum.

## Dropped time

When frames take longer than the stepper's cap allows (`maxStepsPerAdvance` ticks), the excess real time is dropped rather than run later. `host.Stepper.DroppedSeconds` keeps the total. If it keeps growing, either the process is stalling (a debugger, loading) or ticks cost too much; `RollingTimings` tells you which.

## Network statistics

`SimulatedLink<T>` counts `Sent`, `Delivered`, `Lost` and `InFlight`, and `LoopbackEndpoint` counts `DroppedEvents`, so tests can assert on them.
