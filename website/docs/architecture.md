---
title: Architecture
---

# Architecture

## Principles

1. **The simulation is the only author of state.** Clients send intents; the authority decides. Presentation reacts to facts (events, snapshots), never the reverse.
2. **Fixed ticks, not frame time.** Rules run at a fixed rate. Real time is converted to whole ticks at the edge (`FixedStepper`), so the rules never see a variable `dt`.
3. **Deterministic order.** Anything iterated during a tick is iterated in a defined order (join order for participants). Dictionaries and arrival order never decide outcomes.
4. **Bounded memory.** Event logs, rewind buffers, reconcilers and snapshot buffers have fixed capacities and say what they drop.
5. **Engine and transport independence.** No package references Unity, Godot, a socket library or a serializer. You bring those.

## Packages

<div class="package-graph">
  <div><strong>Tickwright.Core</strong><span>TickRate · FixedStepper · DeterministicRandom · Scatter · BoundedEventLog · StateHasher</span></div>
  <div><strong>Tickwright.Authority</strong><span>→ Core<br>AuthorityHost · IntentQueue · MovementValidator · BlockerSet · RewindBuffer · InterestFilter</span></div>
  <div><strong>Tickwright.Networking</strong><span>→ Authority<br>IntentEnvelope · ISimEndpoint · LoopbackEndpoint · SendClock · Reconciler · SnapshotBuffer · SimulatedLink</span></div>
  <div><strong>Tickwright.Diagnostics</strong><span>→ Authority<br>RecordingSimulation · ReplayVerifier · RollingTimings · TimingHistogram</span></div>
</div>

References point one way only. Nothing depends on Networking or Diagnostics, so a single-player or lockstep game can use Core and Authority alone.

## One tick on the authority

1. At any time during a frame, the game calls `host.Submit(participant, intent)`. The intent goes into an `IntentQueue`; if the same participant sends two before the next tick, your merge rule combines them.
2. Once per frame the game calls `host.Advance(frameSeconds)`. The host's `FixedStepper` works out how many whole ticks are due, up to a cap.
3. For each due tick the host takes one frame from the queue (one slot per participant, in join order), calls your `Step(tick, frame)`, and raises `Stepped(tick)` so snapshots can be built and sent.

Tests and servers that drive time themselves call `host.StepOnce()` instead of `Advance`.

## Client and server

1. The client predicts its own movement so input feels instant, and records each prediction with `Reconciler.Record(sequence, position)`.
2. It sends an `IntentEnvelope` (protocol version, sequence number, last server tick seen, intent), paced by `SendClock`.
3. The transport refuses a wrong protocol version and stale or replayed sequence numbers, then submits the intent **for the participant bound to that connection**. The envelope carries no participant id, so a client cannot speak for another body.
4. The server's rules check the claim with `MovementValidator.Validate`.
5. The server sends each client a snapshot, filtered by `InterestFilter`, with the last sequence it applied.
6. The client calls `Reconciler.Check(appliedSequence, serverPosition)` and ignores, smooths or snaps; it draws other players from a `SnapshotBuffer`, slightly in the past.

`LoopbackEndpoint` runs steps 2–5 in process, which is how the [getting started](/guide/getting-started) guide and the tests work without a network.

## Threading

Nothing in Tickwright is thread-safe. Call the host and your simulation from the thread that owns the simulation, and keep `Step` single-threaded or make any parallel work order-independent.

## Origin

Tickwright was extracted from the pure C# simulation of a game in development and generalised: generic intent and snapshot types, a pluggable merge rule, blockers driven by predicates instead of game flags, and new pieces (state hashing, interpolation, simulated network, recording and replay) designed for the toolkit.
