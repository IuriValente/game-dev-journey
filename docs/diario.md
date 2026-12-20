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

## 2026-12-20 — Cabine aprovada pelo dono
- **Quem:** dono (testou)
- **O que foi feito:** o dono testou a cabine em voxel (C / R3) e aprovou ("ficou muito bom"). A visão ficou livre pelo para-brisa, os 4 relógios e o horizonte artificial funcionaram, e a luz de falha de motor pisca. Compilação conferida fora da Unity: sem erros. Console sem erros.
- **Por quê:** validar a primeira pessoa antes do MVP.
- **Arquivos alterados:** `docs/diario.md`
- **Como testar:** Play → C / R3.
- **Pendências / próximos passos:** vidro do para-brisa, números nos relógios, cabine danificada e luz do painel à noite ficam para o MVP.

## 2026-12-20 — Cabine em voxel com painel e instrumentos
- **Quem:** Claude (interiores-cabine), a pedido do dono
- **O que foi feito:** a câmera de cabine (tecla **C** / **R3**) agora mostra uma cabine de verdade, feita de voxels pequenos (0,04 m): painel escuro embaixo com borda, para-brisa grande com uma coluna central fina, teto e paredes laterais, janelas abertas para enxergar o céu e o horizonte. O painel tem **velocímetro, horizonte artificial, altímetro, variômetro, barra de potência** e **4 luzes** (trem baixado = verde, falha de motor = vermelha piscando, estol = âmbar, dano = laranja). O **manche**, a **manete de potência** e a **alavanca do trem** se mexem com os comandos. Por dentro, a fuselagem e o motor ficam invisíveis (só fazem sombra), e a asa não tapa mais a visão da frente.
- **Por quê:** o dono testou a cabine simples e viu só uma "laje" cinza (a asa) e o bloco do motor, sem painel.
- **Arquivos alterados:** `Assets/Scripts/Cockpit/CockpitBuilder.cs` (novo), `Assets/Scripts/Cockpit/CockpitInstruments.cs` (novo), `Assets/Scripts/Camera/ChaseCamera.cs`, `docs/arte/cabines.md` (novo)
- **Como testar:** Play → apertar **C** (ou R3). Conferir: painel ocupando uns 30% da tela embaixo; horizonte um pouco acima do meio em voo nivelado; ponteiros mexendo ao acelerar/subir/descer; horizonte artificial inclinando ao rolar (A/D); manche mexendo; apertar o botão do trem e ver a luz verde apagar e a alavanca subir; provocar a falha de motor e ver a luz vermelha piscar. Apertar **C** de novo volta para fora com o avião inteiro visível.
- **Pendências / próximos passos:** o dono avalia o olho (altura/posição); vidro do para-brisa, cabine danificada (vidro trincado, fumaça), luz do painel à noite e números impressos nos relógios. Código novo ainda não compilado em batch (Unity aberta): conferir o Console por erros.

## 2026-12-20 — Câmera de cabine (versão simples)
- **Quem:** Claude (frontend), a pedido do dono
- **O que foi feito:** a câmera agora tem 2 modos, trocados com **C** (teclado) ou **R3** (controle): **externa** (atrás do avião) e **cabine** (olho do piloto, preso ao avião e inclinando junto com ele). Se o avião explode, a câmera volta sozinha para a externa para mostrar a destruição. Ainda não tem painel nem instrumentos: os dados continuam no HUD.
- **Por quê:** o dono quis sentir o pouso de dentro do avião antes da cabine completa do MVP.
- **Arquivos alterados:** `Assets/Scripts/Camera/ChaseCamera.cs`, `docs/diario.md`
- **Como testar:** Play → apertar C ou R3 → a visão vai para a cabine, com o nariz à frente. Apertar de novo → volta para fora. Bater o avião estando na cabine → a câmera volta para fora.
- **Pendências / próximos passos:** a cabine completa (painel em voxel, ponteiros, alertas, vidro trincado) fica com o agente `interiores-cabine` no MVP. Ajustar a posição do olho se o dono achar alta ou baixa.
- **Atualização (1º teste do dono: "não dá para ver nada"):** a câmera ficava dentro da fuselagem, olhando as paredes e o para-brisa de voxel sólido. Correção: na cabine, a fuselagem fica invisível (continua fazendo sombra), e o olho do piloto é calculado pelo tamanho real da fuselagem (perto do teto, atrás do nariz). Também foram silenciados os avisos "Deleting invalid font reference" da fonte das estrelas.

