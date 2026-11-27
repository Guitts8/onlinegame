# CLAUDE.md — arena action game (working title: onlinegame)

Context and rules for working on this repository. Read this first, every session.
The section **"Diretrizes de Desenvolvimento e Portfólio de Jogos"** at the end was written by Raul and **takes precedence** over anything else in this file.

## Who and why

- Owner: **Raul Guilherme** (Brazil). Junior developer applying to **international junior gameplay programmer / Unity developer** roles. This game is the centerpiece of his game-dev portfolio.
- **Talk to Raul in Brazilian Portuguese.** Code, code comments and docs meant for recruiters (README) are in **English**. Study and setup guides in `docs/` are in **Portuguese**.
- Working agreement: **Claude writes most of the code; Raul leads architecture and all creative and game-design decisions, assembles scenes in the Unity Editor, tests, and studies the code.** He must be able to explain every system in an interview. So every milestone ends with an update to `docs/ESTUDO.md` (concepts, why each decision, interview questions, exercises).
- Favor clear, well-named code. Comment only the *why* (see section 2 of Raul's guidelines below).
- Quality over speed. Scope: a small, complete, polished game beats a big unfinished one.

## The game (scope decided by Raul)

- Single-player, top-down 3D **arena action**, **dark fantasy** setting, enemies arrive in **waves**, short runs that end with a **score** and a local high score.
- Everything creative — name, story, characters, enemies' identities, text, art and audio choices — and all game-design content (numbers, enemy behaviors, upgrades, wave composition) comes from Raul. Claude builds **data-driven systems** (ScriptableObjects, Inspector fields) so Raul can author that content without touching code. When a system needs content to be testable, use clearly labeled placeholders (`Enemy_Placeholder_A`, `TEXT_PLACEHOLDER`) and tell Raul what he needs to define.
- The score may later feed a separate ASP.NET Core leaderboard API. Do not build online features now.
- Target platform: **WebGL** (playable on itch.io), plus a Windows build. Keyboard + mouse and gamepad.

## Tech

- **Unity 6 LTS**, C#, **URP**, **Input System** (actions built in code in `Core/GameInput.cs`, no `.inputactions` asset), **Unity Test Framework**.
- No other packages without asking Raul first (explain why).
- Third-party assets are chosen by Raul (human-made, properly licensed, e.g. CC0). Record every one, with author and license, in the README credits.
- WebGL constraints: no threads, zero per-frame allocations in hot paths (object pooling for enemies, projectiles, VFX), modest draw calls and shader variants.

## Structure and conventions

```
Assets/_Project/
  Scripts/            assembly Game.Runtime (Game.Runtime.asmdef), namespaces Game.*
    Core/             shared systems: health, damage, cooldowns, input, math
    Player/           player movement, aim, combat
    CameraSystem/     camera
    (add: Combat/, Enemies/, Waves/, Upgrades/, UI/, Audio/, GameFlow/ as needed)
  Tests/EditMode/     assembly Game.Tests.EditMode
  Scenes/ Prefabs/ Data/ Art/ Audio/
docs/                 ESTUDO.md (study guide), MONTAGEM-ETAPA-N.md (editor steps per milestone)
```

- Namespaces mirror folders: `Game.Core`, `Game.Player`, `Game.Enemies`...
- **Rules in plain C#, Unity glue in MonoBehaviours.** Logic that can be tested without a scene goes in a plain class (see `HealthPool` vs `Health`, `Cooldown` taking `now` as a parameter) and gets EditMode tests.
- Systems talk through **C# events and interfaces** (`IDamageable`), not by reaching into each other.
- Inspector fields: `[SerializeField] private`, with `[Tooltip]`, `[Min]`/`[Range]` where useful. Tuning values live in the Inspector or in **ScriptableObjects** (`Data/`), not hard-coded.
- No `FindObjectOfType` / `GameObject.Find` in gameplay code; wire references in the Inspector or through a small composition root.
- Keep `Update` lean; cache components in `Awake`. Physics-driven logic goes in `FixedUpdate`, visuals and input in `Update`/`LateUpdate`.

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
- Use the Unity Profiler (ask Raul to capture) to back any performance claim before it goes in the README.

## Git

- One branch per milestone (`etapa-2-combate`, ...), then a PR to `main` that Raul merges.
- **Never commit before Raul has reviewed the changes and explicitly said OK.** Show what changed (files and a short summary, or the diff) and wait.
- Atomic commits with **Conventional Commits**: `type(scope): description`, types like `feat`, `fix`, `perf`, `refactor`, `test`, `docs`, `chore`. Description in Portuguese, stating the technical impact. Example: `feat(combat): implementa buffer de input para ataque pesado`.
- Add the trailer `Co-authored-by: Claude <noreply@anthropic.com>` only on commits where Claude actually wrote or changed code.
- Never commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, builds.
- The README lists **only what is built** under "Built so far"; future work stays under "Planned". Never claim a feature that does not exist.

## Roadmap (systems; content and design values come from Raul)

| # | Milestone | Systems to build |
| --- | --- | --- |
| 1 | Movement, aim, dodge, camera, health, input | Written. **Not yet compiled/tested in Unity** — first task is to verify it (see `docs/MONTAGEM-ETAPA-1.md`). |
| 2 | Combat and enemy AI | Melee attack/combo system with data-driven timings and hitboxes, input buffering, hit-feedback pipeline (hit-stop, knockback, flash, particles, sound, camera trauma), a reusable finite state machine for enemy AI with one placeholder enemy to exercise it, damage to and from the player, player death event. Raul defines combo length, timings and enemy behavior. Tests for FSM transitions and damage rules. |
| 3 | Waves and progression | Wave spawner reading ScriptableObject wave definitions, object pooling, enemy archetype data (ScriptableObjects), upgrade system (ScriptableObject upgrades, choose-one-of-N flow), score and combo multiplier. Raul authors the waves, enemy types and upgrades. |
| 4 | Game flow and UI | Main menu, pause, options (master/music/SFX volume, control remapping saved as JSON overrides, screen-shake toggle), HUD (health, dodge cooldown, wave, score), game-over and victory states, local high score (PlayerPrefs), a text-sequence system for intro/ending screens whose text Raul writes. |
| 5 | Polish and release | Integrate the assets Raul picks, lighting, WebGL performance pass with Profiler evidence, Windows + WebGL builds, itch.io page (text by Raul), gameplay GIF, final README, portfolio entry. |

After milestone 5, the game goes into Raul's portfolio site (repo `Guitts8/guitts8.github.io`, section `#jogos`): the site is bilingual — every visible text exists twice as `data-l="en"` / `data-l="pt"` siblings — and the game replaces the reserved card in the "game projects" grid. The three resumes (game dev, junior software, cybersecurity) also get a line for it.

## How to start each milestone

1. Read `docs/ESTUDO.md` for what exists.
2. Propose a short plan (systems, files, scene changes, tests, what content Raul needs to define) and wait for Raul's OK before writing code.
3. Implement on the milestone branch with tests for the plain-C# rules.
4. Write `docs/MONTAGEM-ETAPA-N.md` and the play-test checklist.
5. After Raul confirms it works, update `docs/ESTUDO.md` and the README, show him the changes, and commit only after his OK.

---

# Diretrizes de Desenvolvimento e Portfólio de Jogos

*Escritas por Raul. Têm prioridade sobre o resto deste arquivo.*

Este repositório faz parte de um portfólio profissional voltado para a indústria de desenvolvimento de jogos (estúdios Indies, AA e AAA). Como você (Claude Code) atuará como coautor nos commits deste projeto, siga estritamente as regras abaixo para garantir que o código reflita boas práticas de engenharia de jogos, alta performance e transparência ética.

## 1. Papel da IA e Limites de Escopo
- **Foco Exclusivo em Código e Ferramentas:** Atue estritamente como assistente de engenharia de software (arquitetura, lógica de gameplay, shaders, ferramentas de editor, testes e refatoração).
- **Proibição de Conteúdo Criativo/Assets:** Nunca gere roteiros, diálogos, lore, nomes de personagens, textos narrativos ou sugestões de assets visuais/sonoros gerados por IA. O mercado de jogos tem forte restrição ética e legal quanto a isso. Toda parte criativa e de Game Design será feita exclusivamente por mim.

## 2. Padrões de Performance e Qualidade (Game Dev)
Recrutadores técnicos de estúdios de jogos avaliam rigorosamente a otimização e o gerenciamento de recursos. Todo código sugerido ou refatorado deve priorizar:
- **Zero Alocação Desnecessária em Loop:** Evite criar lixo para o Garbage Collector (GC) dentro de loops de atualização contínua (`Update`, `FixedUpdate`, `Tick`, `_process`, `_physics_process`). Cache referências de componentes e evite LINQ, strings dinâmicas ou boxing em caminhos críticos (hot paths).
- **Arquitetura Limpa e Desacoplada:** Priorize padrões adequados para jogos (State Machines, Observer/Events, Command, Object Pooling, Component-based design) em vez de scripts monolíticos.
- **Matemática e Física:** Use operações otimizadas (ex: comparação de distâncias ao quadrado `sqrMagnitude` em vez de raiz quadrada quando aplicável) e respeite a separação entre lógica de renderização e passo fixo de física.
- **Sem Código Morto ou "Alucinado":** Não deixe comentários óbvios gerados por IA explicando linha por linha o que o código faz. Comente apenas o *porquê* de decisões arquiteturais complexas ou fórmulas matemáticas.

## 3. Fluxo de Git e Commits
- **Commits Atômicos e Humanos:** Antes de sugerir ou executar qualquer `git commit`, aguarde minha revisão explícita das alterações.
- **Mensagens de Commit Claras:** Escreva mensagens de commit objetivas seguindo o padrão Conventional Commits (ex: `feat(combat): implementa buffer de input para ataque pesado`, `perf(pooling): reduz alocacao de memoria no spawn de projeteis`). Descreva o impacto técnico da mudança, evitando textos genéricos ou prolixos.
- **Transparência:** Mantenha a assinatura padrão de coautoria (`Co-authored-by: Claude`) apenas nos commits em que houve colaboração real de código, garantindo que o histórico demonstre que eu conduzi a arquitetura e você auxiliou na implementação.

## 4. Documentação (README)
- Sempre que atualizarmos o `README.md`, destaque as decisões de engenharia, padrões de projeto utilizados, otimizações de performance implementadas e dê os devidos créditos aos criadores dos assets de terceiros utilizados.
