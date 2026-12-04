---
title: Multiplayer
---

# Multiplayer

A complete server-authoritative session with two clients over a bad network:

- The server runs a 20 Hz `AuthorityHost` and checks every claimed position with `MovementValidator`. A wall stands between x = 30 and x = 31 until its gate opens at tick 200 (ten seconds in).
- **alice** plays honestly: she predicts her own movement at walking speed and stops at the wall until the gate opens.
- **mallory** runs a speed hack (three times walking speed) and walks straight through the wall.
- Both connect through `SimulatedLink`: 80 ms latency, 30 ms jitter and 2% packet loss, seeded so every run is identical.
- The session is recorded and replayed into a fresh server to prove it is deterministic.

```bash
dotnet run --project examples/MultiplayerExample -c Release
```

The program exits with code 0 only if the honest player was never refused, the cheater was refused for both speed and the wall, and the replay matched; it ends with:

```text
  Replay matched over 600 ticks.
OK: the honest player was never refused; the cheater was held to the rules.
```

## Source

<<< @/../examples/MultiplayerExample/Program.cs{csharp}

[View on GitHub](https://github.com/charliebrock2004/tickwright/blob/main/examples/MultiplayerExample/Program.cs)