## 2026-12-20 — Teste rápido: resultado do primeiro voo e correções
- **Quem:** dono (testou) + Claude (correções)
- **O que foi feito:** o dono jogou o protótipo. Resultados dos 3 riscos:
  - ✅ **Controle PS4 via Bluetooth** funcionou sem programa extra (aparece como "Wireless Controller").
  - ✅ **FPS:** 116-119 de média (mínimo 51-60) dentro do editor, no Dell G15. A meta era 60.
  - ✅ **Destruição:** as partes (motor, asas, cauda, fuselagem, trem) se soltaram, com detritos e "MISSÃO FALHOU". Pouso completo também funcionou (10.000 pontos, 3 estrelas).
  - Correções:
    1. A explosão aparecia como quadrados marrons gigantes cobrindo a tela. Agora usa partículas redondas e suaves, com fogo brilhante e fumaça preta separados.
    2. A tela de falha mostrava "Nenhuma. Voo perfeito!". Agora mostra o motivo da falha.
    3. Erro vermelho no Console ("Exceeded budget... InputSystem"): o controle via Bluetooth manda muitos eventos. O limite foi aumentado.
- **Por quê:** fechar o teste rápido com os 3 riscos provados.
- **Arquivos alterados:** `Assets/Scripts/Damage/DamageSystem.cs`, `Assets/Scripts/UI/Hud.cs`, `Assets/Scripts/Input/FlightInput.cs`, `docs/diario.md`
- **Como testar:** Play → bater o avião → a explosão deve ter fogo e fumaça arredondados, sem quadrados, e a tela deve mostrar o motivo. O Console não deve mostrar o erro vermelho.
- **Pendências / próximos passos:** confirmar as correções no editor; fechar a fase 3.5 e planejar o MVP.
- **Atualização:** o dono testou as penalidades (manobra brusca, pouso muito forte, danos, saída pela lateral → 5.975 pontos, 1 estrela) e **aprovou o teste rápido**. Corrigido também o aviso UAL0013 do Console (campos estáticos no DamageSystem). **Fase 3.5 concluída.**

## 2026-12-20 — Teste rápido: projeto Unity montado e testado
- **Quem:** Claude (coordenação) + voxel-art + backend + frontend
- **O que foi feito:** criado o projeto Unity 6 (6000.7.1f1) com URP, Input System e Test Framework. Os três agentes escreveram o protótipo: avião voxel original que se quebra em partes, física de voo, falha de motor depois de 10 s, pontuação e estrelas, controles de teclado e PS4, câmera e HUD com FPS. A cena `Assets/Scenes/Prototipo.unity` é gerada por código. A altitude inicial subiu de 150 m para 250 m, porque a 150 m o avião não alcançava a pista planando. O projeto foi movido para `D:\Projetos\game-dev-journey`, porque o caminho antigo era longo demais para a Unity no Windows.
- **Por quê:** provar os 3 riscos (destruição voxel, controle PS4, FPS) antes de produzir de verdade.
- **Arquivos alterados:** `Assets/`, `Packages/`, `ProjectSettings/`, `docs/prototipo/spec-teste-rapido.md`, `docs/diario.md`
- **Como testar:** abrir o projeto no Unity Hub, abrir a cena `Prototipo` e apertar Play. Verificado: compila sem erros e os **20 testes automáticos passaram** (pontuação, estrelas, sustentação e estol). Ainda não foi testado jogando.
- **Pendências / próximos passos:** o dono joga com o controle de PS4, mede o FPS e conta como ficou a sensação de voo e a destruição.

## 2026-12-20 — Backend do teste rapido (fisica, nota, dano, missao)
- **Quem:** backend
- **O que foi feito:** criados `AeroMath`, `ScoreSystem`, `PenaltyType`, `PenaltyRecord` (pasta `Core`, assembly `Aviao.Core`), `AircraftController` (fisica do aviao leve), `DamageSystem` (partes que se soltam e explosao), `MissionManager` (falha de motor aos 10 s, pouso, pista, manobras bruscas) e testes NUnit.
- **Por que:** a logica fica separada da tela para poder ser testada sem abrir a cena; a nota comeca em 10.000 e so diminui.
- **Arquivos alterados:** `Assets/Scripts/Core/*`, `Assets/Scripts/Flight/AircraftController.cs`, `Assets/Scripts/Damage/DamageSystem.cs`, `Assets/Scripts/Gameplay/MissionManager.cs`, `Assets/Tests/EditMode/*`
- **Como testar:** Unity > Window > General > Test Runner > EditMode > Run All. Para voar, montar a cena pelo menu `Aviao/Montar cena do prototipo` e dar Play.
- **Pendencias / proximos passos:** nada foi compilado/rodado ainda (codigo escrito sem abrir a Unity). Os numeros de fisica (planeio, estabilidade) precisam de ajuste fino voando de verdade; a distancia da aproximacao (2.000 m ate a pista a 150 m de altura) e justa para um planeio 9:1.


