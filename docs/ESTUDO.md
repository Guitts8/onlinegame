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
2. Acrescente uma ação `Sprint` (Shift) que aplica um `StatModifier` de multiplicação no `MoveSpeed` enquanto está pressionada e o remove ao soltar.
3. Troque o `MoveTowards` por um `Lerp` com fator fixo, jogue em Play e compare a sensação de parada. Depois volte.
