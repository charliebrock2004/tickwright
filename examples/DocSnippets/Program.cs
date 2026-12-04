// DocSnippets: every code sample on the documentation website is imported from this file (or from the
// other examples) by its #region name. CI builds and runs it, and each section checks its own result,
// so a sample on the site cannot drift from the library.
using System.Numerics;
using Tickwright;
using Tickwright.Authority;
using Tickwright.Diagnostics;
using Tickwright.Networking;

int failures = 0;
void Check(bool condition, string what)
{
    Console.WriteLine((condition ? "ok   " : "FAIL ") + what);
    if (!condition)
        failures++;
}

{
    // #region fixed-stepper
    var rate = new TickRate(30);                 // 30 ticks per second
    var stepper = new FixedStepper(rate);
    int ticks = 0;
    foreach (double frameSeconds in new[] { 0.016, 0.033, 0.007, 0.050 })
    {
        int due = stepper.Advance(frameSeconds);  // whole ticks due this frame (capped)
        for (int i = 0; i < due; i++)
            ticks++;                              // world.Step(rate.DeltaTime);
        // Render here, blending the previous and current state by stepper.Alpha.
    }
    // #endregion fixed-stepper
    Check(ticks == stepper.TotalSteps && ticks == 3, "fixed stepper ran 3 ticks for 106 ms at 30 Hz");
}

{
    // #region random
    var a = new DeterministicRandom(seed: 42);
    var b = new DeterministicRandom(seed: 42);
    int damage = a.Range(10, 20);                 // 10..19, no modulo bias
    bool critical = a.Chance(0.1f);
    Check(damage == b.Range(10, 20) && critical == b.Chance(0.1f), "same seed, same sequence");
    ulong saved = a.State;                        // keep in your world state to snapshot or roll back
    // #endregion random
    Check(saved != 0, "random state is readable");
}

{
    // #region hasher
    var hasher = new StateHasher()
        .Add("player-1").Add(3.5f).Add(0f).Add(-2.25f)
        .Add(100)                                 // health
        .Add(true);                               // gate open
    ulong hash = hasher.Value;
    // #endregion hasher
    Check(hash == new StateHasher().Add("player-1").Add(3.5f).Add(0f).Add(-2.25f).Add(100).Add(true).Value, "hash is stable");
}

{
    // #region event-log
    var events = new BoundedEventLog<string>(capacity: 256);
    events.Add("door-opened");                    // during a tick
    events.Add("item-granted");

    var drained = new List<string>();
    events.DrainInto(drained);                    // after the tick: each event is read once
    // #endregion event-log
    Check(drained.Count == 2 && events.Count == 0 && events.Dropped == 0, "event log drains once");
}

{
    // #region walls
    bool gateOpen = false;
    var walls = new BlockerSet();
    walls.Add("castle-wall", minX: 30, minZ: -50, maxX: 31, maxZ: 50, isClosed: () => !gateOpen);

    var limits = new MovementLimits { MaxSpeed = 7f };
    MovementBudget budget = default;
    MovementValidator.Refill(ref budget, limits);

    var check = MovementValidator.Validate(ref budget, new Vector3(29.9f, 0, 0), new Vector3(30.2f, 0, 0), limits, walls);
    // check.Verdict == MoveVerdict.Blocked; check.Position is still (29.9, 0, 0)
    // #endregion walls
    Check(check.Verdict == MoveVerdict.Blocked && check.Position.X == 29.9f, "closed gate blocks");
    gateOpen = true;
    MovementValidator.Refill(ref budget, limits);
    Check(MovementValidator.Validate(ref budget, new Vector3(29.9f, 0, 0), new Vector3(30.2f, 0, 0), limits, walls).Accepted, "open gate lets through");
}

{
    // #region custom-blocker
    // Any shape the server can test: here, a circular pond nobody may walk into.
    var pond = new CircleBlocker(new Vector2(10, 10), radius: 3);
    var limits = new MovementLimits();
    MovementBudget budget = default;
    MovementValidator.Refill(ref budget, limits);
    var check = MovementValidator.Validate(ref budget, new Vector3(6.9f, 0, 10), new Vector3(7.1f, 0, 10), limits, pond);
    // #endregion custom-blocker
    Check(check.Verdict == MoveVerdict.Blocked, "custom blocker blocks");
}

