# CLAUDE.md — Ashen Vigil (working title)

Context and rules for working on this repository. Read this first, every session.

## Who and why

- Owner: **Raul Guilherme** (Brazil). Junior developer applying to **international junior gameplay programmer / Unity developer** roles. This game is the centerpiece of his game-dev portfolio.
- **Talk to Raul in Brazilian Portuguese.** Code, code comments and docs meant for recruiters (README) are in **English**. Study and setup guides in `docs/` are in **Portuguese**.
- Working agreement: **Claude writes most of the code; Raul assembles scenes in the Unity Editor, tests, and studies the code.** He must be able to explain every system in an interview. So every milestone ends with an update to `docs/ESTUDO.md` (concepts, why each decision, interview questions, exercises). Favor clear, well-named, commented code over clever code.
- Quality over speed. Scope: a small, complete, polished game beats a big unfinished one.

## The game

Short dark-fantasy **arena action** game, single-player, top-down 3D. A lone warden holds a ruined chapel against waves of hollowed creatures until dawn. Runs last 3–5 minutes and end with a score. Between waves the player picks 1 of 3 **relics** (upgrades). A short narrative intro and ending frame the run (Raul loves narrative games); the score and high score serve the competitive side (a separate ASP.NET Core leaderboard API may consume it later; do not build online features now).

Target platform: **WebGL** (playable on itch.io), plus Windows build. Keyboard + mouse and gamepad.

## Tech

- **Unity 6 LTS**, C#, **URP**, **Input System** (actions built in code in `Core/GameInput.cs`, no `.inputactions` asset), **Unity Test Framework**.
- No other packages without asking Raul first (explain why). Free CC0 art/audio (e.g. Kenney, Quaternius) is fine; record every third-party asset and its license in the README credits.
- WebGL constraints: no threads, avoid per-frame allocations (use object pooling for enemies, projectiles, VFX), keep draw calls and shader variants modest.

## Structure and conventions

```
Assets/_Project/
  Scripts/            assembly Game.Runtime (Game.Runtime.asmdef), namespaces Game.*
    Core/             shared systems: health, damage, cooldowns, input, math
    Player/           player movement, aim, combat
    CameraSystem/     camera
    (add: Combat/, Enemies/, Waves/, Relics/, UI/, Audio/, GameFlow/ as needed)
  Tests/EditMode/     assembly Game.Tests.EditMode
  Scenes/ Prefabs/ Data/ Art/ Audio/
docs/                 ESTUDO.md (study guide), MONTAGEM-ETAPA-N.md (editor steps per milestone)
```

- Namespaces mirror folders: `Game.Core`, `Game.Player`, `Game.Enemies`...
- **Rules in plain C#, Unity glue in MonoBehaviours.** Logic that can be tested without a scene goes in a plain class (see `HealthPool` vs `Health`, `Cooldown` taking `now` as a parameter) and gets EditMode tests.
- Systems talk through **C# events and interfaces** (`IDamageable`), not by reaching into each other.
- Inspector fields: `[SerializeField] private`, with `[Tooltip]`, `[Min]`/`[Range]` where useful. Tuning values live in the Inspector or in **ScriptableObjects** (`Data/`), not hard-coded.
- No `FindObjectOfType` / `GameObject.Find` in gameplay code; wire references in the Inspector or through a small composition root.
- Keep `Update` lean; cache components in `Awake`.

## Verifying work (important)

Claude cannot click in the Unity Editor. Be honest about what was and was not verified.

- **Compile errors:** after changing scripts, ask Raul to focus the Unity window (it recompiles), then read the Editor log:
  - Windows: `%LOCALAPPDATA%\Unity\Editor\Editor.log`
  - macOS: `~/Library/Logs/Unity/Editor.log`
  Search it for `error CS`.
- **Tests from the command line** (only when the project is closed in the Editor — Unity refuses to open a project twice):
  ```
  "<Unity.exe path>" -batchmode -projectPath . -runTests -testPlatform EditMode -testResults TestResults/editmode.xml -logFile -
  ```
  On Windows the editor is usually under `C:\Program Files\Unity\Hub\Editor\<version>\Editor\Unity.exe`. Ask Raul for the exact version folder the first time. Add `TestResults/` to `.gitignore` if you create it.
- Anything that needs the scene (feel, visuals, collisions) is verified by Raul in Play Mode: give him a short, concrete checklist of what to try.
- Scene and prefab setup: write step-by-step editor instructions in `docs/MONTAGEM-ETAPA-N.md`. Where it saves real work and stays readable, an Editor script (in an `Editor/` folder with its own editor-only asmdef) may build prefabs or scenes, but prefer manual steps Raul learns from.

## Git

- One branch per milestone (`etapa-2-combate`, ...), small commits, then a PR to `main` that Raul merges.
- Commit messages in Portuguese, short subject line, body with what changed.
- Never commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, builds.
- The README lists **only what is built** under "Built so far"; future work stays under "Planned". Never claim a feature that does not exist.

## Roadmap

| # | Milestone | Done when |
| --- | --- | --- |
| 1 | Movement, aim, dodge, camera, health, input | Written. **Not yet compiled/tested in Unity** — first task is to verify it (see `docs/MONTAGEM-ETAPA-1.md`). |
| 2 | Combat and enemies | 3-hit melee combo with hitboxes on animation timing (or timed windows), hit feedback (hit-stop, knockback, flash, particles, sound, camera trauma), one melee enemy driven by a finite state machine (idle → chase → telegraph → attack → recover → dead), damage to and from the player, player death. Tests for the FSM transitions and damage rules. |
| 3 | Waves and progression | Wave spawner from ScriptableObject wave definitions, object pooling, 3 enemy types (melee grunt, ranged caster, slow brute), relic upgrades as ScriptableObjects (pick 1 of 3 between waves), score with combo multiplier. |
| 4 | Game flow and UI | Main menu, pause, options (master/music/SFX volume, control remapping saved as JSON overrides, screen shake toggle), HUD (health, dodge cooldown, wave, score), game over and victory at dawn, local high score (PlayerPrefs), narrative intro and ending text. |
| 5 | Polish and release | Art/audio pass with CC0 assets, lighting, performance pass for WebGL, Windows + WebGL builds, itch.io page, gameplay GIF, final README, portfolio entry. |

After milestone 5, the game goes into Raul's portfolio site (repo `Guitts8/guitts8.github.io`, section `#jogos`): the site is bilingual — every visible text exists twice as `data-l="en"` / `data-l="pt"` siblings — and the game replaces the reserved card in the "game projects" grid. The three resumes (game dev, junior software, cybersecurity) also get a line for it.

## How to start each milestone

1. Read `docs/ESTUDO.md` for what exists.
2. Propose a short plan (systems, files, scene changes, tests) and wait for Raul's OK before writing code.
3. Implement on the milestone branch with tests for the plain-C# rules.
4. Write `docs/MONTAGEM-ETAPA-N.md` and the play-test checklist.
5. After Raul confirms it works, update `docs/ESTUDO.md`, the README ("Built so far" + status line), commit and open the PR.
