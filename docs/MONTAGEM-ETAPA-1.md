# Etapa 1 — montar o projeto e a cena de teste

Faça uma vez, na ordem. Leva uns 30 minutos.

## 1. Criar o projeto Unity dentro do repositório

O repositório já tem os scripts, mas ainda não tem o projeto Unity (as pastas `Packages/` e `ProjectSettings/`). O Unity Hub não cria projeto numa pasta que já tem arquivos, então:

1. No **Unity Hub → New project**, escolha **Universal 3D** (URP) com a versão **Unity 6 LTS**. Nome: `onlinegame`. Local: uma pasta temporária qualquer (ex.: `Documentos/temp`). Crie e, quando a Unity abrir, **feche a Unity**.
2. Abra um terminal **dentro da pasta do projeto que a Unity criou** e rode:
   ```bash
   git init -b main
   git remote add origin https://github.com/Guitts8/onlinegame.git
   git pull origin main
   ```
   Isso traz os scripts, o `.gitignore` e este guia para dentro do projeto.
3. Abra o projeto pelo Unity Hub (**Add → Add project from disk**, se ele não aparecer na lista).

## 2. Conferir os pacotes

**Window → Package Manager → In Project.** Precisam estar instalados:

- **Input System**
- **Test Framework**

Se faltar algum, instale pela aba **Unity Registry**. Depois, em **Edit → Project Settings → Player → Other Settings → Active Input Handling**, deixe **Input System Package (New)** ou **Both**. Se a Unity pedir para reiniciar, aceite.

Abra **Window → General → Console**: não pode haver erro vermelho. Se houver, copie o erro e me mande.

## 3. Rodar os testes

**Window → General → Test Runner → EditMode → Run All.** Os 17 testes devem ficar verdes. Se algum falhar, me mande o nome do teste e a mensagem.

## 4. Montar a cena de teste

1. **File → New Scene → Basic (URP)** e salve como `Assets/_Project/Scenes/Sandbox.unity`.
2. **Chão:** GameObject → 3D Object → **Plane**. Em Transform, Scale `5, 1, 5` (fica 50 × 50 metros).
3. **Obstáculos** (para sentir a colisão): crie 3 ou 4 **Cubes** espalhados, com escalas diferentes.
4. **Jogador:**
   - GameObject → 3D Object → **Capsule**, nome `Player`, Position `0, 1, 0`.
   - **Remova** o componente **Capsule Collider** (o CharacterController já é a colisão).
   - Add Component → **Character Controller** (deixe os valores padrão).
   - Add Component → **Health**, **Player Aim** e **Player Motor**.
   - Para ver para onde ele olha: crie um **Cube** filho do Player, Scale `0.3, 0.3, 0.6`, Position `0, 0.5, 0.5`. Remova o Box Collider desse cubo.
5. **Câmera:** selecione **Main Camera** → Add Component → **Camera Rig** → arraste o `Player` para o campo **Target**.
6. Salve a cena (Ctrl+S) e aperte **Play**.

## 5. O que testar

- **WASD** move, e "para cima" é sempre para o fundo da tela.
- O jogador vira para o **mouse**. Com controle, o **analógico direito** mira; mexer o mouse de novo devolve a mira ao mouse.
- **Espaço** faz a esquiva na direção do movimento (parado, na direção para onde olha). Apertar de novo logo em seguida não funciona: é o cooldown.
- A câmera segue suave e se inclina um pouco para onde você mira.
- Encostar nos cubos não atravessa nem empurra nada.

Ajuste valores no Inspector **durante o Play** para sentir a diferença (velocidade, aceleração, distância da esquiva). O que ficar bom, anote: valores mudados em Play Mode voltam ao sair do Play.

## 6. Enviar para o GitHub

```bash
git add -A
git commit -m "Projeto Unity e cena de teste da etapa 1"
git push -u origin main
```

Confira antes do commit que as pastas `Library/`, `Temp/` e `Logs/` **não** aparecem no `git status`. O `.gitignore` já cuida disso.

Depois me conte o que achou do movimento: rápido, lento, escorregadio, duro. Ajustamos antes da etapa 2.