{
    var world = new InputLog();
    var intent = new Input(Aim: 0.5f, Jump: false);
    double frameSeconds = 0.05;
    // #region host-lifecycle
    var host = new AuthorityHost<Input>(world, new TickRate(20));
    host.Join("player-1");             // calls world.OnJoin now
    host.Submit("player-1", intent);   // queued for the next tick; false if not joined
    host.Advance(frameSeconds);        // runs the ticks that are due
    host.Leave("player-1");            // calls world.OnLeave now
    // #endregion host-lifecycle
    Check(host.Tick == 1 && world.Last == intent && host.Participants.Count == 0, "host lifecycle");
}

{
    // #region merge
    // Two intents from one player before a tick runs: keep the newest aim, but never lose a jump.
    IntentMerge<Input> merge = (older, newer) => newer with { Jump = older.Jump || newer.Jump };
    var world = new InputLog();
    var host = new AuthorityHost<Input>(world, new TickRate(20), merge);
    host.Join("p1");
    host.Submit("p1", new Input(Aim: 0.1f, Jump: true));
    host.Submit("p1", new Input(Aim: 0.4f, Jump: false));
    host.StepOnce();                              // the rules see Aim 0.4, Jump true
    // #endregion merge
    Check(world.Last == new Input(0.4f, true), "merge keeps the jump");
}

{
    // #region rewind
    var history = new RewindBuffer<Vector3>(capacity: 20);    // one second at 20 Hz
    for (long tick = 100; tick <= 110; tick++)
        history.Record(tick, new Vector3(tick - 100, 0, 0));

    // A shot arrives saying "I fired at tick 104": test against where the target was then.
    if (history.TryGet(104, out var then))
        Console.WriteLine($"Target was at x = {then.X} at tick 104");
    // #endregion rewind
    Check(then.X == 4, "rewind returns the old position");
}

{
    // #region interest
    var filter = new InterestFilter(radius: 50f);
    var everyone = new[] { ("me", new Vector3(0, 0, 0)), ("near", new Vector3(30, 0, 0)), ("far", new Vector3(500, 0, 0)) };
    var visible = new List<(string Id, Vector3 Position)>();
    filter.Select(new Vector3(0, 0, 0), everyone, e => e.Item2, visible, isViewer: e => e.Item1 == "me");
    // visible: "me" and "near"
    // #endregion interest
    Check(visible.Count == 2 && visible.TrueForAll(v => v.Id != "far"), "interest filter drops distant entities");
}

{
    // #region reconciler
    var reconciler = new Reconciler { IgnoreDistance = 0.05f, SnapDistance = 2f };
    reconciler.Record(sequence: 7, claim: new Vector3(10, 0, 0));      // when the intent is sent

    // Later a snapshot says: "applied up to sequence 7, you are at x = 9.7".
    var correction = reconciler.Check(appliedSequence: 7, serverPosition: new Vector3(9.7f, 0, 0));
    // correction.Kind is Smooth: blend correction.Offset in over a few frames.
    // #endregion reconciler
    Check(correction.Kind == CorrectionKind.Smooth, "small error is smoothed");
}

{
    // #region interpolation
    var others = new SnapshotBuffer<Vector3>(capacity: 32);
    others.Add(time: 1.00, new Vector3(0, 0, 0));
    others.Add(time: 1.05, new Vector3(1, 0, 0));

    double renderTime = 1.025;                   // server time minus an interpolation delay
    if (others.TrySample(renderTime, out var from, out var to, out float t))
        Console.WriteLine($"Draw at {Vector3.Lerp(from, to, t)}");
    // #endregion interpolation
    Check(Math.Abs(t - 0.5f) < 1e-4f, "interpolates halfway");
}

{
    // #region simulated-link
    var conditions = new LinkConditions { Latency = 0.08, Jitter = 0.03, Loss = 0.02f, Ordered = true };
    var link = new SimulatedLink<int>(conditions, seed: 7);   // same seed, same network, every run
    var arrived = new List<int>();
    for (int i = 0; i < 100; i++)
    {
        double now = i * 0.05;
        link.Send(i, now);
        link.Receive(now, arrived);
    }
    link.Receive(now: 10, arrived);              // let everything in flight land
    // #endregion simulated-link
    Check(arrived.Count == link.Delivered && link.Lost + link.Delivered == 100, "simulated link accounts for every message");
}

