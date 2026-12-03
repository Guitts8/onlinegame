# Guia de estudo do código

Para cada etapa: o que cada arquivo faz, por que foi feito assim e as perguntas que um entrevistador pode fazer. Leia com o código aberto ao lado. Quando conseguir responder às perguntas sem olhar, a etapa está estudada.

---

## Etapa 1 — fundações

### Mapa dos arquivos

Todos os caminhos são relativos a `Assets/_Project/Scripts/Runtime/`.

| Arquivo | Responsabilidade |
| --- | --- |
| `Core/Events/GameEvents.cs` | Central de eventos da partida (amanhecer, ondas, mortes, combo). Vazia por enquanto: cada evento entra na etapa que o dispara pela primeira vez |
| `GameFlow/MatchContext.cs` | *Composition root* da partida: cria e entrega os objetos compartilhados, como o `GameEvents` |
| `Core/Pooling/ComponentPool.cs` | Pool genérico de componentes, em cima do `ObjectPool<T>` da Unity |
| `Core/Pooling/IPoolable.cs` | Callbacks opcionais de quem vive num pool (`OnSpawned`, `OnDespawned`) |
| `Core/Damage/IDamageable.cs` | Contrato de "pode ser atingido" |
| `Core/Damage/DamageInfo.cs` | O que um golpe carrega: quantidade, ponto, direção, knockback, origem, flags |
| `Core/Damage/DamageFlags.cs` | Regras extras de um golpe, em bits combináveis |
| `Core/Damage/HealthPool.cs` | Regras de vida em C# puro |
| `Core/Damage/Health.cs` | Componente de vida que avisa os outros sistemas por eventos |
| `Core/Stats/Stat.cs` | Atributo com modificadores (velocidade, dano, cargas de dash) |
| `Core/Stats/StatModifier.cs` | Um modificador: valor, tipo (somar ou multiplicar) e origem |
| `Core/Timing/Cooldown.cs` | Temporizador reutilizável "já posso usar de novo?" |
| `Tests/EditMode/*` | Testes das regras acima |

### Conceitos e decisões

**1. Eventos em C# numa instância por partida (`GameEvents` + `MatchContext`).**
As duas opções eram eventos C# num serviço ou canais de evento em ScriptableObject. Escolhemos eventos C# porque são tipados e rastreáveis: "Find all references" mostra quem escuta cada evento. Os canais em ScriptableObject são assets globais: o estado deles sobrevive entre partidas e, com o *domain reload* desligado, entre sessões de Play. Com uma instância nova de `GameEvents` por partida, não há nada para zerar.

**2. *Composition root* em vez de singleton (`MatchContext`).**
Os sistemas recebem o `MatchContext` por referência no Inspector. A dependência fica visível e cada sistema pode ser testado isolado. Um singleton esconderia a dependência e precisaria de cuidado extra com o *domain reload* desligado.

**3. Criação preguiçosa (`_events ??= new GameEvents()`).**
O `GameEvents` é criado no primeiro acesso. Assim, um sistema pode se inscrever no próprio `Awake` ou `OnEnable` sem depender da ordem de execução dos scripts.

**4. Payloads de evento como `readonly struct`.**
Disparar um evento não aloca memória no heap, então não gera trabalho para o *garbage collector* no meio do combate.

**5. Pool de objetos (`ComponentPool<T>`).**
`Instantiate` e `Destroy` alocam memória e geram picos do *garbage collector*. O pool reaproveita instâncias desativadas. Ele usa o `ObjectPool<T>` da Unity (testado e mantido por ela) e acrescenta duas coisas: posiciona o objeto **antes** de ativá-lo (o `OnEnable` já vê a posição final) e chama `IPoolable`, porque um objeto reaproveitado não passa de novo pelo `Awake` e precisa se reiniciar sozinho.

**6. `Prewarm`.**
Cria as instâncias no carregamento, para a primeira onda não pagar esse custo no meio da luta. Ele passa por `Get` e `Release` para os contadores do pool ficarem certos.

**7. Checagem de liberação dupla só em desenvolvimento (`collectionCheck: Debug.isDebugBuild`).**
Essa checagem percorre o pool a cada liberação. Ela pega bugs durante o desenvolvimento e sai da build final, onde só custaria desempenho.

**8. Interface `IDamageable`.**
A arma chama `TakeDamage` em qualquer coisa que implemente a interface: inimigo, jogador, objeto quebrável. Ela não conhece as classes concretas.

**9. `readonly struct` passado com `in` (`DamageInfo`).**
O golpe é um pacote de dados que não muda. `readonly struct` garante isso; `in` passa por referência somente leitura, sem cópia. Nenhum receptor consegue alterar o que o próximo receptor vê.

