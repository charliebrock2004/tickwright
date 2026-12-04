---
title: Recording and replay
---

# Recording and replay

A simulation is deterministic when the same starting state and the same inputs always produce the same result. That makes replays, bug reproduction and some anti-cheat designs possible, but it is easy to break by accident. `Tickwright.Diagnostics` tells you precisely when and where it breaks.

## Recording

Wrap your simulation in a `RecordingSimulation` and give it a function that hashes your state. The host drives the recorder; the recorder drives your rules and stores each tick's intents and resulting hash:

<<< @/../examples/MultiplayerExample/Program.cs#record{csharp}

## Hashing your state

Fold every piece of state that affects later ticks into a [`StateHasher`](/docs/simulation-core#hashing-state), in a fixed order. The multiplayer example keeps its bodies in a `SortedDictionary` so the order never changes:

```csharp
public ulong Hash()
{
    var hasher = new StateHasher().Add(GateOpen);
    foreach (var (id, (position, budget)) in _bodies)
        hasher.Add(id).Add(position.X).Add(position.Y).Add(position.Z).Add(budget.Bank).Add(budget.Ascent);
    return hasher.Value;
}
```

(This method is part of the `World` class shown in full on the [multiplayer example](/examples/multiplayer) page.)

## Verifying

Replay the recording into a fresh world built from the same starting state:

<<< @/../examples/MultiplayerExample/Program.cs#replay{csharp}

The `ReplayReport` says either `Replay matched over 600 ticks.` or which tick diverged, with the expected and actual hashes (`DivergedAtTick`, `ExpectedHash`, `ActualHash`). Because floats are hashed bit-exactly, the reported tick is the first one where any hashed value differed in any bit.

## What Tickwright controls

- **Tick length.** Rules only ever see whole fixed ticks.
- **Input order.** Intents are delivered in join order.
- **Randomness.** `DeterministicRandom` is seeded and integer-based.

## What you control

- **Iteration order.** Do not iterate a `Dictionary` or `HashSet` to decide outcomes: their order is not specified. Use a `SortedDictionary`, a list in join order, or sort first.
- **Time and environment.** Never read `DateTime.Now`, `Stopwatch`, `Environment.TickCount` or thread timing inside `Step`.
- **Floating point.** The same build on the same CPU architecture is normally reproducible. Different runtimes, JIT tiers or architectures can differ in the last bit; for cross-platform lockstep, use fixed-point maths.
- **Intents.** Recordings store intents by value, so intents must be immutable.

## Limits

Recordings live in memory and cannot yet be saved to a file; that is on the [roadmap](/roadmap).
