---
title: Simulation core
---

# Simulation core

`Tickwright.Core` has no dependencies. It gives a simulation the three things it needs to be reproducible: fixed time, seeded randomness and a way to compare state.

## Fixed ticks

A `TickRate` is a whole number of ticks per second. A `FixedStepper` turns the variable frame time your engine gives you into whole ticks:

<<< @/../examples/DocSnippets/Program.cs#fixed-stepper{csharp}

- `Advance` returns how many ticks are due. It never returns more than `MaxStepsPerAdvance` (5 by default); the excess time is dropped and added to `DroppedSeconds` rather than queued, so a long hitch does not cause a spiral of catch-up ticks.
- `Alpha` (0–1) is how far real time has moved into the next tick. Blend the previous and current state by it when rendering.
- Frame times that are negative, NaN or infinite are ignored.

`AuthorityHost` owns a `FixedStepper` (`host.Stepper`), so most games use it indirectly.

## Seeded randomness

`DeterministicRandom` is a small seeded generator. Its sequence is pinned by tests and treated as part of the public contract: changing it is a breaking change.

<<< @/../examples/DocSnippets/Program.cs#random{csharp}

It is a mutable struct. Store it in a field (not a `readonly` field, and not a copy) and keep `State` in your world state if you snapshot or roll back.

`Scatter.JitteredGrid` uses the same generator to place decoration deterministically on a jittered grid; see the [API reference](/api/core#scatter).

## Hashing state

`StateHasher` folds values into a stable 64-bit hash. Add every value that matters, in a fixed order:

<<< @/../examples/DocSnippets/Program.cs#hasher{csharp}

Floats and doubles are hashed bit-exactly, with NaN and negative zero canonicalised, so the first tick where any value differs in any bit gives a different hash. [Recording and replay](/docs/recording-and-replay) builds on this.

## Events

Rules often raise facts during a tick ("door opened", "item granted") that presentation or networking consume afterwards. `BoundedEventLog<T>` holds them with a hard cap:

<<< @/../examples/DocSnippets/Program.cs#event-log{csharp}

When the cap is reached, further events are counted in `Dropped` and discarded, so a host that forgets to drain cannot grow memory without bound.