**10. Flags em bits (`DamageFlags`).**
Com `[Flags]`, um golpe pode combinar várias regras (por exemplo, "ignora invulnerabilidade" e "não quebra combo") num único inteiro. Nenhuma flag foi criada ainda: elas entram quando um sistema precisar.

**11. Regras separadas do componente (`HealthPool` × `Health`).**
`HealthPool` é C# puro: é testado sem cena e sem GameObject, em milissegundos. `Health` é só a ponte com a Unity e dispara eventos (`Changed`, `Damaged`, `Died`). O mesmo padrão aparece no `Cooldown`, que recebe o horário como parâmetro (`now`) para os testes controlarem o tempo.

**12. Atributos com modificadores (`Stat`).**
Valor final = (base + soma dos modificadores de soma) × produto dos modificadores de multiplicação. As somas vêm primeiro para um bônus fixo também ser ampliado pelos bônus percentuais. O resultado fica em cache e só é recalculado depois de uma mudança (*dirty flag*), porque o jogo lê os atributos todo frame e os muda raramente.

**13. Modificador como classe, não struct (`StatModifier`).**
Uma classe tem identidade: o modificador removido é exatamente o que foi adicionado, mesmo que outro tenha o mesmo valor. O campo `Source` permite remover de uma vez todos os modificadores de uma melhoria.

**14. Remoção de trás para frente (`RemoveAllFromSource`).**
Ao remover itens de uma lista dentro de um laço, ir do fim para o começo evita que a remoção desloque os itens que ainda faltam verificar.

**15. Assembly definitions (`.asmdef`).**
`Game.Runtime` (jogo), `Game.Editor` (ferramentas, só no Editor), `Game.Tests.EditMode` e `Game.Tests.PlayMode`. A Unity recompila só o assembly que mudou, e testes e ferramentas nunca entram na build.

### Perguntas de entrevista

1. Por que eventos C# e não canais de evento em ScriptableObject? Qual a desvantagem da sua escolha?
2. O que é uma *composition root*? Por que não usar um singleton `GameManager.Instance`?
3. O que muda no projeto quando o *domain reload* está desligado? Como o seu código lida com isso?
4. Por que usar pool de objetos? O que o `Awake` deixa de fazer quando um objeto vem do pool?
5. Por que o pool posiciona o objeto antes de ativá-lo?
6. O que `readonly struct` e `in` fazem no `DamageInfo`?
7. Por que separar `HealthPool` de `Health`? Como você testaria o `Health` se não tivesse feito isso?
8. Em que ordem o `Stat` aplica os modificadores? Dê um exemplo numérico de por que a ordem importa.
9. Por que o `StatModifier` é uma classe e não uma struct?
10. O que um `.asmdef` muda no projeto?

### Exercícios (para fixar mexendo no código)

1. Adicione ao `Stat` um tipo de modificador `Override`, que substitui o valor final. Escreva os testes antes.
2. Crie uma flag `DamageFlags.IgnoreInvulnerability` e faça o `Health` respeitá-la. Escreva um teste com `HealthPool` e pense em por que o teste não consegue cobrir o `Health` diretamente.
3. Escreva um teste em `ComponentPoolTests` que libere o mesmo objeto duas vezes e verifique que o pool lança `InvalidOperationException`. Por que esse teste passa no Editor mas o erro não seria detectado numa build final?

---

## Etapa 2 — controle em primeira pessoa

### Mapa dos arquivos

| Arquivo | Responsabilidade |
| --- | --- |
| `Input/GameControls.inputactions` | Ações do jogo (mapa `Gameplay`): `Move`, `Look` (mouse) e `LookStick` (analógico), com esquemas teclado/mouse e controle |
| `Runtime/Player/PlayerInputReader.cs` | Único componente do jogador que conhece o Input System; entrega valores simples para os outros |
| `Runtime/Player/PlayerConfig.cs` | ScriptableObject com os valores de movimento, gravidade e visão |
| `Runtime/Player/FirstPersonMath.cs` | Regras de movimento e visão em C# puro (aceleração, gravidade, graus do look, limite do pitch) |
| `Runtime/Player/PlayerMotor.cs` | Andar e gravidade com `CharacterController` |
| `Runtime/Player/PlayerLook.cs` | Visão com mouse e analógico; trava o cursor |
| `Editor/SandboxSceneBuilder.cs` | Gera a cena de teste pela API do Editor (menu **Tools → Game → Create Sandbox Scene**) |
| `Tests/EditMode/FirstPersonMathTests.cs` | Testes das regras de movimento e visão |
| `Tests/Support/` | Assembly de apoio aos testes, para `MonoBehaviour`s usados pelos testes EditMode |

