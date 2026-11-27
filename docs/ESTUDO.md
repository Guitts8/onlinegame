# Guia de estudo do código

Para cada etapa: o que cada arquivo faz, por que foi feito assim e as perguntas que um entrevistador pode fazer. Leia com o código aberto ao lado. Quando conseguir responder às perguntas sem olhar, a etapa está estudada.

---

## Etapa 1 — movimento, mira, esquiva e câmera

### Mapa dos arquivos

| Arquivo | Responsabilidade |
| --- | --- |
| `Core/GameInput.cs` | Todas as ações de entrada (mover, mirar, atacar, esquivar, pausar), teclado e controle juntos |
| `Core/CameraRelative.cs` | Converte o direcional 2D em direção no mundo, relativa à câmera |
| `Core/Cooldown.cs` | Temporizador reutilizável "já posso usar de novo?" |
| `Core/HealthPool.cs` | As regras de vida, em C# puro (sem Unity) |
| `Core/Health.cs` | Componente de vida que avisa os outros sistemas por eventos |
| `Core/Damage.cs` | O que um golpe carrega (`DamageInfo`) e quem pode ser golpeado (`IDamageable`) |
| `Player/PlayerAim.cs` | Para onde o jogador mira: mouse ou analógico direito |
| `Player/PlayerMotor.cs` | Andar, virar e esquivar |
| `CameraSystem/CameraRig.cs` | Câmera que segue, inclina para a mira e treme |
| `Tests/EditMode/*` | Testes das regras acima |

### Conceitos e decisões

**1. CharacterController em vez de Rigidbody (`PlayerMotor`).**
Com Rigidbody, a física decide o movimento: o personagem escorrega, é empurrado e responde com atraso. Num jogo de ação o controle tem que ser imediato, então usamos `CharacterController.Move`, que colide mas não sofre física. O preço: gravidade e empurrões são responsabilidade nossa (veja `UpdateGravity`).

**2. Aceleração e desaceleração separadas (`UpdateWalk`).**
`Vector3.MoveTowards` leva a velocidade atual até a velocidade desejada a uma taxa fixa. Desacelerar mais rápido do que acelerar dá sensação de controle firme: o personagem para onde você soltou o botão. É o tipo de ajuste chamado de *game feel*.

**3. Movimento relativo à câmera (`CameraRelative`).**
O W tem que ir "para o fundo da tela", não para o eixo Z do mundo. Pegamos o `forward` da câmera, zeramos o Y (para não andar para dentro do chão) e normalizamos. O `right` sai do forward girado 90°.

**4. Mira com o mouse sem raycast em colisores (`PlayerAim.MouseDirection`).**
Projetamos o raio do cursor num plano horizontal invisível na altura do jogador (`Plane.Raycast`). Assim a mira não pula quando o cursor passa sobre uma parede ou um inimigo.

**5. Troca automática de dispositivo (`PlayerAim.DetectDevice`).**
Vale o último dispositivo usado: mexeu o analógico, mira por ele; mexeu o mouse, volta ao mouse. A *deadzone* ignora o pequeno desvio natural do analógico parado (*stick drift*).

**6. Esquiva com curva e distância exata (`PlayerMotor.PeakSpeedFor`).**
A velocidade da esquiva segue uma `AnimationCurve` (rápida no início, desacelerando). Para a esquiva percorrer sempre exatamente a distância configurada, calculamos a velocidade máxima a partir da área sob a curva: distância = velocidade máxima × duração × área. A área é estimada somando 32 amostras da curva. Assim o designer muda o formato da curva sem quebrar a distância.

**7. Janela de invulnerabilidade (*i-frames*).**
Durante os primeiros 75% da esquiva, `Health.Invulnerable` fica ligado e os golpes são ignorados. O final da esquiva fica vulnerável de propósito: esquivar tem que exigir tempo certo, não ser imune o tempo todo.

**8. Regras separadas do componente (`HealthPool` × `Health`).**
`HealthPool` é C# puro: dá para testar sem cena, sem GameObject, em milissegundos. `Health` é só a ponte com a Unity e dispara eventos. Mesmo padrão no `Cooldown`, que recebe o horário como parâmetro (`now`) em vez de ler `Time.time` por dentro, justamente para os testes controlarem o tempo.

**9. Eventos em vez de consultas (`Health.Changed`, `Damaged`, `Died`).**
A barra de vida não pergunta a vida a cada frame; ela é avisada quando a vida muda. Isso deixa os sistemas desacoplados: a vida não sabe que existe uma barra, um som ou uma tela de game over.

**10. Interface `IDamageable`.**
A arma vai chamar `TakeDamage` em qualquer coisa que implemente a interface: inimigo, jogador, barril. Ela não precisa conhecer as classes concretas.

**11. `readonly struct` e parâmetro `in` (`DamageInfo`).**
O golpe é um pacote pequeno de dados que não muda. `readonly struct` garante isso; `in` passa por referência somente leitura, sem cópia.

**12. Entrada definida em código (`GameInput`).**
As ações são criadas com `AddAction` e os atalhos com `AddBinding` e `AddCompositeBinding("2DVector")` (WASD vira um Vector2). Existe uma instância só (`Instance`). O método marcado com `RuntimeInitializeOnLoadMethod(SubsystemRegistration)` zera essa instância antes de cada Play, porque com o *domain reload* desligado os campos estáticos sobrevivem entre execuções.

**13. Câmera no `LateUpdate` com *trauma* (`CameraRig`).**
`LateUpdate` roda depois de todos os `Update`, então o jogador já andou neste frame: a câmera não fica um frame atrasada (isso aparece como tremedeira). O tremor usa o modelo de *trauma*: golpes somam trauma de 0 a 1, a força do tremor é trauma² (golpe leve quase não treme, golpe forte treme bem) e o trauma cai com o tempo. Ruído Perlin dá um tremor suave em vez de aleatório e serrilhado.

**14. Assembly definitions (`.asmdef`).**
O código do jogo fica no assembly `Game.Runtime` e os testes em `Game.Tests.EditMode`. Benefícios: a Unity recompila só o que mudou (mais rápido) e os testes não entram na build do jogo.

### Perguntas de entrevista

1. Por que `CharacterController` e não `Rigidbody` para o jogador? O que você perde com essa escolha?
2. Como você faz o movimento ser relativo à câmera? O que acontece se não zerar o Y do forward?
3. Por que a câmera segue no `LateUpdate`?
4. Como você garante que a esquiva percorre sempre a mesma distância, mesmo mudando a curva?
5. O que são *i-frames* e por que a sua esquiva não é invulnerável do começo ao fim?
6. Por que separar `HealthPool` de `Health`? Como você testaria o `Health` se não tivesse feito isso?
7. Qual a vantagem de a vida disparar eventos em vez de a interface consultar a vida todo frame?
8. Para que serve o método com `RuntimeInitializeOnLoadMethod` no `GameInput`?
9. Como funciona o tremor de câmera? Por que trauma² e por que ruído Perlin?
10. O que um `.asmdef` muda no projeto?

### Exercícios (para fixar mexendo no código)

1. Faça a esquiva ter duas cargas: dá para esquivar duas vezes seguidas, e cada carga recarrega separadamente. Dica: dois `Cooldown` ou um contador.
2. Adicione corrida segurando **Shift**: uma ação `Sprint` no `GameInput` e um multiplicador de velocidade no `PlayerMotor`.
3. Escreva um teste novo em `CooldownTests` que mude a `Duration` depois de consumir e verifique o comportamento.
