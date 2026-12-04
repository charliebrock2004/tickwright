---
title: Server-authoritative movement
---

# Server-authoritative movement

The program behind the [getting started](/guide/getting-started) guide. A client walks at 3 m/s, predicting its own movement, and on its 30th send claims a 50 m jump forward. The server refuses the teleport, the client snaps back to the server's position, and walking resumes.

```bash
dotnet run --project examples/QuickStart -c Release
```

```text
Server tick: 40
Server says the player is at x = 5.85
Refused claims: Teleport
```

## What to look at

- The client never tells the server anything but a claimed position (`Move`).
- The server refills each body's movement budget every tick and validates each claim against it.
- The client compares its prediction with `client.Latest` and snaps back when they disagree by more than a step. A real client would use a [`Reconciler`](/docs/networking#reconciliation) for this.

## Source

<<< @/../examples/QuickStart/Program.cs{csharp}

[View on GitHub](https://github.com/charliebrock2004/tickwright/blob/main/examples/QuickStart/Program.cs)