### Conceitos e decisões

**1. Um leitor de input isolado (`PlayerInputReader`).**
Só ele usa o Input System. O motor e a visão leem `Vector2` simples. Trocar atalho, adicionar dispositivo ou gravar e reproduzir input não muda o código de gameplay. As ações são buscadas por nome **uma vez** no `Awake`; o `Update` só lê referências em cache.

**2. Mouse sem `deltaTime`, analógico com `deltaTime` (`FirstPersonMath.LookDegrees`).**
O delta do mouse já é "quanto a mão andou neste frame". Multiplicá-lo pelo tempo faria a sensibilidade mudar com o FPS. O analógico é uma posição mantida (uma **taxa**), então precisa do tempo para virar graus por segundo. Por isso são duas ações separadas.

**3. Yaw no corpo, pitch só na cabeça (`PlayerLook`).**
Girar o corpo no eixo Y faz o `transform.forward` do jogador ser sempre para onde ele olha, e o movimento usa isso direto. O pitch fica só no `Head`, então o colisor nunca inclina. O pitch é limitado a ±85° para a câmera não virar de cabeça para baixo.

**4. Visão com tempo sem escala (`Time.unscaledDeltaTime`).**
O hitstop (Etapa 5) vai reduzir o `timeScale` quase a zero. O corpo congela junto com o mundo, o que é desejado, mas a câmera continua respondendo à mão do jogador. Na pausa (Etapa 9), quem para a visão é o fluxo de jogo, desligando o input.

**5. `CharacterController` movido no `Update`, não no `FixedUpdate` (`PlayerMotor`).**
A regra geral "física no `FixedUpdate`" vale para `Rigidbody`, que é simulado pelo passo de física. O `CharacterController` só se move quando chamamos `Move`. No `Update`, corpo e câmera andam juntos a cada frame desenhado; no `FixedUpdate` a visão engasgaria quando frames e passos de física não coincidissem.

**6. Aceleração com taxa fixa (`MoveTowards`), não `Lerp`.**
`Lerp(atual, alvo, k)` nunca chega exatamente no alvo e muda de comportamento com o FPS. `MoveTowards` chega num tempo previsível: com 7 m/s e 60 m/s², a velocidade máxima vem em cerca de 0,12 s. Desacelerar mais rápido do que acelerar (80 contra 60) dá parada firme.

**7. Diagonal limitada (`Vector2.ClampMagnitude`).**
O WASD já vem normalizado, mas um analógico na diagonal pode passar de 1. Limitar o vetor mantém a mesma velocidade máxima em todas as direções.

**8. Gravidade com "grudar no chão" (`StepVerticalSpeed`).**
No chão, a velocidade vertical fica presa num valor negativo pequeno, em vez de crescer para sempre. Assim o `isGrounded` continua estável em rampas e, ao sair de uma borda, a queda começa do zero e não com uma velocidade acumulada absurda. A gravidade é 25 m/s², cerca de 2,5× a real, para a queda ter peso.

**9. `MoveSpeed` como `Stat`.**
O valor do `PlayerConfig` vira o **valor base** de um atributo. As melhorias somam ou multiplicam por modificadores sem tocar no asset.

**10. Cena gerada por código (`SandboxSceneBuilder`).**
O arquivo `.unity` referencia scripts e assets por GUID e `fileID`, então escrevê-lo à mão é frágil. Pela API do Editor (`NewScene`, `AddComponent`, `SaveScene`), a própria Unity escreve o arquivo corretamente, e o layout fica revisável num diff. Campos `[SerializeField] private` são preenchidos com `SerializedObject`, a mesma via do Inspector.

**11. Armadilha: `NewScene` descarrega assets.**
Abrir uma cena no modo Single descarrega os assets que nada referencia. Um asset carregado **antes** vira uma referência destruída e o campo sai vazio. Por isso o builder carrega o `PlayerConfig` e o `GameControls` **depois** de criar a cena.

**12. Armadilha: `MonoBehaviour` em assembly só de Editor.**
A Unity não deixa `AddComponent` de um script que está num assembly só de Editor ("is an editor script") e devolve `null`. O `PoolableProbe` foi para `Game.Tests.Support`, que vale para qualquer plataforma e fica fora das builds pela constraint `UNITY_INCLUDE_TESTS`.

### Perguntas de entrevista

