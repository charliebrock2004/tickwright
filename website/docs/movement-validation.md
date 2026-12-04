---
title: Movement validation
---

# Movement validation

Players expect their character to respond instantly, so most action games let the client move its own body and tell the server where it ended up. `MovementValidator` is the server's half of that bargain: it accepts honest claims, including ones bunched up by network jitter, and refuses ones no honest client could make.

## The per-tick pattern

Two calls, both in your `Step`:

- `MovementValidator.Refill(ref budget, limits, bursting, speedScale)` **once per tick for every moving body**, whether or not a claim arrived.
- `MovementValidator.Validate(ref budget, current, claim, limits, blocker)` for each claim that arrived. It returns a `MoveCheck`: `Accepted`, `Verdict`, and `Position`, which is the claim when accepted and the current position when refused.

This is the rule class from the [multiplayer example](/examples/multiplayer), with a wall whose gate opens at tick 200:

<<< @/../examples/MultiplayerExample/Program.cs#world{csharp}

Refilling every tick, not only when a claim arrives, lets one late packet legally cover two ticks. The bank cap (`BankSeconds`) stops a client from idling to save up a burst.

When a claim is refused, the body stays where the server last agreed, so every later claim is measured from there. The client must snap back to the server position: see [reconciliation](/docs/networking#reconciliation).

## Verdicts

| `MoveVerdict` | Refused when | Typical cheat |
| --- | --- | --- |
| `Invalid` | A coordinate is NaN or infinite | Malformed packet |
| `Teleport` | The 3D distance exceeds `TeleportDistance` | Teleport |
| `Speed` | Horizontal distance exceeds the banked budget plus `ClaimSlack` | Speed hack |
| `Fall` | Falling faster than `TerminalFallSpeed` | Rapid descent, map exploits |
| `Climb` | Accumulated steep rise exceeds the jump apex plus `ClimbSlack` | Fly hack |
| `Blocked` | The path crosses a closed blocker | Wall clipping, skipping a locked gate |

## Tuning `MovementLimits`

| Property | Default | Meaning |
| --- | --- | --- |
| `Rate` | 20 Hz | The server tick rate the budget is refilled at |
| `MaxSpeed` | 7 m/s | Fastest legal *sustained* horizontal speed |
| `BurstSpeed` | 9 m/s | Speed while `bursting: true` (dash, dodge) |
| `TeleportDistance` | 6 m | Any single claim further than this is refused outright |
| `ClaimSlack` | 0.15 m | Tolerance for floating-point error and step-ups, borrowed from the next tick |
| `BankSeconds` | 0.5 s | How much unused travel can be saved for late packets |
| `TerminalFallSpeed` | 40 m/s | Fastest legal fall |
| `JumpVelocity`, `Gravity` | 5.2 m/s, 18 m/s² | Must match the client's jump; they define the legal jump apex |
| `ClimbSlack` | 0.5 m | Extra rise allowed for stairs and slopes |

Set `MaxSpeed` to the fastest sustained speed your game allows (sprint plus any haste), not walking speed. Pass `bursting: true` to `Refill` only on ticks when the *server* agrees a burst is active, and pass `speedScale` for slows and hastes the server knows about.

The defaults come from a third-person action game and are a reasonable start for human-scale characters measured in metres, with Y up.

## Walls and gates

`BlockerSet` holds rectangles on the ground (X/Z) plane that reach from the ground to the sky. A predicate makes one a gate that opens and closes with game state:

<<< @/../examples/DocSnippets/Program.cs#walls{csharp}

A body that starts inside a closed blocker (it spawned there, or a gate shut on it) may always move out, so nobody is trapped. For other shapes, implement [`IMovementBlocker`](/docs/extension-points#custom-blockers).

## Limits

The validator trusts the client's collision with anything the server does not model: small props, terrain height, other players. If your game needs those enforced, check them in your simulation or run server-side physics. It also does not judge *direction*: a client may move anywhere within its budget. Combine it with your own checks where that matters.