## 2026-12-20 — Frontend do protótipo (controles, câmera, HUD e montador de cena)
- **Quem:** frontend
- **O que foi feito:** criados `FlightInput` (teclado + controle, ações em código, zona morta 0,15, detecta troca de dispositivo), `ChaseCamera` (segue o avião ou destroços, sem atravessar o chão), `Hud` (velocidade, altitude, potência, trem, alerta de motor, pontos, FPS média/mínimo, tela final com estrelas e penalidades) e `PrototypeSceneBuilder` (monta URP, cena, pista, prédios, avião, câmera e HUD).
- **Por quê:** parte visual/interativa da spec do teste rápido.
- **Arquivos alterados:** `Assets/Scripts/Input/FlightInput.cs`, `Assets/Scripts/Camera/ChaseCamera.cs`, `Assets/Scripts/UI/Hud.cs`, `Assets/Scripts/Editor/PrototypeSceneBuilder.cs`.
- **Como testar:** com backend e voxel prontos, menu `Aviao > Montar cena do protótipo`; abrir `Assets/Scenes/Prototipo.unity` e dar Play. Esperado: avião em aproximação, HUD na tela, W/S/A/D/Q/E/Shift/Ctrl respondem; ao usar o controle o HUD mostra o nome dele. Em linha de comando: `-executeMethod Aviao.Editor.PrototypeSceneBuilder.BuildFromCommandLine`.
- **Pendências / próximos passos:** não compilado ainda (depende dos códigos do backend e voxel-art). Convenção: Pitch +1 = puxar (nariz sobe), S/analógico para baixo; Roll +1 = direita.


## 2026-12-20 — Avião de voxel e destroços (teste rápido)
- **Quem:** voxel-art
- **O que foi feito:** criados `VoxelModel`, `VoxelMeshBuilder`, `PlaneModelFactory`, `PlaneParts` e `DebrisSpawner` em `Assets/Scripts/Voxels/`. O avião (monomotor original de asa alta) é montado por código, em 8 partes, com colliders e material de paleta.
- **Por quê:** o teste rápido precisa de um avião que se quebra em pedaços.
- **Arquivos alterados:** `Assets/Scripts/Voxels/*.cs`, `docs/arte/guia-voxel.md`, `docs/diario.md`
- **Como testar:** na Unity, rode `Aviao/Montar cena do protótipo` e veja o avião na cena; chame `DebrisSpawner.Spawn` para ver os cubinhos.
- **Pendências / próximos passos:** gerar imagem de prévia; testar na Unity (ainda não compilado aqui).

## 2026-12-20 — Equipe de arte criada
- **Quem:** Claude (coordenação), a pedido do dono
- **O que foi feito:** criados 4 agentes de arte: `voxel-art` (modelos em voxel e guia de estilo), `referencias-avioes` (pesquisa e aviões originais sem marcas), `iluminacao` (luz, clima, efeitos e qualidade gráfica) e `interiores-cabine` (cabine em primeira pessoa). O guia e o README foram atualizados.
- **Por quê:** o visual (voxel com luz realista) e a originalidade dos aviões são centrais no jogo.
- **Arquivos alterados:** `.claude/agents/` (4 novos), `CLAUDE.md`, `README.md`, `docs/diario.md`
- **Como testar:** —
- **Pendências / próximos passos:** a Unity 6 está instalando. O módulo de Documentação falhou no download, mas é opcional (a documentação está online).

## 2026-12-20 — Engine escolhida: Unity 6
- **Quem:** dono + Claude
- **O que foi feito:** o dono escolheu a **Unity 6**. Foram adicionadas convenções Unity ao `CLAUDE.md` (pastas, Input System, testes, Force Text) e aos agentes frontend, backend e qa-testes. O `.gitignore` ganhou as pastas geradas pela Unity (Library, Temp, Logs...). Verificado no PC: Unity Hub e Unity ainda não estão instalados; Git LFS e VS Code já estão.
- **Por quê:** preparar o projeto para o teste rápido de 1 semana.
- **Arquivos alterados:** `CLAUDE.md`, `.claude/agents/*.md`, `.gitignore`, `docs/02-engine.md`, `docs/decisoes.md`, `docs/03-roadmap.md`, `docs/diario.md`
- **Como testar:** —
- **Pendências / próximos passos:** o dono instala o Unity Hub e a Unity 6 LTS e entra com a conta Unity; depois os agentes criam o projeto do teste rápido.

