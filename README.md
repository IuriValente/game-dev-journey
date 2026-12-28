# Pouso de Emergência — jogo 3D em voxel, feito na Unity 6

> 🚧 **Em desenvolvimento** (MVP, Sprint 1). O motor falha, você plana e decide onde pousar.
> Acompanhe pelo [diário de desenvolvimento](docs/diario.md).

Projeto pessoal de **Iuri Valente**, estudante de Ciência da Computação (UNAMA, Belém-PA): um jogo do zero à produção, feito com **agentes de IA** e com **testes automatizados** desde o começo.

*Emergency-landing flight game built in Unity 6 with a team of AI agents that I direct, with automated EditMode tests for flight physics, scoring and game rules.*

![Antes (v1) e agora](docs/midia/v2/antes-depois.png)

## O que há no jogo

### 5 fases com meta de pontos

Cada fase pede uma nota mínima para liberar a próxima.

![Tela de escolha de fase](docs/midia/v2/menu-fases.png)

| Estol, parafuso e queda | Estol visto da cabine |
|---|---|
| ![Parafuso e queda](docs/midia/v2/estol-parafuso-queda.gif) | ![Estol na cabine](docs/midia/v2/estol-cabine.gif) |

| Pouso com o Alvorada A-160 | Pouso com o Carcará X-9 |
|---|---|
| ![Pouso do Alvorada](docs/midia/v2/pouso-alvorada.gif) | ![Pouso do Carcará](docs/midia/v2/pouso-carcara.gif) |

| Alvorada em estol e parafuso | Pouso do Carcará pela cabine |
|---|---|
| ![Alvorada em parafuso](docs/midia/v2/estol-alvorada.gif) | ![Carcará pousando, vista da cabine](docs/midia/v2/pouso-carcara-cabine.gif) |

| Mergulho sem recuperação | |
|---|---|
| ![Queda do Carcará](docs/midia/v2/queda-carcara.gif) | |

| Cabine do Carcará | Resultado do pouso |
|---|---|
| ![Cabine do Carcará](docs/midia/v2/cabine-carcara.png) | ![Tela de pouso seguro](docs/midia/v2/tela-pouso-seguro.png) |

### Novidades desde a v1

- Três aviões originais, cada um com voo próprio: Alvorada A-160, Guarani G-180 e Carcará X-9
- Estol com queda de asa e parafuso, com procedimento de recuperação
- Vento, flaps e freio aéreo
- 5 fases, progresso salvo e voo livre
- Menus de pausa, controles e opções
- Cabines com instrumentos e um cachorro de enfeite
- Cenário novo: céu, plantações, montanhas, casas e árvores

<details>
<summary>Como era a v1</summary>

| Pouso externo | Pouso na cabine |
|---|---|
| ![v1 externo](docs/midia/pouso-externo.gif) | ![v1 cabine](docs/midia/pouso-cabine.gif) |

| Batida em prédio | Queda em parafuso |
|---|---|
| ![v1 batida](docs/midia/batida-predio.gif) | ![v1 queda](docs/midia/queda-parafuso.gif) |

</details>

## Qualidade e testes

- **Testes automatizados** (Unity Test Framework, EditMode) para aerodinâmica, estol e parafuso, pontuação, fases, salvamento e regras de toque: 172 de 172 passando em 22/12/2026. Código em [Assets/Tests/EditMode](Assets/Tests/EditMode).
- **Simulação de voo nos testes:** os aviões "voam" sem abrir o jogo, e o resultado é comparado com as [fichas de desempenho](docs/fisica-voo.md).
- **Lógica separada da Unity:** pontuação, falhas e dano ficam em classes C# puras, fáceis de testar.
- **Testes jogando:** problemas achados no controle (DualShock 4) viram correções registradas no [diário](docs/diario.md).

## Como trabalho com os agentes de IA

Uso o [Claude Code](https://claude.com/claude-code) com agentes em [`.claude/agents/`](.claude/agents), cada um com um papel:

| Papel | Agentes |
|---|---|
| Definição | `requisitos`, `referencias-avioes` |
| Arte e som | `voxel-art`, `interiores-cabine`, `iluminacao`, `audio` |
| Código | `frontend`, `backend`, `fisica-voo`, `dev-junior` |
| Qualidade | `tech-lead` (revisão), `qa-testes` (testes) |

Fluxo: **requisitos → arte → física → código → revisão → testes → eu jogo e aprovo.** O modelo de IA de cada agente muda conforme a dificuldade da tarefa (Opus, Sonnet ou Haiku).

## Documentação

| Documento | Conteúdo |
|---|---|
| [diario.md](docs/diario.md) | O que foi feito, por quê e como testar |
| [00-ideia.md](docs/00-ideia.md) | A ideia do jogo |
| [01-requisitos.md](docs/01-requisitos.md) | Requisitos e requisitos de sistema |
| [02-engine.md](docs/02-engine.md) | Escolha da engine |
| [03-roadmap.md](docs/03-roadmap.md) | Roadmap |
| [decisoes.md](docs/decisoes.md) | Registro de decisões |

## Ambiente de teste

Dell G15, Windows 11, i5-13450HX, RTX 3050 6 GB, 16 GB RAM, 1920x1080, teclado e DualShock 4.

## Contato

[LinkedIn](https://www.linkedin.com/in/iuri-valente-212x/) · [GitHub](https://github.com/IuriValente)