1. Por que o movimento do mouse não é multiplicado por `deltaTime`, mas o do analógico é?
2. Por que o yaw gira o corpo inteiro e o pitch só a cabeça?
3. "Física vai no `FixedUpdate`." Por que o seu `CharacterController` é movido no `Update`?
4. Por que `MoveTowards` e não `Lerp` para acelerar? O que acontece com `Lerp` em 30 FPS e em 144 FPS?
5. Por que a velocidade vertical não continua crescendo enquanto o jogador está no chão?
6. Qual a vantagem de ter um único componente que conhece o Input System?
7. Por que a visão usa `Time.unscaledDeltaTime`? Como isso interage com o hitstop e com a pausa?
8. Por que gerar a cena com um script de Editor em vez de editar o arquivo `.unity`?

### Exercícios (para fixar mexendo no código)

1. Adicione um multiplicador de sensibilidade separado para o eixo vertical no `PlayerConfig` e cubra com um teste em `FirstPersonMathTests`.
2. Acrescente uma ação `Sprint` (Ctrl esquerdo) que aplica um `StatModifier` de multiplicação no `MoveSpeed` enquanto está pressionada e o remove ao soltar.
3. Troque o `MoveTowards` por um `Lerp` com fator fixo, jogue em Play e compare a sensação de parada. Depois volte.

---

## Etapa 3 — pulo, dash com cargas e estados do jogador

### Mapa dos arquivos

| Arquivo | Responsabilidade |
| --- | --- |
| `Input/GameControls.inputactions` | Ações novas `Jump` (Espaço / A) e `Dash` (Shift esquerdo / B) |
| `Runtime/Player/PlayerConfig.cs` | Pulo por altura e tempo até o topo, multiplicador da queda, pulos no ar, coyote time e buffer; a gravidade fixa saiu |
| `Runtime/Player/FirstPersonMath.cs` | Velocidade de saída (`JumpSpeed`), gravidade pelo tempo até o topo (`JumpGravity`) e escolha da gravidade de subida ou de queda (`GravityFor`) |
| `Runtime/Player/JumpRules.cs` / `JumpKind.cs` | Regras puras do pulo: chão ou ar, coyote time, buffer e recarga do pulo duplo |
| `Runtime/Player/PlayerMotor.cs` | Aplica o pulo e a gravidade; API de movimento forçado (`BeginForcedMove` / `EndForcedMove`) para o dash e, depois, o knockback |
| `Runtime/Player/DashConfig.cs` | ScriptableObject do dash: cargas, recarga, distância, duração, manter altura no ar, invulnerabilidade |
| `Runtime/Player/DashCharges.cs` | Regras puras das cargas de estamina, com recarga uma por vez |
| `Runtime/Player/PlayerDash.cs` | Lê o input, gasta a carga, liga a invulnerabilidade e comanda o motor |
| `Runtime/Player/PlayerState.cs` / `PlayerStateRules.cs` / `PlayerStateMachine.cs` | FSM do jogador: os estados, a tabela de transições permitidas e o componente que guarda o estado atual |
| `Runtime/UI/DashChargesView.cs` | HUD provisório das cargas, uma barra por carga criada por código |
| `Editor/SandboxSceneBuilder.cs` | Agora acrescenta `Health`, a FSM, o dash, o `DashConfig` e o HUD |
| `Tests/EditMode/JumpRulesTests.cs`, `DashChargesTests.cs`, `PlayerStateRulesTests.cs` | Testes das regras novas |

### Conceitos e decisões

**1. Pulo configurado por altura e tempo, não por gravidade (`JumpGravity`, `JumpSpeed`).**
Quem ajusta o pulo pensa em "quão alto" e "quão rápido", não em m/s². De `h = g·t²/2` sai `g = 2h/t²`, e de `v² = 2gh` sai a velocidade de saída. Com 1,6 m e 0,28 s, a gravidade de subida fica perto de 41 m/s². Mudou um número, o outro continua exato. Isso substitui a gravidade fixa de 25 da Etapa 2.

**2. Queda mais pesada que a subida (`GravityFor`).**
Com a mesma gravidade nos dois sentidos, o pulo é uma parábola simétrica e parece flutuar no topo ("pulo de RPG"). Multiplicar a gravidade a partir do topo (1,6×) faz o jogador subir seco e despencar. A regra usa `verticalSpeed > 0`, então o topo já conta como queda.

**3. Coyote time e buffer de input (`JumpRules`).**
São duas tolerâncias de alguns frames que fazem o controle parecer "responsivo": o pulo ainda funciona logo depois de sair da borda (coyote) e o aperto um pouco antes de pousar não se perde (buffer). Os timers **contam para cima** a partir do evento ("há quanto tempo apertei"), e não para baixo até zero; assim uma janela de 0 s ainda aceita o aperto do próprio frame.

