# Etapa 1 — fundações

Esta etapa não tem cena nem prefab. Ela cria a base que as próximas etapas usam: eventos, pool, dano, atributos e testes.

## 1. Deixar a Unity recompilar

1. Com o projeto aberto, clique na janela da Unity para ela detectar os arquivos novos.
2. Espere a barra de progresso no canto inferior direito terminar.
3. **Window → General → Console**: não pode haver erro vermelho. Se houver, copie o erro e mande.

## 2. Conferir os assemblies

No **Project**, em `Assets/_Project/`, devem existir:

| Assembly | Pasta | Para quê |
| --- | --- | --- |
| `Game.Runtime` | `Scripts/Runtime/` | Código do jogo |
| `Game.Editor` | `Scripts/Editor/` | Ferramentas de Editor (vazio por enquanto) |
| `Game.Tests.EditMode` | `Tests/EditMode/` | Testes da lógica pura |
| `Game.Tests.PlayMode` | `Tests/PlayMode/` | Testes com cena (vazio por enquanto) |

## 3. Rodar os testes

1. **Window → General → Test Runner**.
2. Aba **EditMode → Run All**.
3. Todos os testes devem ficar verdes:
   - `CooldownTests` e `HealthPoolTests` (já existiam);
   - `StatTests` (atributos com modificadores);
   - `ComponentPoolTests` (pool de objetos).
4. A aba **PlayMode** fica vazia por enquanto. É esperado.
