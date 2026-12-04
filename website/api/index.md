---
title: API reference
---

# API reference

These pages are generated from the compiled assemblies and their XML documentation comments by [`tools/ApiDocGen`](https://github.com/charliebrock2004/tickwright/tree/main/tools/ApiDocGen). CI regenerates them on every change and fails if they are out of date, or if any public member has no documentation.

| Package | Namespace | Contents |
| --- | --- | --- |
| [Tickwright.Core](/api/core) | `Tickwright` | Ticks and stepping, seeded randomness, scatter, event log, state hashing |
| [Tickwright.Authority](/api/authority) | `Tickwright.Authority` | Authority host, intent queue, movement validation, blockers, rewind buffer, interest filter |
| [Tickwright.Networking](/api/networking) | `Tickwright.Networking` | Endpoint contract, loopback endpoint, send pacing, reconciliation, interpolation, simulated network |
| [Tickwright.Diagnostics](/api/diagnostics) | `Tickwright.Diagnostics` | Recording, replay verification, tick timings |

The same documentation appears in your IDE: each package ships its XML documentation file.
