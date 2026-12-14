# Cyber Runner: Protocolo Energia 🎮🤖

Jogo de plataforma 2D desenvolvido como projeto prático da disciplina de **Game Development** (UniFECAF), aplicando conceitos de física 2D, movimentação responsiva, Inteligência Artificial de patrulha, Level Design progressivo, HUD/UI e sonorização utilizando **Unity Engine** e **C#**.

## 📖 Sobre o Jogo
No ano de 2140, uma falha crítica desligou os reatores principais do Complexo Industrial Setor-9. O jogador controla a unidade **CR-07**, um robô ágil encarregado de atravessar 3 setores de dificuldade crescente, desviar de drones de segurança e perigos ambientais, e coletar todas as **Células de Energia** para reativar os portais de saída.

## 🧩 Mecânicas Implementadas
- **Movimentação Fluida:** Andar, correr (Sprint com rastro visual), pular, pulo duplo com propulsor e escalada de dutos/escadas.
- **Física e Colisões 2D:** Simulação com `Rigidbody2D`, `Collider2D`, *One-Way Platforms* (plataformas atravessáveis por baixo) e detecção de *Triggers* para itens e perigos.
- **Inimigos com IA:** Drones patrulheiros com movimentação autônoma entre pontos de limite e detecção de colisão.
- **Level Design Progressivo:** 3 fases estruturadas com curva de aprendizado gradual (introdução de mecânicas -> verticalidade e inimigos -> desafios combinados).
- **HUD e Feedback:** Interface em tempo real exibindo Vidas, Pontuação, Células Coletadas, Fase Atual e disponibilidade do Pulo Duplo, além de feedback visual (partículas) e sonoro.

## 🎮 Controles
| Ação | Teclas |
| :--- | :--- |
| Mover para Esquerda / Direita | `A` / `D` ou `Setas ← / →` |
| Correr (Sprint) | `Shift` (segurar enquanto anda) |
| Pular / Pulo Duplo | `W`, `Seta ↑` ou `Espaço` (2x no ar) |
| Subir / Descer Escadas | `W` / `S` ou `Setas ↑ / ↓` (sobre a escada) |

## 📂 Estrutura do Projeto Unity
```text
Assets/
├── Audio/          # Trilha sonora e efeitos sonoros (SFX)
├── Prefabs/        # Prefabs reutilizáveis (Inimigos, Células, Plataformas)
├── Scenes/         # Phase1.unity, Phase2.unity, Phase3.unity
├── Scripts/        # Códigos-fonte em C#
│   ├── PlayerController.cs
│   ├── EnemyPatrol.cs
│   ├── Collectible.cs
│   ├── Hazard.cs
│   ├── LevelExit.cs
│   └── GameManager.cs
└── Sprites/        # Sprites do personagem, tilesets e elementos de HUD