{
    // #region timings
    var timings = new RollingTimings(capacity: 600, budgetMs: 2f);   // last 600 ticks, 2 ms budget
    var histogram = new TimingHistogram(maxMs: 50f, bucketMs: 0.25f);  // whole session
    foreach (float ms in new[] { 0.8f, 1.1f, 0.9f, 3.5f, 1.0f })
    {
        timings.Add(ms);
        histogram.Add(ms);
    }
    Console.WriteLine($"median {timings.Median:0.00} ms, p95 {timings.P95:0.00} ms, over budget {timings.OverBudgetShare:P0}");
    // #endregion timings
    Check(timings.Count == 5 && histogram.Count == 5 && timings.OverBudgetShare > 0, "timings recorded");
}

{
    // #region rules-test
    var world = new Walkers();
    var host = new AuthorityHost<Walk>(world, new TickRate(20));
    host.Join("p1");

    host.Submit("p1", new Walk(new Vector3(50, 0, 0)));   // a 50 m teleport in one tick
    host.StepOnce();                                       // no clock involved

    Check(world.Refused.SequenceEqual(new[] { MoveVerdict.Teleport }), "the teleport is refused");
    Check(world.PositionOf("p1") == Vector3.Zero, "the body stays where the server last agreed");
    // #endregion rules-test
}

if (failures > 0)
{
    Console.WriteLine($"{failures} snippet check(s) failed.");
    return 1;
}
Console.WriteLine("All documentation snippets behave as described.");
return 0;

// #region input
readonly record struct Input(float Aim, bool Jump);
// #endregion input

sealed class InputLog : IAuthoritativeSimulation<Input>
{
    public Input Last { get; private set; }

    public void OnJoin(string participantId)
    {
    }

    public void OnLeave(string participantId)
    {
    }

    public void Step(long tick, IReadOnlyList<ParticipantIntent<Input>> intents)
    {
        foreach (var slot in intents)
        {
            if (slot.Received)
                Last = slot.Intent;
        }
    }
}

// #region circle-blocker
sealed class CircleBlocker : IMovementBlocker
{
    readonly Vector2 _centre;
    readonly float _radius;

    public CircleBlocker(Vector2 centre, float radius)
    {
        _centre = centre;
        _radius = radius;
    }

    // Blocks a move that ends inside the circle. Leaving it is always allowed.
    public bool Blocks(Vector3 from, Vector3 to) =>
        Vector2.Distance(new Vector2(to.X, to.Z), _centre) < _radius
        && Vector2.Distance(new Vector2(from.X, from.Z), _centre) >= _radius;
}
// #endregion circle-blocker

readonly record struct Walk(Vector3 Claim);

/// <summary>The rules from the getting started guide, under another name.</summary>
sealed class Walkers : IAuthoritativeSimulation<Walk>
{
    readonly Dictionary<string, (Vector3 Position, MovementBudget Budget)> _bodies = new();
    readonly MovementLimits _limits = new() { MaxSpeed = 7f };

    public List<MoveVerdict> Refused { get; } = new();

    public void OnJoin(string participantId) => _bodies[participantId] = (Vector3.Zero, default);

    public void OnLeave(string participantId) => _bodies.Remove(participantId);

    public void Step(long tick, IReadOnlyList<ParticipantIntent<Walk>> intents)
    {
        foreach (var slot in intents)
        {
            var (position, budget) = _bodies[slot.ParticipantId];
            MovementValidator.Refill(ref budget, _limits);
            if (slot.Received)
            {
                var check = MovementValidator.Validate(ref budget, position, slot.Intent.Claim, _limits);
                if (!check.Accepted)
                    Refused.Add(check.Verdict);
                position = check.Position;
            }
            _bodies[slot.ParticipantId] = (position, budget);
        }
    }

    public Vector3 PositionOf(string id) => _bodies[id].Position;
}
