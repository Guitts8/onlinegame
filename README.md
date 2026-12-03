# onlinegame *(working title)*

A short, single-player, **first-person** melee arena action game set in a dark medieval fantasy world, made in **Unity 6 with C#**. Enemies arrive in waves from every side; the goal is to survive until dawn. Runs last 3 to 5 minutes and end with a score on a local leaderboard.

> **Status: in development — milestone 1 of 5.** This README lists what is built and what is planned; nothing under "Planned" is finished yet.

## Built so far

**Foundations**

- Match-wide event hub (`GameEvents`) owned by a per-match composition root (`MatchContext`), with no global static state.
- Generic component pool on top of Unity's `ObjectPool<T>`, with prewarming and spawn/despawn callbacks.
- Unified damage contract: `IDamageable` and an immutable `DamageInfo` struct (amount, point, direction, knockback, source, flags).
- Health split into pure rules (`HealthPool`) and a component that raises events (`Health`).
- Stats with add and multiply modifiers, removable by source, ready for the upgrade system.
- Assembly definitions for runtime, editor and test code; EditMode unit tests for every piece of pure logic.

**First-person controller**

- Movement on a `CharacterController` with separate acceleration and deceleration, ground snapping, and a move-speed `Stat` that upgrades can modify.
- Mouse and gamepad look; yaw turns the body, pitch only tilts the head.
- Fast, high jump tuned by height and time-to-apex, heavier fall gravity, double jump, coyote time and jump buffering.
- Dash with stamina charges that refill one at a time, brief invulnerability, and a held height when used in the air.
- Explicit player state machine (enum plus a pure transition table).
- Provisional HUD showing the dash charges.
- All tuning values in `PlayerConfig` and `DashConfig` ScriptableObjects; input through one Input System actions asset.
- Editor tool that generates the grey-box test scene from code.

## Engineering decisions

| Decision | Why |
| --- | --- |
| Plain C# events on one `GameEvents` instance per match, handed out by `MatchContext` | Typed events are easy to trace ("Find all references" shows every listener) and cost nothing to raise with struct payloads. One instance per match means nothing to reset between runs, which matters because domain reload is disabled for fast iteration. |
| Composition root instead of singletons | Dependencies are visible in the Inspector and each system can be tested on its own. |
| Rules in plain C# classes, Unity glue in components (`HealthPool` / `Health`, `Cooldown`, `Stat`) | The rules run in unit tests without a scene. Time is passed in as a parameter, so tests control it. |
| `IDamageable` interface and a `readonly struct DamageInfo` passed by `in` | Any hittable object shares one contract; hit data is immutable and passed without copies or allocations. |
| `Stat` computes `(base + adds) × multipliers` and caches the result | Flat bonuses are boosted by percentage bonuses, the order players expect. Stats are read every frame and changed rarely, so the value is only recomputed after a change. |
| `ComponentPool<T>` wraps `UnityEngine.Pool.ObjectPool<T>` | Reuses a tested pool and adds what the game needs: placement before activation and `IPoolable` reset callbacks. The double-release check only runs in development builds. |
| Assembly definitions for runtime, editor and tests | Faster incremental compiles; tests and editor tools never ship in builds. |
| One `PlayerInputReader` is the only player component that knows the Input System | Bindings and devices can change without touching movement or combat code. |
| Mouse delta used as-is, stick input scaled by delta time | Mouse delta is already one frame of movement; scaling it by time would make sensitivity depend on frame rate. The stick is a rate. |
| `CharacterController` moved in `Update`, look on unscaled time | The controller is not simulated by the physics step, so moving it every rendered frame keeps body and camera in sync. Look ignores time scale so hitstop never freezes the player's aim. |
| Acceleration with a fixed rate (`MoveTowards`) instead of a lerp | Reaches top speed in a predictable time, independent of frame rate. |
| Jump defined by height and time-to-apex; gravity is derived (`g = 2h/t²`) | Designers tune what they feel, how high and how fast. A stronger fall gravity removes the floaty peak of a symmetric arc. |
| Jump and dash-charge rules in plain C# (`JumpRules`, `DashCharges`) | Coyote time, input buffering, air-jump refills and sequential recharge are edge-case heavy, so each rule is unit tested without a scene. |
| The dash asks the motor for a forced velocity instead of moving the controller itself | One component calls `CharacterController.Move`, so collisions and gravity stay in one place; knockback will reuse the same API. |
| Player states as an enum plus a pure transition table | Allowed transitions are readable in one place and testable; new states are one row each. |
| Dash and recharge timers on scaled time | During hitstop they freeze with the world, so a dash never moves or ends while the screen is frozen. |
| Test scene generated by an Editor script | Unity writes the scene file with valid references; the layout is reproducible and reviewable in a diff. |

## Performance

- Gameplay update loops use only structs and cached components, with no LINQ, string building or boxing, to avoid garbage-collector allocations per frame. Profiler captures will be added here to back this up once the game has enemies and effects.

## Planned

| Milestone | Systems |
| --- | --- |
| 1 | Melee combo with hitstop and knockback, player health, common enemy on a shared state machine, waves and spawning, dawn and victory, combo-based scoring, minimal screen flow |
| 2 | Throwable sub-weapons with ammo and pickup rules, shared projectile system, breakable props with drop tables, pooled blood decals, directional damage indicators, positional audio |
| 3 | Ranged and grabbing special enemies, two generals per match with an enraged state, per-type spawn limits |
| 4 | Upgrade choice between waves, executions, voice-line system with subtitles, intro and ending screens, persistent local leaderboard |
| 5 | Night-to-dawn lighting progression, licensed art and audio, tuning |

## Tech

- Unity 6, C#, Universal Render Pipeline
- Input System, AI Navigation (NavMesh)
- Unity Test Framework (EditMode and PlayMode)

## Project structure

```
Assets/_Project/
  Scripts/
    Runtime/
      Core/       damage, events, pooling, stats, timing
      GameFlow/   match composition root
      Player/     first-person movement, look, jump, dash, input and player states
      UI/         HUD
    Editor/       editor tools (test scene builder)
  Tests/
    EditMode/     unit tests for pure logic
    PlayMode/     scene tests
    Support/      helper components used by tests
  Input/          Input System actions
  Scenes/  Prefabs/  Data/  Art/  Audio/
```

## Running it

1. Open the project with Unity 6 (6000.6.12f1) through Unity Hub.
2. Open `Assets/_Project/Scenes/Sandbox.unity` and press Play. Controls: **WASD** move, **mouse** look, **Space** jump (press again in the air to double jump), **Left Shift** dash. Gamepad: left stick move, right stick look, **A** jump, **B** dash.
3. To rebuild the test scene: **Tools → Game → Create Sandbox Scene**.
4. Tests: **Window → General → Test Runner → EditMode → Run All**.

## Credits

Game design and creative direction: Raul Guilherme. Code written with AI pair-programming assistance (Claude); commits with AI collaboration carry a `Co-authored-by` trailer.

Third-party assets (art, audio, fonts) will be listed here with author and license.
