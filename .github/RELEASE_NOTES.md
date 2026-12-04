First preview of Tickwright: engine-independent C# building blocks for server-authoritative multiplayer games and fixed-step simulations.

```bash
dotnet add package Tickwright.Networking --prerelease   # brings in Authority and Core
dotnet add package Tickwright.Diagnostics --prerelease  # optional
```

**Packages:** `Tickwright.Core`, `Tickwright.Authority`, `Tickwright.Networking`, `Tickwright.Diagnostics` (netstandard2.1 and net8.0, no third-party dependencies). Full list of changes: [CHANGELOG.md](https://github.com/charliebrock2004/tickwright/blob/main/CHANGELOG.md).

**Known limitations**
- Preview: the API may change before 1.0.
- Not yet verified inside a Unity editor or player build.
- No published benchmarks yet.
- Replay determinism is guaranteed only for the same build and platform.
- Types are not thread-safe.
- `MovementValidator` only knows about blockers the server models.

Licensed under the Apache License 2.0.
