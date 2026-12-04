---
title: Authority model
---

# Authority model

In a server-authoritative game, clients say what they *want* to do and the server decides what *happens*. `Tickwright.Authority` is the server half: a host that runs your rules at a fixed rate and feeds them player intents in a fixed order.

## Your rules

Implement `IAuthoritativeSimulation<TIntent>` with your own world state. It is the only place where state changes:

```csharp
public interface IAuthoritativeSimulation<TIntent>
{
    void Step(long tick, IReadOnlyList<ParticipantIntent<TIntent>> intents);
    void OnJoin(string participantId);
    void OnLeave(string participantId);
}
```

`Step` receives one `ParticipantIntent` per participant, in join order, every tick. A participant that sent nothing this tick still has a slot, with `Received == false`, so per-tick work such as refilling a movement budget happens for everyone. A complete implementation is on the [getting started](/guide/getting-started#_3-write-the-rules) page.

## The host

<<< @/../examples/DocSnippets/Program.cs#host-lifecycle{csharp}

| Member | Use |
| --- | --- |
| `Advance(seconds)` | Driven by real time from your game loop. Runs up to `maxStepsPerAdvance` ticks (5 by default) and drops the rest. |
| `StepOnce()` | Runs exactly one tick now. For tests, replays and servers that own their clock. |
| `Tick` | The next tick number to run, starting at 0. |
| `Stepped` | Raised after each tick with the tick number that ran: build and send snapshots here. |
| `Stepper` | The fixed-step clock, for `Alpha` and `DroppedSeconds`. |
| `Participants` | Participant ids in join order. |

The host is not thread-safe. Call it from the thread that owns the simulation.

## Merging intents

Clients usually send once per tick, but jitter means two intents from one player sometimes arrive before a tick runs. By default the newest one wins. Pass an `IntentMerge<TIntent>` to keep information that must not be lost, such as a button press:

<<< @/../examples/DocSnippets/Program.cs#input{csharp}

<<< @/../examples/DocSnippets/Program.cs#merge{csharp}

## Trust nothing the client says

An intent should describe what the player is *trying* to do, never an outcome. Send "I pressed attack at this aim", not "I hit them for 40". Where a game lets the client move its own body for responsiveness, the intent is a claimed position and the server checks it with the [movement validator](/docs/movement-validation).

Two further tools help the server stay authoritative without punishing honest players on bad connections.

### Lag compensation

When a client says "I fired at tick 104", test the shot against where the target was at tick 104, not where it is now. `RewindBuffer<T>` keeps one value per tick for a fixed window:

<<< @/../examples/DocSnippets/Program.cs#rewind{csharp}

Bound how far back you rewind (the buffer capacity) so a client cannot claim an arbitrarily old tick.

### Interest management

Send each player only what is near them. That saves bandwidth and limits what a modified client can learn about distant players:

<<< @/../examples/DocSnippets/Program.cs#interest{csharp}
