---
title: Basic simulation
---

# Basic simulation

Two hundred balls bounce in a box. Rendering frames arrive at uneven intervals, as they do on real hardware, and `FixedStepper` turns them into exact 30 Hz ticks. The program runs the world twice with the same world seed but **different frame timings**, and proves both runs end in exactly the same state by hashing it.

```bash
dotnet run --project examples/BasicSimulation -c Release
```

```text
Run A: 300 ticks, final state …
Run B: 300 ticks, final state …
Tick cost: median … ms, p95 … ms, max … ms
OK: different frame timings, identical simulation.
```

The two hashes are equal; the timings depend on your machine.

## What to look at

- `stepper.Advance(frame)` returns how many whole ticks are due; the world only ever steps by `rate.DeltaTime`.
- All randomness comes from seeded `DeterministicRandom` generators, one for the world and one for the fake frame clock.
- `StateHasher` folds every float of the world into one value; `RollingTimings` reports what each tick cost.

## Source

<<< @/../examples/BasicSimulation/Program.cs{csharp}

[View on GitHub](https://github.com/charliebrock2004/tickwright/blob/main/examples/BasicSimulation/Program.cs)
