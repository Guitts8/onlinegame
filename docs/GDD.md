# GDD — onlinegame (nome provisório)

Versão 0.1 · 2026-12-02 · Autor: [seu nome]

Legenda: ✅ decidido · 🟡 em aberto ou recomendado, aguardando decisão.
Todo valor numérico citado aqui é configurável no código. Os números marcados como "meta" são sensações-alvo que o balanceamento precisa atingir.

---

## Visão geral

- Jogo single-player de ação em arena, 3D, **primeira pessoa**, fantasia sombria medieval. Unity 6 + C#.
- Partidas curtas (3 a 5 minutos), em ondas, que terminam em pontuação e placar local.
- Peça principal de portfólio para vagas júnior de gameplay programmer. Regra de escopo: pequeno e completo vale mais que grande e inacabado.

---

## 1. Pilares ✅

**Tom geral, acima dos pilares: BRUTAL.** Impacto pesado em cada golpe, sangue exagerado (no estilo Doom) e dificuldade alta.

**Pilares:**
1. **Tensão:** a pressão sobe ao longo da noite; o perigo vem de todos os lados.
2. **Euforia:** acontece durante a matança e cresce junto com a dificuldade.
3. **Alívio:** sobreviver até o amanhecer.

**Arco da partida:** a pressão sobe (tensão) → a matança vira prazer (euforia) → a sobrevivência ao nascer do sol (alívio).

**Anti-pilar:** nada fofo nem cartunesco. Low poly é permitido, desde que sério e agressivo.

**Referências-chave:** o final de campanha do Left 4 Dead (escapar na última chance, "em cima da linha"); a violência do Doom.

**Prioridade:** a qualidade e a dificuldade vêm antes da acessibilidade para o recrutador. Ele pode morrer antes de ver o final (ver o vídeo do portfólio).

---

## 2. Premissa e tom ✅

- **Época:** Idade Média.
- **Mundo:** o Apocalipse aconteceu, como numa história alternativa.
- **Premissa:** um templário de uma ordem fictícia protege sua paróquia, a casa de Deus e a casa dele, de hordas de demônios que invadem por todos os lados durante uma noite. Ao amanhecer, os demônios queimam e voltam para o inferno.
- **Fé:** cristianismo. A ordem é fictícia, com símbolo próprio. 🟡 Ao criar o símbolo, verificar que ele não lembra símbolos usados por grupos extremistas.
- **Tom:** o jogo acredita na fé do templário de forma tão absoluta que beira o cômico.
- **Regra de tom:** o templário e o mundo **nunca percebem que são engraçados**. Nada de piadas, frases de efeito ou piscadelas para o jogador. A comédia nasce da seriedade absoluta, nunca da piada (o estilo do Doom Slayer, não o do Duke Nukem).
- **A morte não existe na ficção.** Cada tentativa é independente; a história não reconhece as mortes.
- 🟡 Por que o mundo está vazio: pode ser explicado pelo Apocalipse ou simplesmente não mencionado.

---

## 3. Protagonista ✅

**Quem é:** um templário. Homem vivo, de carne e osso. Sente dor e cansaço, mas nunca medo. É santo a ponto de beirar o transcendental, casto, despreza todo tipo de pecado. Poderoso, mas não todo-poderoso.

**Por que luta:** a paróquia é a casa de Deus e a casa dele. Por isso a defende.

**Voz:** tem voz (ator humano real). Reage às interações. Ver a seção 7.

### Kit

| Elemento | Regra |
| --- | --- |
| Câmera | Primeira pessoa. |
| Ataque corpo a corpo | Combo de ataques, **ilimitado** (não gasta estamina). Força fora do normal: knockback forte, hitstop, inimigos arremessados. Cada golpe tem um tempo de recuperação em que o jogador fica exposto. |
| Pulo | Pulo alto e responsivo, com referência no Doom (um pouco menor), e **pulo duplo**. O dash pode ser usado durante o pulo. |
| Dash | Esquiva com invulnerabilidade curta. **Pode interromper um ataque no meio.** Pode evitar o agarrão. É usado para se soltar do agarrão. |
| Estamina | Limita **só o dash**. Funciona como cargas que recarregam (número de cargas e tempo de recarga configuráveis). A recarga continua sempre, inclusive com o jogador agarrado. Leitura narrativa: ele se cansa ao fugir, nunca ao golpear. |
| Aura dourada | Estado ligado ao combo: liga acima de um limite de combo e acrescenta um bônus ao multiplicador de **pontos** (não aumenta o dano). Em primeira pessoa, aparece nos braços, na arma, nas bordas da tela e no som. Apaga quando o combo quebra. ✅ A aura também é o **estado da arma especial**: liga quando o jogador gasta o 5x e apaga quando a arma especial acaba; só volta quando as barras enchem de novo. 🟡 Como isso convive com a regra do limite de combo acima. |
| Subarmas | Itens sagrados arremessáveis (por exemplo, bombas de água benta). Referência: o sistema de subarmas de Castlevania. Regras abaixo. |
| Execução | Golpe final especial. 🟡 Gatilho, recompensa e formato em aberto (versão cinematográfica com animação sincronizada ou versão curta com câmera, hitstop e sangue). |

