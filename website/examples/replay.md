---
title: Replay
---

# Replay

The [multiplayer example](/examples/multiplayer) records its whole session and replays it into a fresh server. These are the parts that do it.

## 1. Record

Put a `RecordingSimulation` between the host and your rules. It needs a function that hashes your state after each tick:

<<< @/../examples/MultiplayerExample/Program.cs#record{csharp}

## 2. Make the state hashable and deterministic

The rules keep bodies in a `SortedDictionary` so iteration order never changes, derive the gate state from the tick number, and hash everything that affects later ticks, including each body's movement budget:

<<< @/../examples/MultiplayerExample/Program.cs#world{csharp}

## 3. Verify

After the session, replay the recording into a new world built from the same starting state:

<<< @/../examples/MultiplayerExample/Program.cs#replay{csharp}

Output:

```text
  Replay matched over 600 ticks.
```

If the rules were not deterministic, for example because `Step` read the clock or iterated a `Dictionary`, the report would name the first tick whose hash differed. See [recording and replay](/docs/recording-and-replay) for the rules to follow.
