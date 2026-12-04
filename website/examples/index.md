---
title: Examples
---

# Examples

Each example is a complete console program in the [`examples`](https://github.com/charliebrock2004/tickwright/tree/main/examples) folder. CI builds and runs all of them on Linux, Windows and macOS on every change, and each one checks its own result, so they always work with the current library.

| Example | Shows | Packages |
| --- | --- | --- |
| [Basic simulation](/examples/basic-simulation) | Fixed stepping from an uneven frame clock, seeded randomness, state hashing, tick timings | Core, Diagnostics |
| [Multiplayer](/examples/multiplayer) | A server and two clients over a laggy, lossy simulated network; a cheater held to the rules | All four |
| [Server-authoritative movement](/examples/server-authoritative-movement) | The getting-started program: client prediction, a refused teleport, snapping back | Core, Authority, Networking |
| [Replay](/examples/replay) | Recording a session and proving it replays bit for bit | Authority, Diagnostics |

## Run them

```bash
git clone https://github.com/charliebrock2004/tickwright.git
cd tickwright
dotnet run --project examples/BasicSimulation -c Release
dotnet run --project examples/MultiplayerExample -c Release
dotnet run --project examples/QuickStart -c Release
```

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