### Armas principais

- **Sem armas de fogo.** Esse é o diferencial do jogo. As subarmas são arremessáveis.
- ✅ O jogador **escolhe a arma antes da partida**, numa tela de seleção. Opções: **maça**, **machado grande** e **espada grande**.
- ✅ As armas diferem **só nos números** (por exemplo, dano, alcance, velocidade, knockback e hitstop). Os golpes e as mecânicas são os mesmos.
- ✅ **Arma especial (4ª):** uma espada grande que solta ondas de poder (projéteis). É liberada ao **gastar o multiplicador no nível máximo (5x)**. Depois dela, o multiplicador **volta a 1x**. Referência de sensação: as armas divinas de God of War, sem copiar o visual.
- 🟡 Como a arma especial termina: tempo fixo, número de golpes ou outra regra.
- ✅ **M1:** só a espada grande.

### Regras das subarmas ✅

- O jogador carrega **duas subarmas** ao mesmo tempo.
- Cada subarma tem **munição própria**.
- As subarmas caem de **demônios mortos** e de **objetos da paróquia**.
- Ao pegar uma subarma:
  - igual a uma que já carrega e com munição incompleta → recarrega a munição dela;
  - igual a uma que já carrega e com munição cheia → vira **pontos**;
  - diferente, com um espaço livre → é equipada;
  - diferente, com os dois espaços cheios → vira **pontos**.
- Quando a munição de uma subarma chega a zero, **o espaço fica livre**.
- 🟡 Lista fechada de subarmas: uma na versão mínima, no máximo três no jogo final (recomendação).

---

## 4. Inimigos ✅

**Estados base, compartilhados por todos:** perseguir → avisar o ataque → atacar → recuperar.
Estados globais: morto; banido (no amanhecer). Cada tipo acrescenta só o que é exclusivo dele.
Os demônios comuns são **instintivos**, sem cognição. O general é **consciente**.

| Tipo | Papel | O que faz | Meta de perigo |
| --- | --- | --- | --- |
| Massa comum | Pressão e combustível da euforia | Corpo a corpo simples. Sozinho é inferior ao templário. | Uns 10 ao mesmo tempo derrubam o jogador. |
| Especial de perto | Pune o jogador **confiante** | **Agarrão:** prende o jogador, que precisa se soltar enquanto a horda bate nele. | 3 ao mesmo tempo podem matar. |
| Especial de longe | Pune o jogador **desatento** | Ataca à distância com projéteis (o mesmo sistema das subarmas). 🟡 Recomendado: um estado extra para manter distância. | — |
| General | Épico; não pune um comportamento específico | Muito dano e muita vida. Consciente, como um general do mal demoníaco. Referência de atitude e de luta: Aatrox (League of Legends), **sem copiar o visual**. Tem voz. | — |

### Agarrão ✅
- O jogador se solta usando o dash, o que gasta uma carga.
- O dash também evita o agarrão antes de ele acontecer.
- **Sem carga, o jogador fica preso até uma carga recarregar.** É controle, e é intencional. A recarga continua durante o agarrão e os marcadores de carga ficam bem visíveis.
- Depois de se soltar, o jogador fica **4 segundos imune** a agarrões (configurável).

### Generais ✅
- **Dois por partida:** um na hora mais escura da noite e outro no amanhecer.
- **Ao morrer**, um general deixa os outros demônios **com raiva** pelo resto da onda: eles ficam mais rápidos (movimento e animação acelerados juntos, com multiplicador configurável).
- O general do amanhecer **pode ser morto antes de o sol nascer.** Dá pontos e o tira do mapa, mas também gera raiva. É um risco escolhido pelo jogador.
- **Ao nascer do sol**, o general volta ao inferno **sem queimar**: ele recua.

### Amanhecer ✅
- Os demônios instintivos queimam e voltam para o inferno.
- O general recua para o inferno sem queimar.
- É um único evento global com respostas diferentes por tipo.

🟡 Ainda em aberto: o ataque marcante do general e como ele usa a área (recomendação: golpes em área com aviso no chão, respondidos com o dash).

---

## 5. Melhorias ✅ (estrutura) · 🟡 (conteúdo)

- Entre as ondas, o jogador escolhe **uma** melhoria entre várias opções, sorteadas aleatoriamente.
- As melhorias mudam **números** (atributos), **comportamentos** (o que uma ação faz) e **subarmas**.
- Referências: modo Valhalla de God of War Ragnarök; Hades.
- 🟡 A lista de melhorias.
- 🟡 Quantas opções aparecem a cada escolha.
- 🟡 Se a mesma melhoria pode ser pega mais de uma vez para se fortalecer.
- 🟡 O que é uma melhoria dentro da ficção.
- Recomendação de escopo: muitas melhorias de números (só dados) e poucas de comportamento (cada uma é uma pequena feature).

