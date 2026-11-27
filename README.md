# onlinegame *(working title)*

A short, single-player, top-down 3D arena action game set in a dark-fantasy world, made in **Unity 6 with C#**. Enemies arrive in waves; runs are short and end with a score.

> **Status: in development — milestone 1 of 5.** A playable WebGL build on itch.io is planned for milestone 5. This README lists what is built and what is planned; nothing under "Planned" is finished yet.

## Built so far

**Milestone 1 — movement, aim, dodge and camera**

- Camera-relative movement on a `CharacterController`, with separate acceleration and deceleration for responsive control.
- Aim with mouse or gamepad right stick; the last device used takes over automatically.
- Dodge roll driven by an `AnimationCurve`, with an invulnerability window and a cooldown.
- Top-down follow camera with aim lead and screen shake.
- Health and damage system, and all input defined in code with the Input System (keyboard + mouse and gamepad at the same time).
- 17 EditMode unit tests.

## Engineering decisions

| Decision | Why |
| --- | --- |
| `CharacterController` instead of a `Rigidbody` for the player | Action games need instant, deterministic response; physics forces would add slide and latency. Gravity is handled explicitly. |
| Rules in plain C# classes, Unity glue in components (`HealthPool` / `Health`, `Cooldown`) | The rules run in unit tests without a scene. `Cooldown` receives the current time as a parameter, so tests control time. |
| Observer pattern: `Health` raises `Changed`, `Damaged`, `Died` events | UI, VFX and game flow react without the health system knowing they exist. |
| `IDamageable` interface and a `readonly struct DamageInfo` passed by `in` | Any hittable object shares one contract; hit data is immutable and passed without copies. |
| Dodge peak speed computed from the area under its speed curve | The curve's shape can be tuned freely while the dodge always covers the exact distance set in the Inspector. |
| Mouse aim projected onto a ground `Plane` instead of raycasting colliders | Aim stays stable when the cursor passes over walls or enemies; no physics query per frame. |
| Camera follows in `LateUpdate`; shake uses trauma² with Perlin noise | Following after all `Update` calls avoids one-frame lag jitter. Squared trauma keeps small hits subtle; Perlin noise keeps motion smooth. |
| Input actions built in code, single instance reset with `RuntimeInitializeOnLoadMethod` | Bindings are reviewable in diffs; the reset keeps play sessions clean when domain reload is disabled. |
| Assembly definitions for runtime code and tests | Faster incremental compiles; tests never ship in builds. |

## Performance

- Gameplay update loops use only structs and cached components, with no LINQ, string building or boxing, to avoid garbage-collector allocations per frame. Profiler captures will be added here to back this up once the game has enemies and effects.
- Object pooling is planned for enemies, projectiles and VFX (milestone 3), which matters most for the WebGL target.

## Planned

| Milestone | Systems |
| --- | --- |
| 2 | Melee combat with data-driven timings and hitboxes, input buffering, hit-feedback pipeline (hit-stop, knockback, particles, sound, screen shake), reusable finite state machine for enemy AI |
| 3 | Wave spawner from ScriptableObject definitions, object pooling, enemy archetype data, upgrade system, score and combo multiplier |
| 4 | Menus, pause, options (volume, control remapping, screen-shake toggle), HUD, game over and victory, local high score |
| 5 | Art and audio integration, lighting, WebGL performance pass with Profiler evidence, itch.io release, gameplay GIF |

## Tech

- Unity 6 (LTS), C#, Universal Render Pipeline
- Input System (actions built in code)
- Unity Test Framework (EditMode tests)

## Project structure

```
Assets/_Project/
  Scripts/
    Core/           health, damage, cooldowns, input, shared math
    Player/         movement, dodge, aim
    CameraSystem/   follow camera and screen shake
  Tests/EditMode/   unit tests for the rules above
  Scenes/  Prefabs/  Data/  Art/  Audio/
```

## Running it

1. Open the project with Unity 6 (LTS) through Unity Hub.
2. Open the scene in `Assets/_Project/Scenes/`.
3. Press Play. Controls: **WASD** move, **mouse** aim, **Space** dodge. Gamepad: left stick move, right stick aim, **A / Cross** dodge.
4. Tests: **Window → General → Test Runner → EditMode → Run All**.

## Credits

Game design and creative direction: Raul Guilherme. Code written with AI pair-programming assistance (Claude); commits with AI collaboration carry a `Co-authored-by` trailer.

Third-party assets (art, audio, fonts) will be listed here with author and license.
