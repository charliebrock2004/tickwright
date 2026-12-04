---
title: Networking
---

# Networking

Tickwright does not open sockets. It defines what crosses the wire, gives you an in-process implementation to develop and test against, and provides the client-side pieces every action game needs: send pacing, reconciliation and interpolation. Plugging in a real transport (raw UDP, LiteNetLib, ENet, WebSockets, Steam networking, Unity Transport) means writing two small adapters.

## The contract

- **Client to server:** `IntentEnvelope<TIntent>`: protocol version, sequence number, last server tick seen, intent. There is no participant id.
- **Server to client:** your snapshot type (what this player may see) and your event type (facts for presentation).
- **Client-side API:** `ISimEndpoint<TIntent, TSnapshot, TEvent>`:

```csharp
public interface ISimEndpoint<TIntent, TSnapshot, TEvent>
{
    string ParticipantId { get; }
    TSnapshot Latest { get; }
    long ServerTick { get; }
    int LastAcceptedSequence { get; }
    SendResult Send(in IntentEnvelope<TIntent> envelope);
    void DrainEvents(List<TEvent> into);
}
```

Write game code against the interface. `LoopbackEndpoint` implements it in process; your transport adapter implements it over a connection.

## Server side

When a connection authenticates, bind it to one participant id and call `host.Join(id)`. For each envelope received on that connection:

1. Refuse it if `Protocol` differs from your build's version.
2. Refuse it if `Sequence` is not greater than the last one you accepted from that connection (duplicates and replays).
3. Call `host.Submit(boundId, envelope.Intent)`. Never read a participant id from the message.

After each tick (`host.Stepped`), build each player's snapshot, leaving out what they should not see (`InterestFilter`), include the last sequence you accepted from them, and send it.

`LoopbackEndpoint` applies exactly these rules in process; read [its source](https://github.com/charliebrock2004/tickwright/blob/main/src/Tickwright.Networking/LoopbackEndpoint.cs) as a reference implementation.

## Client side

### Pacing sends

`SendClock` says when to send, so a client at 144 fps does not flood a 20 Hz server. Call `Due(frameSeconds)` every frame and send when it returns true; the [getting started loop](/guide/getting-started#_5-run-frames) shows it with prediction and a snap back to the server position.

### Reconciliation

The client predicts its own movement. When a snapshot arrives, compare the server's position with what the client predicted *for the same sequence*:

<<< @/../examples/DocSnippets/Program.cs#reconciler{csharp}

| `CorrectionKind` | When | What to do |
| --- | --- | --- |
| `None` | The error is below `IgnoreDistance`, or the sequence is unknown | Nothing |
| `Smooth` | Between `IgnoreDistance` and `SnapDistance` | Blend `Offset` in over a few frames |
| `Snap` | Above `SnapDistance` (typically a refused claim) | Move to the server position now |

The [multiplayer example](/examples/multiplayer) applies corrections like this:

<<< @/../examples/MultiplayerExample/Program.cs#reconcile{csharp}

### Interpolating other players

Other players are drawn slightly in the past, between two snapshots, so they move smoothly despite jitter:

<<< @/../examples/DocSnippets/Program.cs#interpolation{csharp}

An interpolation delay of two to three snapshot intervals is a common starting point.

## Serialisation

Use any serializer. Keep intents small: a quantised direction, a few button bits and, if you use claims, a position. Increment your protocol version whenever the layout changes.

## Testing networked code

`SimulatedLink<T>` stands in for the network: seeded latency, jitter and loss, ordered or unordered. The same seed gives the same network every run, so a flaky netcode bug becomes a reproducible one:

<<< @/../examples/DocSnippets/Program.cs#simulated-link{csharp}

The [multiplayer example](/examples/multiplayer) and the [end-to-end tests](https://github.com/charliebrock2004/tickwright/blob/main/tests/Tickwright.Integration.Tests/EndToEndTests.cs) run full sessions this way.
