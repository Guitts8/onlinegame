Leia `CLAUDE.md` e `docs/GDD.md` antes de qualquer coisa. Eles têm as regras do projeto, a regra de autoria e todas as decisões de design até agora. Siga-os à risca.

## Objetivo desta sessão: Marco 1, versão mínima jogável

Ao final do M1, devo conseguir jogar, numa arena cinza feita de primitivas, uma partida completa só com o inimigo comum: as ondas chegam por todos os lados, eu luto com combo e dash, o sol nasce, os inimigos são banidos e eu venço. Ou então eu morro e vejo minha pontuação. Tudo com valores ajustáveis em ScriptableObjects e com game feel já perceptível nos golpes.

Fora do M1, a ser feito depois: subarmas, especiais, generais, melhorias (apenas um stub da tela entre ondas), execução, falas, placar persistente e assets finais.

## Etapas

Trabalhe **uma etapa por vez**. Para cada uma: plano curto → espere minha aprovação → implemente → entregue os arquivos, os passos no Editor, como testar e o porquê das decisões. Depois espere minha aprovação para seguir.

**Etapa 0: entendimento e fundação (ainda sem gameplay).**
- Resuma em até 10 linhas o que vai construir no M1 e liste suas dúvidas sobre o GDD.
- Verifique o projeto Unity aberto: versão, render pipeline, pacotes instalados. Diga o que falta instalar (Input System, AI Navigation, Test Framework).
- Proponha a estrutura de pastas, as assembly definitions e a abordagem de eventos (com justificativa).

**Etapa 1: fundações.**
- Pastas, assembly definitions (Runtime, Editor, Tests EditMode/PlayMode).
- Sistema de eventos escolhido.
- Pool genérico.
- `IDamageable` e `DamageInfo`.
- Base de atributos com modificadores.

**Etapa 2: controle em primeira pessoa.**
- Movimento, mouse look e gravidade.
- Valores em `PlayerConfig`.
- Ações no Input System.

**Etapa 3: dash.**
- Direção pelo input. Distância e duração configuráveis.
- Invulnerabilidade durante o dash.
- **Cargas de estamina** com recarga contínua (a estamina só é usada pelo dash).
- Pode cancelar ataques.
- Indicador provisório das cargas na tela.
- Testes EditMode para a lógica das cargas.

**Etapa 4: vida e dano do jogador.**
- Vida, invulnerabilidade e morte, disparando um evento.

**Etapa 5: combo corpo a corpo com game feel.**
- Sequência de golpes configurável e ataque ilimitado.
- Buffer de input.
- Janela ativa de acerto (overlap no frame ativo) e recuperação em que o jogador fica exposto.
- Cancelamento pelo dash.
- **Hitstop, tremor de câmera e knockback forte** (força fora do normal), todos configuráveis.
- Arma provisória com primitivas.

**Etapa 6: inimigo comum e FSM base.**
- FSM compartilhada (`Chase`, `Telegraph`, `Attack`, `Recover`, `Dead`, `Banished`) com NavMeshAgent.
- Aviso de ataque legível (cor e som provisórios).
- `EnemyConfig`.
- Escuta o evento de amanhecer e vai para `Banished` a partir de qualquer estado (efeito provisório de queimar e sumir).
- Meta de balanceamento: uns 10 inimigos comuns ao mesmo tempo derrubam o jogador.

**Etapa 7: ondas, spawn e amanhecer.**
- `MatchConfig` e `WaveConfig`.
- Pontos de spawn ao redor da arena.
- Limite de inimigos vivos por tipo.
- Estado "entre ondas" com um stub para a futura escolha de melhoria.
- **A última onda é por tempo:** sobreviver até o amanhecer, com spawn acelerando.
- Evento de amanhecer → vitória.

**Etapa 8: pontuação.**
- Pontos por morte e combo.
- O combo quebra **ao receber dano ou após um tempo sem acertar**.
- Multiplicador por faixas de combo.
- **Aura:** acima de um limite de combo, acrescenta um bônus ao multiplicador. Indicador provisório: brilho nas bordas da tela.
- Testes EditMode para combo, multiplicador e aura.

**Etapa 9: fluxo mínimo.**
- Tela de abertura **pulável**, com `[[PLACEHOLDER]]`.
- Partida.
- Entre ondas.
- Vitória, com tela de final usando `[[PLACEHOLDER]]`.
- Morte → tela de pontuação → reiniciar do zero.
- Pausa.

## Lembretes

- Nenhum texto narrativo, nome ou asset gerado. Use placeholders e primitivas.
- Nada de números mágicos: tudo em ScriptableObjects, com valores iniciais razoáveis que você me explica.
- O que estiver 🟡 no GDD: implemente de forma configurável e me pergunte.

Comece pela Etapa 0.
