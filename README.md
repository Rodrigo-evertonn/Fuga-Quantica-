# Fuga Quântica

Projeto acadêmico de um jogo 2D top-down de puzzle e aventura para desktop, desenvolvido no Unity.

## Integrantes

- Rodrigo Everton
- Lucas Lopes
- Carlos Eduardo
- Vitor Vieira

## Ideia inicial

O jogador controla um engenheiro espacial que explora setores fechados de uma estação orbital em ruínas. Em cada fase, precisa recolher as baterias de emergência e evitar lasers e abismos. O teleporte permite atravessar obstáculos. Com todas as baterias coletadas, a cápsula de fuga é ativada e libera a saída para o próximo setor.

## Campanha

No menu inicial, escolha **Começar jogo** para entrar na primeira fase. Em **Opções**, é possível alternar a tela cheia e a exibição das dicas de controles. O jogo salva essas preferências no computador.

Use **WASD** ou as **setas** para mover. **Espaço** ativa o teleporte curto do astronauta na última direção de movimento. Ele alcança 2,65 unidades e recarrega em 1,25 segundo.

Os portais do chão funcionam ao pisar neles. No Reator, o abismo central é largo demais para o teleporte curto. Use os portais para atravessar e voltar se faltar alguma bateria.

Colete todas as baterias da fase antes de entrar na cápsula. Ao tocar em um perigo, a fase reinicia. A cápsula do Hangar leva à tela **Você escapou!**, com o botão **Voltar ao menu**.

| Ordem | Cena | Baterias |
| --- | --- | --- |
| 1 | Fase principal | 3 |
| 2 | Depósito | 3 |
| 3 | Laboratório | 4 |
| 4 | Reator | 4 |
| 5 | Hangar | 5 |

## Edição no Unity

- Para pintar o cenário, abra **Window → 2D → Tile Palette**, escolha a paleta **Estacao** e selecione uma camada de **Piso da estação** na cena.
- As janelas panorâmicas ficam na camada **Piso**. Cada linha de quatro peças do observatório forma uma vista. As janelas menores ficam em **Casco e vigias**.
- Para editar os movimentos, selecione **Astronauta** ou **Portal** na Hierarchy. A janela **Animation** mostra os quadros de cada clipe e a janela **Animator** mostra os estados e as transições.

## Tecnologia

- Unity 6 (6000.5.7f1)
- 2D com Universal Render Pipeline
- Input System

## Como abrir

Abra a pasta do repositório pelo Unity Hub usando Unity 6000.5.7f1. Para jogar desde o começo, abra `Assets/Scenes/Menu inicial.unity` e clique em **Play**. Cada fase também pode ser aberta diretamente para testar no editor.
