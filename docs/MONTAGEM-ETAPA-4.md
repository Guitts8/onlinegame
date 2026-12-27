# Etapa 4 — vida, invulnerabilidade e morte do jogador

Esta etapa dá vida ao jogador, troca a invulnerabilidade de um booleano por uma janela que aceita várias fontes, cria o estado `Dead`, dispara os primeiros eventos da partida (`PlayerDamaged` e `PlayerDied`) e acrescenta uma barra de vida provisória e um volume de dano para testar.

## 1. Deixar a Unity recompilar

1. Clique na janela da Unity e espere a barra de progresso terminar.
2. **Window → General → Console**: nenhum erro vermelho.

## 2. Gerar a cena de novo

1. Menu **Tools → Game → Create Sandbox Scene → Overwrite**.
2. O que muda em relação à Etapa 3:
   - Um objeto `MatchContext` na raiz da cena.
   - `Player` ganha **Player Health**, já ligado ao `PlayerConfig` e ao `MatchContext`.
   - O `PlayerConfig` ganha os campos **Max Health** e **Hit Invulnerability Seconds**, com os valores padrão.
   - No `HUD`, uma barra de vida vermelha logo acima das cargas do dash.
   - Um cubo vermelho `DamageVolume` à esquerda de onde o jogador nasce. O material dele é criado em `Assets/_Project/Art/Placeholder/DamageVolume.mat`.

## 3. Rodar os testes

**Window → General → Test Runner → EditMode → Run All**. Todos verdes, incluindo os novos `InvulnerabilityWindowTests` e os testes de `Dead` em `PlayerStateRulesTests`.

## 4. Testar em Play

O cubo vermelho causa 10 de dano a cada 0,25 s enquanto o jogador está dentro dele.

| Faça | Deve acontecer |
| --- | --- |
| Entre no cubo vermelho e fique parado | A barra de vida cai 10% por vez, **mais devagar** do que o cubo bate: um acerto a cada 0,6 s, por causa da invulnerabilidade pós-dano |
| Saia do cubo | A vida para de cair |
| Fique a uns 2 m do cubo e atravesse-o com **Shift** | Nenhum dano: a invulnerabilidade do dash cobre a travessia |
| Atravesse o cubo andando, sem dash | Leva dano |
| Fique dentro até a vida zerar | O jogador para: não anda, não olha, não pula e não dá dash. Se estava no ar, cai até o chão |
| Morra no meio de um dash | O dash termina normalmente, sem deslizar para sempre |

Para recomeçar depois de morrer, saia do Play e entre de novo. O reinício da partida vem na Etapa 9.

Os eventos `PlayerDamaged` e `PlayerDied` ainda não têm ouvintes na cena. O combo (Etapa 8) e as telas (Etapa 9) vão usá-los.

## Valores iniciais (provisórios)

| Asset | Campo | Valor | Por quê |
| --- | --- | --- | --- |
| PlayerConfig | Max Health | 100 | Número redondo para ajustar depois com os inimigos |
| PlayerConfig | Hit Invulnerability Seconds | 0,6 s | Evita que vários inimigos acertem no mesmo instante e tirem a vida de uma vez |
| DamageVolume (componente) | Damage / Interval | 10 a cada 0,25 s | Ferramenta de teste; o intervalo é menor que a invulnerabilidade para ela ficar visível |
