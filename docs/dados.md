# Como mudar os valores do avião e das fases

Os números do jogo ficam em **arquivos de dados** (ScriptableObjects) na pasta `Assets/Data/`. Você muda no Inspector, aperta Play e vê o resultado, sem programar.

## Passo a passo (primeira vez)
1. Abra o projeto na Unity e espere compilar.
2. Menu **Aviao → Criar dados padrao**. Criam-se 3 arquivos em `Assets/Data/`: `Aviao`, `Missao_FalhaMotor` e `Pontuacao` (se já existirem, nada é sobrescrito).
3. Abra a cena `Prototipo`. Clique no objeto do avião (o que tem `AircraftController`) e arraste o arquivo `Aviao` para o campo **Definition**.
4. Clique no objeto que tem `MissionManager` e arraste `Missao_FalhaMotor` para **Mission** e `Pontuacao` para **Scoring**.
5. Salve a cena (Ctrl+S) e aperte Play. O jogo deve se comportar igual a antes.

Se você **não** ligar nada, o jogo usa os valores padrão (iguais aos do protótipo). Então nada quebra.

## O que cada arquivo controla
| Arquivo | O que muda nele |
|---|---|
| `Aviao` (AircraftDefinition) | nome, massa, área da asa, sustentação, estol, arrasto, motor, comandos, estabilidade, freio, velocidades de referência (aproximação, melhor planeio) |
| `Missao_FalhaMotor` (MissionDefinition) | id, nome, briefing, avião da fase, posição/ângulo/velocidade inicial, **falha** (tipo e momento), pista, tolerâncias de pouso |
| `Pontuacao` (ScoringConfig) | nota inicial, cada penalidade, faixas de estrelas |

## Exemplos
- **Falha mais cedo:** em `Missao_FalhaMotor`, `Failure → Seconds` = 5.
- **Falha logo no início:** `Failure → Timing` = AtStart.
- **Fase sem falha:** `Failure → Type` = None.
- **Pouso mais exigente:** em `Landing`, diminua `Hard Landing Sink`.
- **3 estrelas mais difíceis:** em `Pontuacao`, `Three Stars` = 9500.

## Campos "preparados" do avião
O arquivo do avião já tem campos para os dados reais do Guarani (corda, alongamento, Oswald, V-speeds). Flaps, efeito solo e hélice em molinete já valem no voo. A lista `flaps` nasce vazia (avião sem flaps); os três aviões do jogo já a preenchem em `AircraftCatalog.cs`.

## Salvamento
O jogo grava `save.json` em `Application.persistentDataPath` (no Windows: `%USERPROFILE%\AppData\LocalLow\<empresa>\<jogo>\`). Junto ficam `save.json.bak` (cópia de segurança). Para zerar o progresso, apague esses arquivos com o jogo fechado.