## 2026-12-20 — Avaliação das engines
- **Quem:** Claude (coordenação)
- **O que foi feito:** comparadas Unity 6, Unreal Engine 5, Godot 4.6 e uma engine própria em 8 critérios com peso (destruição voxel, iluminação, agentes de IA conseguirem editar, iniciante, controle PS4, licença, desempenho, testes). Recomendação: **Unity 6** (61/70), com Godot (55) em segundo e Unreal (50) em terceiro. Licenças conferidas nos sites oficiais.
- **Por quê:** a engine define tudo o que vem depois. O maior risco é a destruição em voxels.
- **Arquivos alterados:** `docs/02-engine.md`, `docs/03-roadmap.md`, `docs/diario.md`
- **Como testar:** ler `docs/02-engine.md` e conferir se as notas fazem sentido para você.
- **Pendências / próximos passos:** o dono escolhe a engine; depois vem o teste rápido de 1 semana (avião de voxel quebrando, controle PS4, FPS no Dell G15).

## 2026-12-20 — Requisitos escritos
- **Quem:** requisitos
- **O que foi feito:** preenchido `docs/01-requisitos.md`: 66 requisitos funcionais (fases, pilotagem, controles, câmeras, locais de pouso, pontuação, destruição em voxels, menus e salvamento), 18 não funcionais (FPS, carregamento, offline, privacidade, idioma, acessibilidade, licenças, salvamento seguro), requisitos de sistema (Windows 10/11, mínimo e recomendado, estimados), escopo do MVP, critérios para a escolha da engine, riscos e 10 perguntas em aberto. Nenhuma engine foi citada.
- **Por quê:** fechar a fase 2 e dar base para escolher a engine e montar o roadmap.
- **Arquivos alterados:** `docs/01-requisitos.md`, `docs/decisoes.md`, `docs/diario.md`
- **Como testar:** ler `docs/01-requisitos.md` e conferir se cada item faz sentido e se o MVP está do tamanho certo. Cada requisito tem um critério de aceite mensurável.
- **Pendências / próximos passos:** o dono revisar e responder as perguntas em aberto; avaliar a engine com os critérios do documento (protótipo de destruição de voxels primeiro); validar os valores de FPS e hardware em testes no Dell G15.

## 2026-12-20 — Ideia do jogo registrada
- **Quem:** dono + Claude
- **O que foi feito:** o dono explicou a ideia: jogo 3D de avião (simulação + arcade) com fases de pouso de emergência, destruição realista e visual pixel art 3D com aparência realista, só para PC.
- **Por quê:** é a base para os requisitos e para a escolha da engine.
- **Arquivos alterados:** `docs/00-ideia.md`, `docs/decisoes.md`, `docs/03-roadmap.md`, `docs/diario.md`
- **Como testar:** ler `docs/00-ideia.md` e conferir se está fiel à ideia.
- **Pendências / próximos passos:** responder as perguntas em aberto, receber exemplos visuais, gerar requisitos e avaliar engines.
- **Atualização:** respostas do dono adicionadas (pilotagem meio-termo, teclado/mouse + controle, duas câmeras, pousos em pista e improvisados). Controle de teste: PS4 (DualShock 4) via Bluetooth, que virou critério na avaliação da engine.
- **Atualização:** o dono enviou referências visuais (Teardown e vídeos de aviões de voxels). O estilo foi corrigido de "pixel art 3D" para **voxel art com iluminação realista**. Destruição de voxels virou o critério principal da engine.
- **Atualização:** aviões variados, do pequeno (tipo Cessna 172) ao gigante (tipo 747/A380), além de cargueiro militar (tipo Embraer C-390). Proposta: aviões originais inspirados em categorias, por causa das marcas registradas. O MVP começa com 1 avião.
- **Atualização:** sistema de pontuação definido. O jogador começa com 10.000 pontos e perde pontos por avarias, manobras bruscas, pouso forte, pouca pista ou fim de pista. 3 estrelas a partir de 9.000. Jogo totalmente offline. Possível venda no futuro, então licenças e assets precisam permitir uso comercial. **Fase 1 (Ideia) concluída.**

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
