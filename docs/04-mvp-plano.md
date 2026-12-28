# Plano do MVP (Fase 4)

> **Objetivo:** transformar o protótipo aprovado num **jogo de verdade, pequeno e bem acabado**: abrir o jogo → menu → escolher a fase → briefing → voar a emergência → pousar (ou destruir tudo) → ver a nota → as estrelas ficam salvas.
>
> Começo: 2026-12-20 · Branch: `mvp/sprint-1` · Duração planejada: **4 sprints de 1 semana**.

---

## 1. O que o MVP entrega (resumo)

| Área | Entrega | Requisitos |
|---|---|---|
| ✈️ Avião | **1 avião original** com ficha própria, modelo em voxel caprichado, peças que soltam e cabine | RF-13 a RF-17, RF-47 |
| 🗺️ Cenário | **1 aeroporto** com pista sinalizada, pista de taxiamento, hangares, torre, árvores e terreno com variação | RF-33, RF-35 |
| 🚨 Fases | **Fase 1 – Falha de motor** e **Fase 2 – Bird strike** | RF-01 a RF-03, RF-12 |
| 🎮 Controles | Teclado/mouse e DualShock 4, com zona morta e troca de dispositivo na hora | RF-20, 21, 23, 24 |
| 🎥 Câmeras | Externa + cabine (já feita), com cabine danificada | RF-28 a RF-30 |
| 🏆 Pontuação | 10.000 pontos, penalidades e estrelas, com valores ajustáveis sem mexer no código | RF-37 a RF-45 |
| 💥 Destruição | Peças soltando, detritos, fogo, fumaça e explosão (já feito), mais fumaça no motor atingido | RF-47 a RF-55 |
| 🌅 Visual | Céu, sol, sombras suaves, névoa, pós-processamento e **3 níveis de qualidade** | RF-61, RNF-01 |
| 🔊 Áudio | Motor, vento, alarmes de estol e falha, toque no chão, impacto e explosão | RF-63 |
| 🖥️ Telas | Menu principal, seleção de fase, briefing, pausa, resultado e configurações | RF-11, RF-56 a RF-62 |
| 💾 Salvamento | Melhor nota e estrelas por fase, e configurações, salvos de forma segura | RF-60, RNF-11 |
| 📦 Produção | **Build Windows** (.exe) testada fora da Unity, medição de FPS e lista de licenças | RNF-01, 05, 09 |

---

## 2. Padrão de qualidade ("altíssimo nível")

Valem para **toda** tarefa de todos os agentes:

1. **Compila com 0 erros e 0 avisos** (checado fora da Unity, com o compilador da própria Unity).
2. **Lógica pura testada**: regras de fase, pontuação, salvamento e física têm testes EditMode. Meta: **toda regra de pontuação e de fase coberta**.
3. **Dados fora do código**: avião, fases e pontuação ficam em **arquivos de configuração** (*ScriptableObjects*) e se ajustam sem programar.
4. **Orçamento de desempenho**: **60 FPS mínimos** em 1080p no seu notebook (RTX 3050), no nível "Alto". Nada de busca de objetos a cada quadro e limite de detritos respeitado.
5. **Originalidade e licenças**: nenhum nome, logo ou desenho de marca real. Todo som, fonte ou asset de fora entra com licença registrada em `docs/licencas.md`.
6. **Jogável ao fim de cada sprint**: cada sprint termina com você jogando, GIF de destaque e PR no GitHub.
7. **Documentado**: diário, decisões e roadmap atualizados em linguagem simples.

---

## 3. Arquitetura (como o código vai se organizar)

Hoje a cena é montada por um script de teste. No MVP o jogo passa a ter estrutura de produção:

```
Cenas:   Boot ──► MenuPrincipal ──► Aeroporto (fase carregada por dados)
                       ▲                     │
                       └──── Resultado ◄─────┘

Dados (ScriptableObjects, em Assets/Data/):
  AircraftDefinition   → peso, sustentação, potência, velocidades, estol
  MissionDefinition    → avião, posição inicial, falha (tipo + momento), briefing
  ScoringConfig        → penalidades e faixas de estrelas

Lógica pura (Aviao.Core, testável sem abrir o jogo):
  GameFlow (máquina de estados: Menu → Briefing → Voando → Pausado → Resultado)
  FailureScheduler (quando e qual falha acontece)
  SaveData + SaveService (JSON com verificação contra arquivo corrompido)
  ScoreSystem (já existe)
```

---

## 4. Sprints

### Sprint 1 — Fundação + avião original (esta semana)
| Tarefa | Agente |
|---|---|
| Ficha do **1º avião original**: nome, proporções, cores e diferenças em relação ao avião real | `referencias-avioes` |
| **Modelo em voxel** do avião novo (mais detalhado que o do protótipo), com partes destrutíveis | `voxel-art` |
| **Arquitetura de dados**: AircraftDefinition, MissionDefinition, ScoringConfig, GameFlow, mais testes | `backend` |
| Cabine adaptada ao avião novo, com **vidro no para-brisa** e números nos relógios | `interiores-cabine` |
| Correção do texto "Penalidades" duplicado no HUD | `frontend` |
| Revisão, compilação e testes | `qa-testes` |

**Pronto quando:** você voa o avião novo na fase de teste, tudo vem dos arquivos de dados e os testes passam.

### Sprint 2 — Mundo, luz e som
- Aeroporto completo: pista com marcações e luzes, taxiway, hangares, torre, cidade ao redor, árvores e relevo (`voxel-art`).
- Céu, sol, névoa, pós-processamento e **3 níveis de qualidade** (`iluminacao`).
- Sons: motor (muda com a potência), vento (muda com a velocidade), estol, falha, toque, impacto e explosão (`frontend`).

**Pronto quando:** você ache bonito, mantém 60 FPS e o avião "soa" vivo.

### Sprint 3 — Fases, telas e salvamento
- Fase 1 **Falha de motor** e Fase 2 **Bird strike** (bando de pássaros, impacto, motor fumegando) (`backend` + `iluminacao`).
- Menu principal, seleção de fase com estrelas, briefing, pausa, resultado e configurações (`frontend`).
- Salvamento seguro das estrelas e configurações (`backend`).

**Pronto quando:** dá para jogar do menu até o fim das 2 fases e as estrelas continuam lá depois de fechar o jogo.

### Sprint 4 — Polimento e produção
- Cabine danificada (vidro trincado, fumaça, luzes) e câmera de destruição (`interiores-cabine`, `frontend`).
- **Build Windows** testada fora da Unity: FPS, memória, tempo de carregamento e regressão completa (`qa-testes`).
- Lista de licenças, README com GIFs e release **v0.2.0-mvp** no GitHub.

**Pronto quando:** você joga pelo `.exe` com o controle e aprova o MVP.

---

## 5. Riscos do MVP
| Risco | O que fazer |
|---|---|
| Cenário detalhado derrubar o FPS | Medir a cada sprint; usar LOD (menos detalhe de longe) e juntar malhas |
| Física do avião novo ficar diferente | Valores em AircraftDefinition; você testa e ajusta |
| Sons com licença errada | Preferir sons **gerados por código** ou CC0 (domínio público), registrados em `docs/licencas.md` |
| Escopo crescer | Tudo que não estiver aqui vai para depois do MVP |
