# Diário de Desenvolvimento

Registro de tudo o que é feito no jogo, do mais recente para o mais antigo.
Cada entrada segue o modelo abaixo.

```
## AAAA-MM-DD — Título curto
- **Quem:** (dono / requisitos / frontend / backend / qa-testes)
- **O que foi feito:** ...
- **Por quê:** ...
- **Arquivos alterados:** ...
- **Como testar:** passo a passo simples
- **Pendências / próximos passos:** ...
```

---

## 2026-12-20 — Projeto no GitHub
- **Quem:** Claude (coordenação)
- **O que foi feito:** criado o repositório público `IuriValente/game-dev-journey`, com README, `.gitignore` (bloqueia segredos como `.env`) e o projeto ligado ao GitHub.
- **Por quê:** mostrar o processo completo de criação do jogo no perfil do GitHub, como nos outros projetos.
- **Arquivos alterados:** `README.md`, `.gitignore`, `docs/diario.md`
- **Como testar:** abrir https://github.com/IuriValente/game-dev-journey e conferir se os arquivos aparecem.
- **Pendências / próximos passos:** primeiro envio (commit + push) feito pelo dono; adicionar o projeto no README do perfil.

## 2026-12-20 — Preparação do ambiente
- **Quem:** Claude (coordenação)
- **O que foi feito:** criada a estrutura do projeto: guia geral (`CLAUDE.md`), 4 agentes (`requisitos`, `frontend`, `backend`, `qa-testes`) em `.claude/agents/` e os documentos base em `docs/`.
- **Por quê:** organizar o trabalho antes de começar, com cada área tendo um responsável.
- **Arquivos alterados:** `CLAUDE.md`, `.claude/agents/*.md`, `docs/*.md`
- **Como testar:** abrir os arquivos e conferir se os papéis fazem sentido.
- **Pendências / próximos passos:** o dono descrever a ideia do jogo → requisitos → avaliação de engine.