---

## 6. Estrutura da partida

- ✅ Duração de 3 a 5 minutos. As ondas são configuráveis.
- ✅ Os inimigos surgem por **todos os lados** da arena, em vários pontos de spawn nas bordas.
- ✅ A partida acontece durante **uma noite**. O primeiro general aparece na hora mais escura; o segundo, no amanhecer.
- ✅ **Última onda por tempo:** sobreviver até o sol nascer, não eliminar todos. O spawn acelera até o amanhecer.
- ✅ **Vitória:** sobreviver até o amanhecer.
- ✅ **Derrota:** morte. A partida reinicia do zero, mas a **pontuação daquela tentativa fica salva** num placar local.
- ✅ **A arena vai ficando pintada de sangue** ao longo da partida (chão, paredes, inimigos).
- 🟡 Recomendado: a luz e o céu mudam a cada onda, como uma barra de progresso dentro do mundo. A noite fica mais escura antes de clarear no amanhecer.
- 🟡 Número de ondas, duração de cada uma e composição.
- 🟡 Os demônios queimados pelo sol dão pontos? (Há risco de o jogador deixar inimigos acumularem de propósito.)

### Pontuação ✅
- Pontos por morte, multiplicados pelo **combo**.
- ✅ O **multiplicador vai até 5x**, em **5 barras** que precisam ser cheias. Níveis: 1x devout, 2x blessed, 3x holy, 4x seraphic, 5x divine.
- ✅ No nível máximo, o multiplicador pode ser **gasto** para usar a arma especial (ver "Armas principais"). Depois, volta a 1x.
- 🟡 O que enche as barras (acertos, mortes ou os dois) e se levar dano esvazia barras ou só quebra o combo.
- O **combo quebra** ao receber dano **ou** ao ficar um tempo sem acertar ninguém (tempo configurável).
- A **aura** liga acima de um limite de combo e soma um bônus ao multiplicador.
- Subarmas que excedem o limite viram pontos.
- Matar um general dá pontos.
- **Placar local** com as melhores tentativas, salvo entre sessões, com entrada de nome.

---

## 7. Abertura e final

**Os textos são escritos pelo autor. Nenhum texto narrativo deve ser gerado.**

- ✅ **Abertura:** tela de texto curta e **pulável**, porque aparece a cada reinício.
- ✅ **Final:** só na vitória. Registro triunfal ("o amanhecer glorioso"). O recuo do general mostra que a noite foi vencida, mas a guerra não.
- ✅ **Morte:** tela de pontuação e placar, sem texto narrativo.
- ✅ **Vozes durante a partida:** só o templário e o general falam. São atores humanos reais, com autorização por escrito, e há legendas.
  - **Templário:** fala em 1 de cada 5 execuções, ao pegar armas e em outras interações. Nos outros momentos, sons sem palavras (esforço, dor, respiração). 🟡 Recomendado: um tempo mínimo entre falas.
  - **Direção de atuação:** total sinceridade, sem nunca "piscar" para o jogador.
- 🟡 O que a abertura e o final precisam comunicar.

---

## 8. Nome do jogo 🟡

"onlinegame" é provisório.

---

## 9. Referências visuais e sonoras

**Todos os assets são feitos por humanos e licenciados. Nada de imagem, modelo, áudio ou voz gerados por IA.**

- **Low poly sério:** proporções realistas (cabeça grande lê como fofo), paleta dessaturada em que o vermelho do sangue se destaca, iluminação escura com neblina e contraste, animações com peso. Referências: Ultrakill, Dusk.
- **Ambiente medieval:** paróquia, cemitério, objetos quebráveis.
- **Demônios:** os quatro tipos precisam parecer do mesmo mundo; de preferência do mesmo pack ou do mesmo artista.
- **Primeira pessoa:** braços e armas com animações de ataque licenciadas.
- **Sangue:** decals que se acumulam (chão e paredes), respingos e desmembramento.
- **Áudio:** som posicional forte (ameaças pelas costas), aviso sonoro nos ataques, vozes reais.
- 🟡 Lista concreta de assets.

---

## Referências por sistema (para estudar, não para copiar)

| Referência | O que estudar |
| --- | --- |
| Left 4 Dead | Final de campanha, inimigos especiais que punem comportamentos, AI Director, o Tank |
| Doom / Doom Eternal | Violência, dash com cargas, execuções que devolvem recursos, protagonista sério |
| Hotline Miami | Tom, pontuação com combo, reinício instantâneo |
| Dark Messiah of Might and Magic | Combate corpo a corpo em primeira pessoa |
| Ultrakill / Dusk | Low poly brutal, movimentação e dash |
| Castlevania | Subarmas e drops de objetos do cenário |
| Halo | Inimigos que mudam de comportamento quando o líder morre |
| Hades / God of War Ragnarök: Valhalla | Escolha de melhorias entre opções em partidas curtas |
| Aatrox (League of Legends) | Atitude e golpes em área do general (nunca o visual) |
