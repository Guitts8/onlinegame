# CLAUDE.md — regras do projeto

Leia este arquivo e `docs/GDD.md` no início de toda sessão. O GDD é a fonte de verdade do design.

## Quem sou e o que é o projeto

- Sou desenvolvedor buscando vaga júnior de **gameplay programmer** em estúdios internacionais. Este jogo é a peça principal do meu portfólio.
- Jogo single-player de ação em arena, **primeira pessoa**, fantasia sombria medieval, em ondas, com partidas de 3 a 5 minutos, pontuação e placar local. Unity 6 + C#.
- O nome "onlinegame" é provisório.
- Regra de escopo: **pequeno e completo vale mais que grande e inacabado.**
- Recrutadores vão ler este código e eu vou precisar defendê-lo em entrevistas. Clareza vale mais que esperteza.

## Regra de autoria (inegociável)

O conteúdo criativo é meu. O mercado de jogos tem forte restrição ética e legal a conteúdo criativo gerado por IA.

- **Nunca** escreva nomes (do jogo, de personagens, de inimigos, de itens, de lugares), falas, lore, textos narrativos, descrições, textos de tela de abertura ou final, nem textos de melhorias.
- Onde precisar de texto, use um marcador explícito: `[[PLACEHOLDER: descrição do que vai aqui]]`.
- Use nomes **funcionais** em identificadores de código: `CommonEnemy`, `GrabberEnemy`, `RangedEnemy`, `GeneralEnemy`, `SubweaponSlot`. Nunca invente nomes de lore.
- **Não gere assets:** nada de imagens, modelos, texturas, áudio ou vozes. Use primitivas do Unity (cápsulas, cubos) e cores sólidas como arte provisória. Os assets finais serão licenciados e feitos por humanos.
- Se uma tarefa exigir conteúdo criativo, pare e me pergunte.

## Como trabalhar comigo

- Fale comigo em **português**. Código, comentários, nomes de arquivos e mensagens de commit em **inglês**.
- **Uma etapa por vez.** Antes de codar, apresente um plano curto: o que vai criar, quais arquivos, quais decisões técnicas. Espere minha aprovação.
- Depois de cada etapa, entregue:
  1. a lista de arquivos criados ou alterados;
  2. os passos exatos no Editor da Unity (cenas, prefabs, componentes, layers, referências a arrastar);
  3. como testar (o que fazer em Play e o que devo ver acontecer);
  4. o **porquê** das decisões técnicas mais importantes, em poucas linhas, para eu conseguir explicá-las numa entrevista.
- Não avance para a próxima etapa ou marco sem minha aprovação.
- Se algo não estiver no GDD ou estiver marcado como 🟡, **não invente**. Implemente de forma configurável com um valor provisório, deixe isso claro e me pergunte.
- Quando montar cenas ou prefabs for trabalhoso, prefira me dar os passos no Editor. Proponha scripts de Editor só quando economizarem trabalho de verdade.
- Sugira a mensagem de commit ao fim de cada etapa. Só faça commit quando eu pedir.

## Stack

- Unity 6, C#.
- Input System (pacote novo).
- AI Navigation (NavMesh) para os inimigos.
- Unity Test Framework (EditMode e PlayMode).
- Render pipeline: URP. Confirme comigo na primeira sessão se o projeto já foi criado com URP.
- Antes de adicionar qualquer pacote extra (por exemplo, Cinemachine), pergunte.

## Princípios de arquitetura

