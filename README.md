# Meu Primeiro Jogo — do zero à produção

> 🚧 **Em desenvolvimento.** Jogo 3D de pousos de emergência em voxel art, feito na **Unity 6**. Acompanhe pelo [diário de desenvolvimento](docs/diario.md).

Projeto pessoal de **Iuri Valente**, estudante de Ciência da Computação (UNAMA, Belém-PA), para criar um jogo do início ao fim, **documentando cada etapa** e aplicando **testes de produção** desde o primeiro protótipo. É meu primeiro jogo, e o foco é mostrar o processo completo: requisitos, escolha da engine, desenvolvimento e QA.

*Personal project: building my first game from scratch with an AI-assisted team of agents (requirements, front-end, back-end and QA), documenting every step and running production tests from the first prototype. Written in Portuguese.*

## Como o projeto é organizado

Trabalho com uma equipe de agentes de IA ([Claude Code](https://claude.com/claude-code)), cada um com um papel definido em `.claude/agents/`:

| Agente | Papel |
|---|---|
| `requisitos` | Transforma a ideia em requisitos funcionais, não funcionais e de sistema (hardware mínimo/recomendado), com critérios de aceite |
| `frontend` | Tudo que o jogador vê, ouve e controla: telas, HUD, menus, animações, áudio e controles |
| `backend` | Regras do jogo, salvamento e, se houver, servidor online com segurança |
| `qa-testes` | Testes automatizados, testes da build de produção, desempenho (FPS, memória, carregamento) e bug reports |
| `voxel-art` | **Arte:** modelos em voxel (aviões, prédios, cenário), guia de estilo e partes para a destruição |
| `referencias-avioes` | **Arte:** pesquisa aviões reais e cria fichas de aviões originais, com nomes próprios e diferenças visuais, para evitar problemas de marca e copyright |
| `iluminacao` | **Arte:** luz, céu, clima, pós-processamento, fogo e fumaça, e níveis de qualidade gráfica |
| `interiores-cabine` | **Arte:** cabine em primeira pessoa, com painel, instrumentos legíveis, alertas e cabine danificada |
| `tech-lead` | **Sênior:** revisa todo código antes de ir para o dono (bugs, desempenho, arquitetura) |
| `fisica-voo` | **Sênior:** modelo de voo realista, calibrado com dados reais (manual/POH) e testes "manual × jogo" |
| `audio` | **Pleno:** sons do jogo, só gratuitos e CC0, com licença conferida |
| `dev-junior` | **Júnior:** tarefas simples e repetitivas (textos, documentação, ajustes seguindo exemplo) |

Fluxo: **requisitos define → arte cria aviões e cenários originais → física calibra o voo com dados reais → front/back constroem → tech lead revisa → QA valida → eu jogo e aprovo.**
**Níveis:** cada agente usa um modelo de IA conforme a dificuldade da tarefa. **Sênior** (Opus) cuida de arquitetura, física e revisão; **pleno** (Sonnet) implementa no dia a dia (backend, frontend, arte, QA, requisitos, áudio); **júnior** (Haiku) faz tarefas simples, mais rápidas e baratas.


## Modelo de desenvolvimento

**Ágil iterativo com MVP**: primeiro a menor versão jogável, depois ciclos de 1 semana (planejar → construir → testar → jogar → ajustar). Todo ciclo termina com algo jogável e testado.

## Etapas

| Fase | Objetivo | Status |
|---|---|---|
| 0 | Preparação do ambiente e da equipe de agentes | ✅ |
| 1 | Ideia do jogo | ⏳ |
| 2 | Requisitos | — |
| 3 | Escolha da engine gráfica | — |
| 4 | Protótipo jogável (MVP) | — |
| 5+ | Ciclos semanais de desenvolvimento e testes | — |
| Final | Build de produção, testes finais e publicação | — |

## Documentação

| Documento | Conteúdo |
|---|---|
| [docs/diario.md](docs/diario.md) | Diário de desenvolvimento: o que foi feito, por quê e como testar |
| [docs/00-ideia.md](docs/00-ideia.md) | A ideia do jogo |
| [docs/01-requisitos.md](docs/01-requisitos.md) | Requisitos e requisitos de sistema |
| [docs/02-engine.md](docs/02-engine.md) | Avaliação e escolha da engine |
| [docs/03-roadmap.md](docs/03-roadmap.md) | Roadmap |
| [docs/decisoes.md](docs/decisoes.md) | Registro de decisões |

## Ambiente de teste

Mesmo ambiente do meu [game-qa-portfolio](https://github.com/IuriValente/game-qa-portfolio): Dell G15, Windows 11, i5-13450HX, RTX 3050 6 GB, 16 GB RAM, 1920x1080.

## Contato

[LinkedIn](https://www.linkedin.com/in/iuri-valente-212x/) · [GitHub](https://github.com/IuriValente)
