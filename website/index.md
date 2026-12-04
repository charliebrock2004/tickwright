---
layout: home
title: Tickwright
titleTemplate: Server-authoritative multiplayer toolkit for .NET

hero:
  name: Tickwright
  text: Server authority and deterministic simulation for .NET games
  tagline: Fixed-step ticks, a host that orders player intents, movement validation that catches speed and teleport hacks, networking helpers and replay verification. No engine or transport lock-in, no third-party dependencies.
  actions:
    - theme: brand
      text: Get started
      link: /guide/getting-started
    - theme: alt
      text: Read the docs
      link: /docs/architecture
    - theme: alt
      text: View on GitHub
      link: https://github.com/charliebrock2004/tickwright

features:
  - title: Tickwright.Core
    details: TickRate and FixedStepper turn frame time into whole fixed ticks. Seeded DeterministicRandom, StateHasher and a bounded event log keep runs reproducible.
    link: /docs/simulation-core
    linkText: Simulation core
  - title: Tickwright.Authority
    details: AuthorityHost drives your rules with intents in a fixed order. MovementValidator, walls and gates, a rewind buffer for lag compensation and interest filtering.
    link: /docs/authority-model
    linkText: Authority model
  - title: Tickwright.Networking
    details: The client contract (ISimEndpoint, IntentEnvelope), an in-process LoopbackEndpoint, send pacing, reconciliation, interpolation and a seeded simulated network.
    link: /docs/networking
    linkText: Networking
  - title: Tickwright.Diagnostics
    details: Record a session, replay it into a fresh world and find the exact tick where it diverged. Rolling and whole-session tick timings.
    link: /docs/recording-and-replay
    linkText: Recording and replay
---

## What it looks like

The rules are one class. The host feeds it intents in join order at a fixed rate; the client talks to it through the same interface a real network connection would implement.

<<< @/../examples/QuickStart/Program.cs#host{csharp}

<<< @/../examples/QuickStart/Program.cs#world{csharp}

Every sample on this site is imported from code that CI compiles and runs, so the samples cannot fall out of step with the library. [Start the five-minute guide](/guide/getting-started).

## Status

Tickwright is a **0.1 preview** licensed under Apache-2.0. All four packages target `netstandard2.1` and `net8.0`, are written in C# 9 so Unity can compile them, and are tested in CI on Linux, Windows and macOS (117 tests). See [installation](/guide/installation) for how to get the packages and the [roadmap](/roadmap) for what is planned next.

It was extracted from the simulation code of a game in development and is maintained by one person. Bug reports, questions and contributions are welcome: see [Community](/community).
