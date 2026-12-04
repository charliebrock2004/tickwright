---
title: Getting started
---

# Getting started

In about five minutes you will build a server-authoritative loop: a server that runs fixed 20 Hz ticks, a client that predicts its own movement, and a validator that refuses a teleport hack. The finished program is [`examples/QuickStart`](https://github.com/charliebrock2004/tickwright/blob/main/examples/QuickStart/Program.cs); every block on this page is imported from it, and CI runs it on every change.

## 1. Create a project

```bash
dotnet new console -n MyGame
cd MyGame
dotnet add package Tickwright.Networking --prerelease
```

`Tickwright.Networking` brings in `Tickwright.Authority` and `Tickwright.Core`. If the package is not on nuget.org yet, see [installation](/guide/installation#build-the-packages-from-source).

Replace the contents of `Program.cs` with the blocks below, in order, under these `using` directives:

```csharp
using System.Numerics;
using Tickwright;
using Tickwright.Authority;
using Tickwright.Networking;
```

## 2. Decide what a client may say

A client never sends health, damage or items. It sends an **intent**: what the player is trying to do this tick. Here the intent is "I am at this position now", because the client moves its own character for instant feedback and the server checks the claim.

<<< @/../examples/QuickStart/Program.cs#intent{csharp}

Use an immutable struct or record: intents are queued, merged and recorded.

## 3. Write the rules

The rules live in one class implementing `IAuthoritativeSimulation<TIntent>`. `Step` is the only place state changes. It receives one slot per participant, always in join order, including participants that sent nothing this tick (`slot.Received == false`).

<<< @/../examples/QuickStart/Program.cs#world{csharp}

`MovementValidator.Refill` runs every tick, claim or not, so one late packet may legally cover two ticks. `Validate` returns the claimed position when it is accepted and the old position when it is refused.

## 4. Host it and connect a client

<<< @/../examples/QuickStart/Program.cs#host{csharp}

`LoopbackEndpoint` is the in-process implementation of `ISimEndpoint`. Client code talks only to the interface, so moving to a real network connection later changes one line. The snapshot here is just a position; in a real game it is whatever the player may see.

## 5. Run frames

<<< @/../examples/QuickStart/Program.cs#loop{csharp}

`host.Advance` converts frame time into whole ticks; at 60 fps and 20 Hz a tick runs every third frame. `SendClock` sends about once per tick.

## 6. Run it

```bash
dotnet run
```

```text
Server tick: 40
Server says the player is at x = 5.85
Refused claims: Teleport
```

Two seconds at 20 Hz is 40 ticks. The teleport was refused, the client snapped back to the server's position, and the other 39 steps of 0.15 m were accepted.

## Next steps

- [Multiplayer example](/examples/multiplayer): two clients over a laggy, lossy simulated network, a wall with a gate, and replay verification.
- [Architecture](/docs/architecture): how the pieces fit together.
- [Movement validation](/docs/movement-validation): tuning the limits for your game.
- [Recording and replay](/docs/recording-and-replay): finding the tick where two runs diverge.