**4. Pulo duplo sem desperdício.**
Um aperto vira pulo do chão se possível, senão pulo no ar. Ele só fica guardado no buffer quando nenhum dos dois está disponível. Como o pulo no ar só recarrega no chão, onde o pulo do chão tem prioridade, o buffer nunca gasta o pulo duplo um instante antes de pousar. Depois de um pulo do chão, a janela de coyote é zerada, para não dar um segundo pulo "do chão" no meio da subida.

**5. Cargas com recarga sequencial (`DashCharges`).**
Uma carga enche por vez. Gastar uma carga enquanto outra enche **mantém** o progresso dela. Um frame muito longo pode recarregar várias, mas nunca passa do máximo, e a sobra de tempo é descartada quando o tanque enche (senão a próxima carga já começaria adiantada). É C# puro, então cada regra tem teste.

**6. FSM do jogador como enum + tabela de regras.**
`PlayerStateRules.CanTransition` é uma função pura com as transições permitidas; o componente só guarda o estado e pergunta à tabela. Hoje existem `Normal` e `Dashing`. `Attacking`, `Grabbed` e `Dead` entram quando forem usados, e o "dash interrompe ataque" do GDD vira uma linha na tabela.

**7. Movimento forçado no motor (`BeginForcedMove`).**
O dash não move o `CharacterController` por conta própria; ele pede ao motor uma velocidade fixa por um tempo. Um único componente chama `Move`, então colisão, gravidade e o "grudar no chão" continuam num lugar só. O knockback vai usar a mesma API. Ao sair, a velocidade é limitada à de caminhada, para o dash terminar seco em vez de escorregar.

**8. Ordem de execução (`[DefaultExecutionOrder(100)]` no motor).**
O motor roda depois de quem o comanda. O dash começa no mesmo frame em que o Shift foi apertado, sem um frame de atraso.

**9. Dash em tempo com escala.**
A visão usa tempo sem escala, mas o dash, a recarga e a invulnerabilidade usam `Time.deltaTime`. No hitstop tudo isso congela junto com o mundo: o dash não "anda sozinho" e a invulnerabilidade não acaba enquanto a tela está parada.

**10. Dash no ar mantém a altura (`HoldHeightInAir`).**
Durante o dash no ar a gravidade pausa, então ele vai reto e serve para atravessar vãos. Depois do dash a velocidade vertical é zero e a queda começa com a gravidade de queda. O pulo duplo continua disponível.

**11. HUD por polling, com barras criadas por código (`DashChargesView`).**
O HUD lê as cargas a cada frame em vez de ouvir eventos: são poucos valores, e o `Image` só se reconstrói quando o valor muda de verdade. As barras são criadas no `Start`, uma por carga, então mudar `MaxCharges` no asset não exige mexer na cena.

**12. Ponto em aberto: invulnerabilidade com um único booleano.**
`Health.Invulnerable` é um bool só. Na Etapa 4, a invulnerabilidade pós-dano e a do dash vão disputá-lo (uma pode desligar a da outra). A correção planejada é trocar por um contador ou por fontes separadas.

### Perguntas de entrevista

1. Como você calcula a velocidade de saída de um pulo para ele chegar a uma altura exata? E a gravidade para ele chegar ao topo num tempo exato?
2. Por que usar uma gravidade maior na queda do que na subida?
3. O que é coyote time? E buffer de input? Por que eles fazem o controle parecer melhor?
4. Como o seu pulo duplo evita gastar o segundo pulo quando o jogador aperta um pouco antes de pousar?
5. Por que o dash pede o movimento ao motor em vez de chamar `CharacterController.Move` ele mesmo?
6. Por que o dash usa tempo com escala e a visão usa tempo sem escala?
7. Como a sua FSM do jogador impede um dash no meio de outro dash? Como você acrescentaria "o dash pode interromper um ataque"?
8. Por que a sobra de tempo é descartada quando as cargas enchem?

### Exercícios (para fixar mexendo no código)

1. Adicione pulo de altura variável: se o botão for solto enquanto sobe, multiplique a velocidade vertical por um fator do `PlayerConfig`. Cubra a regra com um teste.
2. Faça a velocidade vertical zerar quando a cabeça bate no teto (`CollisionFlags.Above` do `CharacterController`). Teste pulando embaixo de uma plataforma.
3. Mude `Air Jumps` para 2 no Inspector e jogue. Depois escreva um teste em `JumpRulesTests` para um pulo triplo.
