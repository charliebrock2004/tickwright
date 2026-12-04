---
title: Extension points
---

# Extension points

Tickwright is deliberately small. These are the places designed for your code.

| Extension point | You provide | Used by |
| --- | --- | --- |
| [`IAuthoritativeSimulation<TIntent>`](/api/authority#iauthoritativesimulation-tintent) | Your game rules and world state | `AuthorityHost`, `RecordingSimulation`, `ReplayVerifier` |
| Your intent type `TIntent` | What a client may ask for | Every authority and networking type |
| [`IntentMerge<TIntent>`](/api/authority#intentmerge-tintent) | How two intents in one tick combine | `AuthorityHost`, `IntentQueue` |
| [`IMovementBlocker`](/api/authority#imovementblocker) | Walls of any shape | `MovementValidator.Validate` |
| `RectBlocker`'s `isClosed` predicate | When a gate is shut | `BlockerSet` |
| [`ISimEndpoint<TIntent, TSnapshot, TEvent>`](/api/networking#isimendpoint-tintent-tsnapshot-tevent) | A real transport | Your client code |
| [`SnapshotBuilder<TSnapshot>`](/api/networking#snapshotbuilder-tsnapshot) | What each player may see | `LoopbackEndpoint` |
| The hash function (`Func<ulong>`) | Which state matters | `RecordingSimulation`, `ReplayVerifier` |

## Custom blockers

`IMovementBlocker` has one method, `Blocks(from, to)`. Implement it for any shape the server can test: a circle, a navmesh query, a tile grid.

<<< @/../examples/DocSnippets/Program.cs#circle-blocker{csharp}

<<< @/../examples/DocSnippets/Program.cs#custom-blocker{csharp}

Follow the same rule as `BlockerSet`: always let a body leave a blocked area, so a gate closing on a player never traps them.

## Merge rules

See [merging intents](/docs/authority-model#merging-intents). A merge function must be pure: it is called inside the queue and its result is what the rules and recordings see.

## Transports

See [networking](/docs/networking#server-side) for the rules a server adapter must apply and what a client adapter implements. Reference adapters for real sockets are on the [roadmap](/roadmap); contributed adapters for transports you already use are welcome.
