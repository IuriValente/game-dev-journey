# Projeto de Jogo — Guia Geral

> Primeiro projeto de jogo do dono. Explique tudo de forma simples. Perguntas: curtas, diretas, uma de cada vez quando possível.

## Status atual
- Fase: **0 — Preparação** (aguardando a ideia do jogo)
- Engine: **não escolhida** (será avaliada depois da ideia — ver `docs/02-engine.md`)

## Modelo de desenvolvimento
**Ágil iterativo com MVP** (ciclos curtos, estilo Scrum simplificado):
1. Ideia → 2. Requisitos → 3. Escolha da engine → 4. Protótipo jogável mínimo (MVP)
5. Ciclos ("sprints") de 1 semana: planejar → construir → testar → jogar → ajustar.

Cada ciclo termina com algo **jogável** e testado. Nada de passar semanas sem testar.

## Equipe (agentes em `.claude/agents/`)
| Agente | Papel |
|---|---|
| `requisitos` | Analista de requisitos: transforma a ideia em requisitos claros, requisitos de sistema (PC mínimo/recomendado, plataformas) e critérios de aceite |
| `frontend` | Tudo que o jogador vê e toca: telas, HUD, menus, controles, animações, áudio |
| `backend` | Lógica e dados: regras do jogo, salvamento, servidor/online (se houver), segurança |
| `qa-testes` | Testes automatizados, testes de produção (build, desempenho, regressão) e relatório de bugs |

Fluxo: `requisitos` define → `frontend`/`backend` constroem → `qa-testes` valida → dono joga e aprova.

## Documentos (`docs/`)
- `diario.md` — **diário de desenvolvimento**: toda mudança é registrada aqui (data, o que, por quê, como testar)
- `00-ideia.md` — a ideia do jogo, nas palavras do dono
- `01-requisitos.md` — requisitos funcionais, não funcionais e de sistema
- `02-engine.md` — avaliação e escolha da engine gráfica
- `03-roadmap.md` — fases e ciclos
- `decisoes.md` — registro de decisões importantes (o quê, por quê, quando)

## Regras do projeto
- Nunca fazer `git commit`/`git push` sem ordem explícita do dono.
- Nunca colocar senhas, chaves ou tokens no código.
- Antes de instalar pacotes/plugins: verificar se são oficiais, mantidos e com licença compatível (avisar se GPL/AGPL).
- Se houver online/servidor: nunca confiar no cliente (validar tudo no servidor), anti-cheat básico, LGPD (coletar o mínimo de dados).
- Toda funcionalidade nova precisa de pelo menos um teste ou um roteiro de teste manual.
- **Documentar tudo:** toda tarefa concluída (por qualquer agente) ganha uma entrada em `docs/diario.md`, em linguagem simples.
- Registrar decisões importantes em `docs/decisoes.md`.
- Manter `docs/03-roadmap.md` e o "Status atual" deste arquivo atualizados.
