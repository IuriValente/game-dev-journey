# Projeto de Jogo — Guia Geral

> Primeiro projeto de jogo do dono. Explique tudo de forma simples. Perguntas: curtas, diretas, uma de cada vez quando possível.

## Status atual
- Fase: **4 — MVP, Sprint 1** (plano em `docs/04-mvp-plano.md`; branch `mvp/sprint-1`; cena atual `Assets/Scenes/Prototipo.unity`)
- Conferir compilação com a Unity aberta: `python tools/compile_check.py` (tem que dar 0 erros e 0 avisos)
- Jogo (ideia: jogo 3D de avião: pousos de emergência, destruição realista, voxel art com iluminação realista, PC)
- Engine: **Unity 6** (C#), escolhida em 2026-12-20 (ver `docs/02-engine.md`)

## Convenções Unity
- Código C# em `Assets/Scripts/` (pastas por área: `Flight/`, `Damage/`, `Scoring/`, `Input/`, `UI/`, `Camera/`).
- Lógica de jogo (pontuação, falhas, dano) em classes C# puras, sem depender de MonoBehaviour quando possível, para testar sem abrir o jogo.
- Testes com Unity Test Framework: `Assets/Tests/EditMode/` (lógica) e `Assets/Tests/PlayMode/` (cenas).
- Entrada com o **Input System** (novo), para suportar o DualShock 4 nativamente.
- Asset Serialization em **Force Text** e `.meta` versionados, para os agentes conseguirem ler as cenas.
- Modelos de voxel feitos em MagicaVoxel (`.vox`), guardados em `Assets/Art/Voxels/`.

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
| `voxel-art` | **Arte:** modelos em voxel (aviões, prédios, cenário), guia de estilo e partes para a destruição |
| `referencias-avioes` | **Arte:** pesquisa aviões reais e cria fichas de aviões originais, com nomes próprios e diferenças visuais, para evitar problemas de marca e copyright |
| `iluminacao` | **Arte:** luz, céu, clima, pós-processamento, fogo e fumaça, e níveis de qualidade gráfica |
| `interiores-cabine` | **Arte:** cabine em primeira pessoa, com painel, instrumentos legíveis, alertas e cabine danificada |
| `tech-lead` | **Sênior:** revisa todo código antes de ir para o dono (bugs, desempenho, arquitetura) |
| `fisica-voo` | **Sênior:** modelo de voo realista, calibrado com dados reais (manual/POH) e testes "manual × jogo" |
| `audio` | **Pleno:** sons do jogo, só gratuitos e CC0, com licença conferida |
| `dev-junior` | **Júnior:** tarefas simples e repetitivas (textos, documentação, ajustes seguindo exemplo) |

Fluxo: `requisitos` define → `referencias-avioes` cria a ficha do avião → `fisica-voo` calibra o voo → `voxel-art`/`interiores-cabine`/`iluminacao`/`audio` fazem arte e som → `frontend`/`backend` constroem → `tech-lead` revisa → `qa-testes` valida → dono joga e aprova.
**Níveis:** cada agente usa um modelo de IA conforme a dificuldade da tarefa. **Sênior** (Opus) cuida de arquitetura, física e revisão; **pleno** (Sonnet) implementa no dia a dia (backend, frontend, arte, QA, requisitos, áudio); **júnior** (Haiku) faz tarefas simples, mais rápidas e baratas.


Arte fica documentada em `docs/arte/`.

## Skills e plugins
- `find-skills` só pode ser acionado manualmente pelo dono (nunca automaticamente).
- Proibido rodar `npx skills add -g -y` ou instalar skills/plugins de terceiros sem revisão manual prévia do dono.
- Tarefas de Unity 6: priorizar o plugin oficial da Unity (`unity@unity-agent-plugin`) e a skill `using-unity`.
- Não acionar os agentes de `.claude/agents/` em paralelo sem necessidade; nas fases iniciais, no máximo 1 ou 2 por vez.
- Proibido `git add`, `git commit` e `git push` automáticos.
- Builds jogáveis ficam fora do Git; publicar via GitHub Releases (ex.: `v0.1.0-mvp`).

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
- Capturas de tela: só quando houver mudança visual/de UI ou bug de câmera; máximo de 1–2 prints por tarefa (apenas da câmera/aba Game da Unity, nunca do desktop inteiro). Salvar somente em `Temp/claude-shots/` (fora de `Assets/` e do Git) e apagar ao concluir a verificação.
- **Documentar tudo:** toda tarefa concluída (por qualquer agente) ganha uma entrada em `docs/diario.md`, em linguagem simples.
- Registrar decisões importantes em `docs/decisoes.md`.
- Manter `docs/03-roadmap.md` e o "Status atual" deste arquivo atualizados.
