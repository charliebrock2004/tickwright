---
title: Features
---

# Features

Tickwright is four small libraries. Each one depends only on the one below it and on the .NET base class library, so you take only what you need. Everything listed here exists in the current release; planned work is on the [roadmap](/roadmap).

<div class="package-graph">
  <div><strong>Tickwright.Core</strong><span>No dependencies</span></div>
  <div><strong>Tickwright.Authority</strong><span>Depends on Core</span></div>
  <div><strong>Tickwright.Networking</strong><span>Depends on Authority</span></div>
  <div><strong>Tickwright.Diagnostics</strong><span>Depends on Authority</span></div>
</div>

## Tickwright.Core

| Type | What it does |
| --- | --- |
| [`TickRate`](/api/core#tickrate) | A fixed tick rate, with conversions between ticks and seconds. |
| [`FixedStepper`](/api/core#fixedstepper) | Turns variable frame time into whole fixed ticks, with a cap on catch-up and an interpolation `Alpha`. |
| [`DeterministicRandom`](/api/core#deterministicrandom) | A seeded, integer-based generator with a pinned sequence and unbiased integer ranges. Its state can be saved. |
| [`Scatter`](/api/core#scatter) | Seeded, jittered-grid placement for decoration such as trees or rocks. |
| [`BoundedEventLog<T>`](/api/core#boundedeventlog-t) | A capped list of facts raised during a tick and drained once afterwards. |
| [`StateHasher`](/api/core#statehasher) | A stable 64-bit hash of simulation state; floats are hashed bit-exactly. |

## Tickwright.Authority

| Type | What it does |
| --- | --- |
| [`AuthorityHost<TIntent>`](/api/authority#authorityhost-tintent) | Runs your rules at a fixed rate, feeding them intents in join order. Works in process, as a listen server or behind a transport. |
| [`IAuthoritativeSimulation<TIntent>`](/api/authority#iauthoritativesimulation-tintent) | The interface your rules implement: `OnJoin`, `OnLeave`, `Step`. |
| [`IntentQueue<TIntent>`](/api/authority#intentqueue-tintent) | Collects intents between ticks; merges two from one player with your own rule. |
| [`MovementValidator`](/api/authority#movementvalidator) | Checks positions claimed by client-predicted movement: speed, teleport, fall, climb and walls. |
| [`BlockerSet`](/api/authority#blockerset), [`RectBlocker`](/api/authority#rectblocker) | Walls and gates the server enforces, whatever the client's physics says. |
| [`RewindBuffer<T>`](/api/authority#rewindbuffer-t) | One value per tick for lag compensation ("where was the target at tick 1040?"). |
| [`InterestFilter`](/api/authority#interestfilter) | Leaves distant entities out of a player's snapshot. |

## Tickwright.Networking

Tickwright does not open sockets. It defines the contract and gives you everything around it.

| Type | What it does |
| --- | --- |
| [`ISimEndpoint<TIntent, TSnapshot, TEvent>`](/api/networking#isimendpoint-tintent-tsnapshot-tevent) | The client-side contract. Your game code talks only to this. |
| [`IntentEnvelope<TIntent>`](/api/networking#intentenvelope-tintent) | What a client sends: protocol version, sequence, last server tick seen, intent. |
| [`LoopbackEndpoint`](/api/networking#loopbackendpoint-tintent-tsnapshot-tevent) | An in-process endpoint that applies the same rules a server should: wrong protocol, stale or replayed sequences are refused. |
| [`SendClock`](/api/networking#sendclock) | Paces sends to the server tick rate, whatever the frame rate. |
| [`Reconciler`](/api/networking#reconciler) | Compares predicted and server positions and says whether to ignore, smooth or snap. |
| [`SnapshotBuffer<T>`](/api/networking#snapshotbuffer-t) | Interpolates other players between snapshots. |
| [`SimulatedLink<T>`](/api/networking#simulatedlink-t) | Seeded latency, jitter and loss for tests: the same seed is the same network every run. |

## Tickwright.Diagnostics

| Type | What it does |
| --- | --- |
| [`RecordingSimulation<TIntent>`](/api/diagnostics#recordingsimulation-tintent) | Wraps your rules and records every tick's intents and state hash. |
| [`ReplayVerifier`](/api/diagnostics#replayverifier) | Replays a recording into a fresh world and reports the first tick that differs. |
| [`RollingTimings`](/api/diagnostics#rollingtimings) | Median, p95 and over-budget share over the last N ticks. |
| [`TimingHistogram`](/api/diagnostics#timinghistogram) | Fixed-memory percentiles over a whole session. |

## Design rules

- **The simulation is the only author of state.** Clients send intents; the authority decides.
- **Fixed ticks, not frame time.** Rules never see a variable `dt`.
- **Deterministic order.** Participants are processed in join order; arrival order and dictionary order never decide outcomes.
- **Bounded memory.** Every buffer has a capacity and reports what it drops.
- **No lock-in.** No reference to Unity, Godot, a socket library or a serializer.

## What it does not do

Tickwright is not a game engine, a physics engine, a transport or a serializer, and it does not provide matchmaking or hosting. It does not enforce collision with anything the server does not model; see [movement validation](/docs/movement-validation#limits).
