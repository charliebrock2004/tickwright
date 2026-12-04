---
title: Roadmap
---

# Roadmap

Priorities, not promises. Items move when someone needs them: tell us in an [issue](https://github.com/charliebrock2004/tickwright/issues) or a [discussion](https://github.com/charliebrock2004/tickwright/discussions/categories/ideas). The canonical copy is [ROADMAP.md](https://github.com/charliebrock2004/tickwright/blob/main/ROADMAP.md).

## 0.1 (preview, now)

Everything in the [changelog](https://github.com/charliebrock2004/tickwright/blob/main/CHANGELOG.md): stepping, authority host, movement validation, lag-compensation buffer, interest filtering, loopback endpoint, reconciliation, interpolation, simulated network, replay verification. Since then: this documentation site, with an API reference generated from the XML documentation and every code sample compiled and run in CI.

## 0.2: proving it in real engines

- A verified Unity sample (editor and IL2CPP player build), with conversion helpers in a separate `Tickwright.Unity` package.
- A Godot 4 (C#) sample.
- A BenchmarkDotNet suite for per-tick paths, with results published here, and allocation tests in CI.
- Recording serialisation: save a session to a file and replay it in a test.

## 0.3: networking adapters

- A reference UDP adapter (separate package) implementing `ISimEndpoint` over a real socket, with a dedicated-server example.
- Adapter samples for popular transports (for example LiteNetLib), contributed by people who use them.
- Snapshot delta compression helpers.

## Later, on demand

- A fixed-point maths type for cross-platform lockstep.
- Rollback helpers (state snapshot and restore around `IAuthoritativeSimulation`).
- Rate limiting and flood protection for intent queues.
- Visual inspection tooling: a timeline of ticks, intents and divergences.

## 1.0

A stable API, package validation against the 1.0 baseline, and at least one real game using it in production.