1. **Tudo configurável por dados.** Todo valor de gameplay fica em ScriptableObjects. Exemplos: `PlayerConfig`, `DashConfig`, `ComboConfig`, `EnemyConfig` (um por tipo), `WaveConfig`, `MatchConfig`, `ScoreConfig`, `DropTable`, `SubweaponConfig`, `UpgradeDefinition`, `BarkConfig`. Sem números mágicos no código.
2. **Orientado a eventos.** Os sistemas se comunicam por eventos de jogo. Exemplos: amanhecer, início e fim de onda, inimigo morto, jogador atingido, dash, execução, general morto, combo alterado, item coletado. Escolha **uma** abordagem (C# events num serviço ou canais de eventos em ScriptableObject), justifique a escolha e use-a de forma consistente.
3. **Máquinas de estados explícitas.**
   - **Inimigos:** uma FSM base compartilhada com os estados `Chase`, `Telegraph`, `Attack`, `Recover`, `Dead` e `Banished`. Cada tipo acrescenta só o que é exclusivo dele (por exemplo, `KeepDistance`, `Grab`, `Retreat`). Transições globais, como o amanhecer, chegam por evento e funcionam a partir de qualquer estado.
   - **Jogador:** `Normal`, `Attacking`, `Dashing`, `Grabbed` e `Dead`.
   - O estado `Telegraph` precisa ser legível, com aviso visual e sonoro (provisório por enquanto).
4. **Dano unificado.** Uma interface `IDamageable` e uma struct `DamageInfo` (quantidade, origem, direção, knockback, flags).
5. **Atributos com modificadores.** Atributos do jogador que podem receber modificadores (somar, multiplicar). Isso prepara o sistema de melhorias desde o início.
6. **Lógica pura separada de MonoBehaviour.** Regras testáveis ficam em classes C# simples, cobertas por testes EditMode: combo e multiplicador, cargas de dash, regras de coleta de subarmas, placar.
7. **Pooling** para inimigos, projéteis, efeitos visuais e decals de sangue.
8. **Tempo:** o hitstop não pode quebrar timers. Use tempo sem escala onde for necessário e explique a escolha.
9. **Código limpo:** classes pequenas, namespaces, assembly definitions (`Runtime`, `Editor`, `Tests`), `[SerializeField] private` em vez de campos públicos, singletons mínimos e justificados.

## Performance e qualidade de código

- **Zero alocação desnecessária em loops** (`Update`, `FixedUpdate`, hot paths): cache de componentes no `Awake`; sem LINQ, strings dinâmicas ou boxing em caminhos críticos.
- Padrões adequados a jogos (FSM, Observer/eventos, Command, Object Pooling, componentes) em vez de scripts monolíticos.
- Matemática otimizada quando aplicável (por exemplo, `sqrMagnitude` em vez de `magnitude` para comparar distâncias). Lógica de física no `FixedUpdate`; input e visual no `Update`/`LateUpdate`.
- Nada de `FindObjectOfType` / `GameObject.Find` no gameplay: referências pelo Inspector ou por uma composition root pequena.
- Campos com `[Tooltip]` e `[Min]`/`[Range]` onde ajudar.
- **Sem código morto e sem comentários óbvios.** Comente só o *porquê* de decisões de arquitetura ou fórmulas.

## Verificação do trabalho

Claude não clica no Editor da Unity. Seja honesto sobre o que foi e o que não foi verificado.

- **Erros de compilação:** depois de mudar scripts, peça para eu focar a janela da Unity (ela recompila) e leia o log procurando `error CS`: `Logs/Editor.log`, dentro do projeto. Na Unity 6.6 o `%LOCALAPPDATA%\Unity\Editor\Editor.log` só recebe o cabeçalho de inicialização.
- **Testes por linha de comando** (só com o projeto fechado no Editor):
  ```
  "<Unity.exe>" -batchmode -projectPath . -runTests -testPlatform EditMode -testResults TestResults/editmode.xml -logFile -
  ```
  O Editor fica em `C:\Program Files\Unity\Hub\Editor\<versão>\Editor\Unity.exe`; pergunte a versão na primeira vez. `TestResults/` fica no `.gitignore`.
- O que depende da cena (feel, visual, colisões) eu verifico em Play Mode, com um checklist curto e concreto.
- Afirmações de performance no README só com captura do Profiler.

## Documentação

- `docs/MONTAGEM-ETAPA-N.md`: passos no Editor de cada etapa (em português).
- `docs/ESTUDO.md`: ao fim de cada etapa aprovada, atualize com os conceitos, o porquê das decisões, perguntas de entrevista e exercícios (em português).
- `README.md` (em inglês, para recrutadores): decisões de engenharia, padrões usados, otimizações e **créditos de todos os assets de terceiros** (autor e licença). Em "Built so far" entra **só o que está pronto**; o resto fica em "Planned".

## Git

- Trabalhe e faça push direto no `main`, sem branches de etapa.
- **Nunca faça commit antes da minha revisão e do meu OK explícito.** Mostre o que mudou e espere.
- Commits atômicos em **Conventional Commits**: `type(scope): description` (`feat`, `fix`, `perf`, `refactor`, `test`, `docs`, `chore`), descrevendo o impacto técnico.
- Commits saem só no meu nome: **sem** `Co-authored-by`, `Claude-Session` ou qualquer outro trailer de atribuição ao Claude.
- Nunca commite `Library/`, `Temp/`, `Logs/`, `UserSettings/` nem builds.

## Marcos (roadmap)

- **M1, versão mínima jogável:** movimento em primeira pessoa, dash com cargas, combo corpo a corpo com game feel, vida e dano, inimigo comum com a FSM base, ondas e spawn, amanhecer e vitória, pontuação com combo e aura, fluxo mínimo de telas. Arte provisória.
- **M2, combate completo:** subarmas (dois espaços, munição, regras de coleta com testes), sistema de projéteis compartilhado, objetos quebráveis com tabelas de drop, decals de sangue com pooling, indicadores de dano direcional e som posicional.
- **M3, inimigos:** especial de longe (projéteis, manter distância), especial de perto (agarrão, estado `Grabbed` do jogador, imunidade), generais (dois por partida, raiva, recuo ao amanhecer), limites de spawn por tipo.
- **M4, meta e narrativa:** sistema de melhorias (modificadores e eventos; conteúdo definido por mim), execução (formato a definir), sistema de falas (chance, tempo mínimo, prioridade, legendas), telas de abertura e final com placeholders, placar local persistente em JSON com entrada de nome.
- **M5, polimento:** progressão de luz da noite ao amanhecer, integração dos assets licenciados, áudio, ajuste de valores.
