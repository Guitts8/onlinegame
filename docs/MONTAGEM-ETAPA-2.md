# Etapa 2 — controle em primeira pessoa

Esta etapa cria a primeira cena: uma arena de teste com primitivas e o jogador em primeira pessoa (andar, olhar e gravidade). A cena é gerada por um script de Editor (`Scripts/Editor/SandboxSceneBuilder.cs`), então não há montagem manual.

## 1. Deixar a Unity recompilar

1. Abra o projeto e espere a barra de progresso terminar.
2. **Window → General → Console**: nenhum erro vermelho.

## 2. Gerar ou abrir a cena

- A cena já foi gerada uma vez: abra `Assets/_Project/Scenes/Sandbox.unity`.
- Para gerar de novo: menu **Tools → Game → Create Sandbox Scene**. O Console mostra `Sandbox scene created`.
  - Se a cena já existir, o script pergunta antes de sobrescrever. Mudanças feitas à mão na cena se perdem; para mudar a arena de vez, altere o `SandboxSceneBuilder.cs`.
  - O `Assets/_Project/Data/PlayerConfig.asset` só é criado se ainda não existir. Se existir, é reaproveitado e os seus ajustes não se perdem.
  - A cena entra sozinha na lista de cenas da build.

## 3. O que o script monta (para conferir e entender)

**Arena** (objeto `Arena`): chão de 50 × 50 m, quatro paredes de 4 m de altura, uma plataforma de 1,5 m e uma rampa de 15° para subir nela. A borda da plataforma serve para testar a queda.

**Jogador:**

```
Player  (Character Controller, Player Input Reader, Player Motor, Player Look)
├── Body   (malha da cápsula, sem colisor)
└── Head   (1,7 m de altura)
    └── Main Camera   (Near Clip = 0.05)
```

- **Character Controller:** Center (0, 1, 0), Radius 0.4, Height 2.
- **Referências já ligadas:** *Actions* → `GameControls`; *Config* → `PlayerConfig` (no Motor e no Look); *Head* → `Head`.
- O `Body` não tem colisor, porque o Character Controller já é o colisor do jogador. Dois colisores fariam o jogador colidir consigo mesmo.

## 4. Rodar os testes

**Window → General → Test Runner → EditMode → Run All**. Todos verdes, incluindo os novos `FirstPersonMathTests`.

## 5. Testar em Play

| Faça | Deve acontecer |
| --- | --- |
| Clique em Play | O cursor some e fica preso no centro da tela |
| Mexa o mouse | A visão gira na hora, sem atraso nem suavização |
| Olhe para cima e para baixo até o fim | A visão para perto da vertical (85°) e nunca vira de cabeça para baixo |
| Segure W e solte | O jogador chega à velocidade máxima rápido e para quase na hora ao soltar |
| W + D (diagonal) | A mesma velocidade de andar reto, não mais rápido |
| Ande contra uma parede | O jogador para na parede e desliza ao longo dela se andar na diagonal |
| Suba a rampa e saia pela borda da plataforma | O jogador cai com peso e pousa sem quicar |
| Com um controle: analógico esquerdo e direito | Anda e olha. A velocidade de giro não depende do FPS |
| **Esc** | O Editor solta o cursor (comportamento do próprio Editor; o menu de pausa vem na Etapa 9) |

Ajuste os valores no `PlayerConfig` **durante o Play**: as mudanças valem na hora e continuam salvas depois do Play, porque o asset não é recriado. Exceção: `Move Speed` é lido uma vez no início, porque vira o valor base de um atributo (`Stat`) que as melhorias vão modificar.

## Valores iniciais (provisórios, para ajustar sentindo)

| Campo | Valor | Por quê |
| --- | --- | --- |
| Move Speed | 7 m/s | Rápido o bastante para uma arena cercada, mais lento que um shooter de arena puro, porque o combate é corpo a corpo e o dash é a ferramenta de fuga |
| Acceleration | 60 m/s² | Chega à velocidade máxima em cerca de 0,12 s: resposta imediata |
| Deceleration | 80 m/s² | Para em menos de 0,1 s: frear mais rápido do que acelerar dá controle firme |
| Gravity | 25 m/s² | Cerca de 2,5× a real, para a queda ter peso |
| Max Fall Speed | 50 m/s | Só um teto de segurança |
| Grounded Stick Speed | 2 m/s | Mantém o controller colado em rampas e degraus |
| Mouse Sensitivity | 0,1 °/pixel | Mais ou menos o padrão dos FPS no PC |
| Stick Look Speed | 180 °/s | Meia volta por segundo com o analógico no máximo |
| Max Pitch | 85° | Abaixo de 90° evita a virada de câmera na vertical |
