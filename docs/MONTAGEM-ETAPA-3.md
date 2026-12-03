# Etapa 3 — pulo e dash com cargas

Esta etapa acrescenta o pulo, o dash com cargas de estamina, a primeira versão da máquina de estados do jogador e um HUD provisório com as cargas.

## 1. Deixar a Unity recompilar

1. Clique na janela da Unity e espere a barra de progresso terminar.
2. **Window → General → Console**: nenhum erro vermelho.

## 2. Gerar a cena de novo

1. Menu **Tools → Game → Create Sandbox Scene → Overwrite**.
2. O que muda em relação à Etapa 2:
   - `Player` ganha **Health**, **Player State Machine** e **Player Dash** (com o `DashConfig` ligado).
   - `Assets/_Project/Data/DashConfig.asset` é criado. O `PlayerConfig` existente é mantido; os campos novos de pulo aparecem nele com os valores padrão, e o antigo **Gravity** some (agora a gravidade é calculada a partir do pulo).
   - Um Canvas `HUD` com `DashCharges` no centro de baixo da tela. As barras são criadas pelo código no Play, uma por carga.

## 3. Rodar os testes

**Window → General → Test Runner → EditMode → Run All**. Todos verdes, incluindo os novos `DashChargesTests`, `JumpRulesTests` e `PlayerStateRulesTests` e os testes de pulo e gravidade em `FirstPersonMathTests`.

## 4. Testar em Play

| Faça | Deve acontecer |
| --- | --- |
| **Espaço** parado | Sobe rápido cerca de 1,6 m, sem flutuar no topo, e cai mais rápido do que subiu |
| **Espaço** de novo no ar | Pulo duplo: sobe mais cerca de 1,2 m a partir de onde estava |
| **Espaço** uma terceira vez no ar | Nada; o pulo duplo volta ao tocar o chão |
| Ande para fora da plataforma e aperte **Espaço** logo em seguida | Ainda conta como pulo do chão (coyote time), e o pulo duplo continua disponível |
| Aperte **Espaço** um instante antes de pousar, já sem pulo duplo | Pula assim que toca o chão (buffer) |
| **Shift** parado | Dash curto e rápido **para frente** |
| **Shift** segurando A, S ou D | Dash para a esquerda, para trás ou para a direita, em relação a para onde você olha |
| Três dashes seguidos | Três barras esvaziam; o quarto Shift não faz nada |
| Espere | As barras enchem **uma de cada vez**, cerca de 1,5 s cada; a que está enchendo aparece mais apagada |
| Dash enquanto uma barra está pela metade | A barra que estava enchendo continua de onde parou |
| Pule e dê dash no ar | O jogador vai reto na horizontal, sem cair durante o dash, e só cai depois |
| Pule, dê dash no ar e aperte **Espaço** | O pulo duplo ainda funciona depois do dash |
| Dash contra uma parede | Para na parede, sem atravessar |
| Fim do dash | Para rápido, sem escorregar longe |
| Com um controle | **A** pula e **B** dá dash |

A invulnerabilidade do dash ainda não dá para ver, porque nada causa dano. Ela é testada na Etapa 4, quando o jogador puder ser atingido.

## Valores iniciais (provisórios)

| Asset | Campo | Valor | Por quê |
| --- | --- | --- | --- |
| PlayerConfig | Jump Height | 1,6 m | Pulo alto, um pouco abaixo do Doom; a velocidade de saída é calculada para essa altura exata |
| PlayerConfig | Time To Apex | 0,28 s | Chega ao topo rápido; dá uma gravidade de subida de cerca de 41 m/s² |
| PlayerConfig | Fall Gravity Multiplier | 1,6 | A queda é mais pesada que a subida, então o pulo não flutua |
| PlayerConfig | Air Jumps | 1 | Pulo duplo |
| PlayerConfig | Air Jump Height | 1,2 m | O segundo pulo é um pouco menor que o primeiro |
| PlayerConfig | Coyote Time | 0,1 s | Perdoa apertar o pulo um instante depois de sair da borda |
| PlayerConfig | Jump Buffer Time | 0,1 s | Perdoa apertar o pulo um instante antes de pousar |
| DashConfig | Max Charges | 3 | Permite uma sequência de fuga, mas obriga a administrar a estamina |
| DashConfig | Recharge Seconds | 1,5 s por carga | Tanque vazio volta inteiro em 4,5 s |
| DashConfig | Distance / Duration | 6 m em 0,15 s | 40 m/s: lê como um "teleporte curto", rápido o bastante para sair de um cerco |
| DashConfig | Hold Height In Air | ligado | O dash no ar fica previsível e serve para atravessar vãos |
| DashConfig | Invulnerability Seconds | 0,15 s | Igual ao dash: invulnerável só enquanto se move |
