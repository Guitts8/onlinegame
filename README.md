# Ashen Vigil *(working title)*

A short dark-fantasy arena action game made in **Unity 6 with C#**. Hold out against waves of hollowed creatures in a ruined chapel until dawn, choosing relics between waves to shape your build. Runs are 3–5 minutes and end with a score.

> **Status: in development — milestone 1 of 5.** Playable WebGL build on itch.io coming at milestone 5. This README lists what is built and what is planned; nothing below "Planned" is finished yet.

## Built so far

**Milestone 1 — movement, aim, dodge and camera**

- Camera-relative movement on a `CharacterController`, with separate acceleration and deceleration for responsive, non-floaty control.
- Aim with mouse (cursor projected onto the ground plane) or gamepad right stick; the last device used takes over automatically.
- Dodge roll with a speed curve, an invulnerability window and a cooldown. The peak speed is computed from the curve so the roll always covers the exact distance set in the Inspector.
- Top-down follow camera with aim lead and trauma-based screen shake (Perlin noise, shake = trauma²).
- Health system split into a plain C# rules class (`HealthPool`) and an event-driven component (`Health`), so the rules are unit tested without a scene.
- All input defined in code with the Input System (keyboard + mouse and gamepad at the same time), ready for a rebinding menu.

## Planned

| Milestone | Content |
| --- | --- |
| 2 | Melee combat with hit feedback (hit-stop, knockback, particles, sound) and enemies driven by a finite state machine |
| 3 | Wave spawner, object pooling, three enemy types, relic upgrades defined as ScriptableObjects |
| 4 | Main menu, pause, options (volume, control remapping), high score saved locally, short narrative intro and ending |
| 5 | Polish, performance pass for WebGL, itch.io release, gameplay GIF |

## Tech

- Unity 6 (LTS), C#, Universal Render Pipeline
- Input System (actions built in code)
- Unity Test Framework (EditMode tests)
- Assembly definitions for runtime code and tests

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

Developed by Raul Guilherme. Third-party art and audio will be listed here with their licenses.
