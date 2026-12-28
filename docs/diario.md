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

## 2026-12-22 — Hélice do Alvorada, rastro de fumaça e "Pista a 0 m"
- **Quem:** Claude, a pedido do dono (segunda gravação de teste)
- **O que foi feito:** a hélice do Alvorada agora para inclinada (deitada, a ponta parecia uma caixa solta na cabine; corrige a entrada anterior); fumaça com blocos menores, mais numerosos e meio transparentes, em rastro contínuo; a menos de 5 m da pista a tela mostra "Sobre a pista".
- **Como testar:** deixar o motor falhar no Alvorada, olhar a cabine e o rastro por fora, em velocidade; conferir o FPS com a fumaça. 203 testes passam; hélice e rastro conferidos em imagem.

## 2026-12-22 — Campo alternativo, texto pequeno e fumaça (voo de teste)
- **Quem:** Claude, a pedido do dono
- **O que foi feito:** perto do chão sobre o campo de terra a tela mostra "Campo alternativo: restam N m" (antes apontava para a pista); letras pequenas maiores e com contorno; fumaça da pane virou uma nuvem cheia (mais blocos, saindo mais juntos).
- **Como testar:** fase 3 ou 4, pousar no campo de terra e olhar o aviso; deixar o motor falhar e ver a fumaça por fora. Conferir o FPS com a fumaça ligada. 203 testes passam.

## 2026-12-22 — Hélice parada na pane, igual por dentro e por fora
- **Quem:** Claude, a pedido do dono (visto no voo de teste)
- **O que foi feito:** com o motor em falha a hélice perde rotação e para, nas duas câmeras (antes, na cabine ela continuava como disco girando). Para parada em posição que não tapa a visão: Alvorada deitada; Guarani e Carcará com as pás para os lados. A física do arrasto não mudou.
- **Como testar:** deixar o motor falhar e alternar a câmera (C): o estado da hélice é o mesmo. 202 testes passam; cabines conferidas em imagem.

## 2026-12-22 — Tela de voo nova (etapa 4)
- **Quem:** Claude (frontend), a pedido do dono
- **O que foi feito:** VEL, ALT e FLAPS grandes no canto, sem caixa escura; nome do avião, "PANE NO MOTOR" e STATUS à direita; "Pista a 800 m" com seta que aponta o caminho; FPS pequeno no canto de baixo.
- **Como testar:** voar e virar para os lados: a seta deve apontar para a pista. Sobre a pista aparece quanto ainda resta. Olhar por fora e na cabine.

## 2026-12-22 — Fumaça e faíscas na pane (etapa 3)
- **Quem:** Claude (iluminação/efeitos), a pedido do dono
- **O que foi feito:** com o motor em falha saem blocos de fumaça (cinza claro e escuro), desviados para o lado e para cima, e faíscas de vez em quando. Dentro da cabine não aparecem.
- **Como testar:** voar uma fase até o motor falhar, olhar por fora (C) e de dentro. As faíscas ainda não foram vistas em imagem.

## 2026-12-22 — Cenário da imagem (etapa 2) e hélice do Carcará
- **Quem:** Claude (arte), a pedido do dono
- **O que foi feito:** morros verdes em degraus (os de longe no lugar das montanhas cinzas), pinheiros em dois tons, fazendas com celeiro, silo, plantação, cerca e trator, e uma estrada de terra ao lado da aproximação. No Carcará, as pás ficaram retas e param em "X" (antes saíam em zigue-zague); o disco da hélice ficou mais visível por fora, com um aro claro (vale para os três aviões).
- **Como testar:** voar a fase 1 olhando para os lados; no Carcará, desligar o motor (fase 5) e parar na pista olhando da cabine; com o motor ligado, olhar a hélice de perto por fora (o disco novo ainda não foi conferido em imagem).

## 2026-12-22 — Flaps: botões, tela e animação
- **Quem:** Claude (frontend), a pedido do dono
- **O que foi feito:** X baixa e Z recolhe um estágio (controle: direcional para baixo / para cima); o painel mostra o estágio e avisa quando está rápido demais; as asas dos três aviões mostram o flap descendo.
- **Como testar:** em voo, abaixo de ~150 km/h no Guarani ou Alvorada, apertar X três vezes e olhar por fora; o avião sobe um pouco (empurre o manche) e voa mais devagar. Z recolhe. Ainda não foi jogado por uma pessoa.

## 2026-12-22 — Flaps nos três aviões (física e lógica)
- **Quem:** Claude (fisica-voo), a pedido do dono
- **O que foi feito:** os três aviões ganharam flaps, que deixam voar mais devagar, descer mais íngreme e parar antes. Guarani: 3 estágios, alavanca manual rápida. Alvorada: 3 estágios, motor elétrico lento, a descida mais íngreme. Carcará: um estágio só (tudo ou nada). Rápido demais, o vento empurra o flap de volta, sem dano. Com o flap recolhido, o voo é idêntico ao de antes.
- **Por quê:** pedido do dono; ajuda a pousar em pista curta e gasta a altura que sobra.
- **Arquivos alterados:** `Core/FlapSystem.cs` e `Core/Data/FlapStage.cs` (novos), `AeroMath.cs`, `AircraftSpecs.cs`, `AircraftCatalog.cs`, `AircraftController.cs`, testes `FlapTests.cs` (novo), `StallSpinTests.cs`, `DataDefaultsTests.cs`, `FlightSim2D.cs`, `FlightSim3D.cs`, `docs/fisica-voo.md` (seção 8), `docs/dados.md`.
- **Como testar:** ainda não há botão. Depois de ligar o botão: planeie com o motor parado, baixe um estágio por vez e veja o avião subir um pouco, desacelerar e descer mais íngreme.
- **Pendências:** botões, aviso na tela e flap se mexendo no modelo; jogar para sentir (só foi testado por simulação). O Carcará sobe bastante ao baixar o flap: empurre o manche.

## 2026-12-22 — Visual novo, etapa 1: aviões e luz de dia
- **Quem:** Claude (arte), a pedido do dono, seguindo `docs/arte/referencia/conceito-visual.jpg`
- **O que foi feito:** Alvorada branco e vermelho com montantes; Guarani e Carcará com cores mais vivas; os três com vidro azul, piloto na janela e matrícula na cauda; céu azul com nuvens em blocos grandes e sol alto (antes era fim de tarde).
- **Por quê:** o dono quer que o jogo fique como a imagem conceito.
- **Como testar:** escolher cada avião e olhar por fora e na cabine. Conferido em imagens e com os testes numa cópia do projeto.
- **Falta:** cenário (árvores, celeiro, trator, morros), fumaça e faíscas, tela nova com distância até a pista, e flaps.

## 2026-12-22 — Manche do Guarani: giro menor e copiloto fora da tela
- **Quem:** Claude (frontend), a pedido do dono
- **O que foi feito:** o volante do Guarani gira 3° (antes 8°) e o manche do copiloto ficou abaixo da tela, porque a ponta dele aparecia atrás da do piloto.
- **Como testar:** na cabine do Guarani, virar tudo para os dois lados: só duas pontas, quase na mesma altura. Conferido em imagens numa cópia do projeto.

## 2026-12-22 — Manche do Guarani simétrico
- **Quem:** Claude (frontend), a pedido do dono
- **O que foi feito:** as pontas do manche do piloto ficaram mais altas e abertas (0,60 m de largura); o do copiloto continua baixo.
- **Por quê:** as pontas ficavam na beira da tela e, ao virar, uma aparecia bem mais que a outra.
- **Como testar:** na cabine do Guarani, parado as duas pontas aparecem iguais; virando tudo, uma sobe e a outra desce, sem sumir nem tapar os relógios. Conferido em imagens numa cópia do projeto.

## 2026-12-22 — Estol só em baixa velocidade
- **Quem:** Claude (fisica-voo), a pedido do dono
- **O que foi feito:** rápido (acima de 1,3 vez a velocidade de estol), puxar o manche todo não estola mais: ele para um pouco antes e a buzina pode tocar. Devagar, estol e parafuso continuam como antes. Também corrigi um "parafuso" falso que aparecia ao girar e puxar rápido. A força do parafuso e a ordem de dificuldade dos aviões não mudaram.
- **Por quê:** o dono viu o Carcará entrar em parafuso entre 230 e 290 km/h. Num avião real isso acontece (estol acelerado); aqui é uma ajuda ao jogador e pode ser desligada (`stallLimiterStrength = 0`).
- **Arquivos alterados:** `Core/HandlingModel.cs`, `Core/Data/AircraftSpecs.cs`, `Flight/AircraftController.cs`, testes `StallLimiterTests.cs` (novo), `StallSpinTests.cs` e `FlightSim3D.cs`, `docs/fisica-voo.md` (seção 7).
- **Como testar:** no Carcará, acima de 250 km/h, puxe tudo e faça curvas fechadas: não pode aparecer "ESTOL" nem "PARAFUSO" enquanto a velocidade estiver acima de ~225 km/h. Depois, tire a potência e segure o manche atrás: abaixo disso ele estola e pode girar.
- **Pendências:** jogar para sentir se o ponto de 1,3 está bom (só foi testado por simulação). Segurar o manche atrás faz perder velocidade, e aí o estol volta. O Carcará acima de ~520 km/h ainda pode passar de 7 g e se danificar.

## 2026-12-22 — Correção dos cinco problemas achados na gravação
- **Quem:** Claude (frontend), a pedido do dono
- **O que foi feito:** fase 5 começa em z -3100 e 350 m (antes -4000 e 400 m, dentro das montanhas); na cabine a hélice em molinete vira disco transparente (por fora as pás continuam visíveis); manches de volante giram 8° em vez de 20° e o punho do Alvorada ficou 4 cm mais baixo; "FALHA DE MOTOR" foi para baixo do FPS e some no chão; letras maiores na tela de resultado e no Voo livre.
- **Como testar:** voar a fase 5; na cabine, esperar a falha e virar para os lados; pousar e ver o aviso sumir. Conferido em imagens da cabine e da fase 5 numa cópia do projeto; a tela de resultado e o Voo livre não foram fotografados.
- **Pendências:** jogar a fase 5 para ver se a nova altura e distância ficaram justas.

## 2026-12-22 — Análise da gravação de teste das 5 fases
- **Quem:** dono (voou) / Claude (analisou)
- **O que foi feito:** análise por quadros da gravação (sem áudio). Nada foi corrigido ainda.
- **Achados:** fase 5 começa no meio das montanhas; hélice em molinete "pisca" na cabine; punho do manche aparece de um lado só e, no Alvorada, um bloco branco cobre o velocímetro (causa provável: punho do manche); "FALHA DE MOTOR" cobre a bússola e segue piscando no chão; letra miúda na tela de resultado; chapa do freio aéreo fechada muito vermelha; fase travada não avisa nada ao apertar Enter; engasgo ao carregar a fase 5.
- **Pendências:** o dono escolher o que corrigir.

## 2026-12-22 — Menu de fases mais legível e reset protegido
- **Quem:** Claude (frontend), a pedido do dono
- **O que foi feito:** o HUD de voo some enquanto o menu de fases ou de avião está aberto; cartões, textos e legenda maiores, com mais contraste; "Resetar progresso" foi para o canto inferior direito e pede confirmação numa tela separada.
- **Por quê:** o HUD atrapalhava o menu, o texto era pequeno e o reset ficava colado no "Voo livre".
- **Arquivos alterados:** `UI/PhaseSelect.cs`, `UI/Hud.cs`.
- **Como testar:** aperte Play (menu sem HUD); clique em "Resetar progresso das fases" e em "Cancelar"; escolha uma fase e veja o HUD voltar. Conferido em imagens 1920x1080 numa cópia do projeto.
- **Observação:** a tecla V só é lida com o menu de fases aberto e o jogo não tem controle de flaps; nada mudou nos atalhos de voo.

## 2026-12-22 — Freios mais fortes e freio aéreo animado
- **Quem:** Claude (backend / frontend), a pedido do dono
- **O que foi feito:** o freio das rodas agora freia 70% mais forte que o do avião real; o freio aéreo tem muito mais arrasto nos três aviões (Guarani 0,07 → 0,18; Alvorada 0,10 → 0,18; Carcará 0,035 → 0,10). Criei a chapa do freio aéreo que abre e fecha junto: em cima das asas no Guarani e no Alvorada, e na barriga no Carcará.
- **Por quê:** o dono achou a frenagem fraca e queria sentir e ver o freio aéreo.
- **Arquivos alterados:** `Voxels/AirbrakeVisual.cs` (novo), `GuaraniModelFactory.cs`, `PlaneModelFactory.cs`, `AircraftSpecs.cs` (`brakeGameBoost`), `AircraftCatalog.cs`, `AircraftController.cs`, testes de voo e de catálogo.
- **Como testar:** em voo, aperte **F** (ou **L1**) e veja as chapas subirem e o avião perder velocidade ou altura mais rápido. No chão, segure **B** (ou **quadrado**). 173 testes passam; as chapas foram conferidas em imagens, não voando.
- **Pendências:** ajustar a força jogando.

## 2026-12-20 — Guarani G-180 em voxel (Sprint 1, arte)
- **Quem:** Claude (voxel-art)
- **O que foi feito:** construí o modelo em voxel do **Guarani G-180**, seguindo a ficha `docs/arte/avioes/aviao-01.md`: voxel de **0,08 m**, **trem de pouso fixo** (3 rodas com "calças" laranja), asa baixa afilada com diedro e aleta laranja, hélice de **3 pás** que gira, para-brisa de peça única, duas janelas laterais por lado, **portas dos dois lados**, entrada de ar oval no queixo, deriva com aleta dorsal e a pintura de 8 cores em "onda" diagonal (matrícula fantasia GA-001 nas asas). O modelo é **gerado por código** (não é desenhado à mão).
  Também fiz as peças técnicas: **malha gulosa** (junta faces vizinhas da mesma cor), **caixas de colisão agrupadas** (poucas por parte), tamanho do voxel e altura das rodas **por avião** (o avião antigo continua igual), o item de menu **Aviao > Trocar aviao para Guarani** e a cena do protótipo agora monta o Guarani.
  **Medidas:** ~5,3 mil triângulos no avião inteiro (meta: menos de 40 mil; sem a malha gulosa seriam ~26 mil), 37 BoxColliders, 15,7 mil voxels. Envergadura 10,88 m, comprimento 7,60 m, topo 1,20 m, rodas em -1,12 m.
- **Por quê:** o dono aprovou o Guarani e o voxel de 0,08 m. Com voxel menor as janelas, portas e a hélice ficam legíveis.
- **Arquivos criados:** `Assets/Scripts/Voxels/{GuaraniVoxelGenerator,GuaraniModelFactory,PropellerSpinner,VoxelColliderPlanner,VoxelPlaneInfo}.cs`, `Assets/Scripts/Editor/GuaraniSceneTools.cs`, `tools/guarani_preview.py` e `tools/guarani_preview/Program.cs` (conferência e imagens fora da Unity), `Assets/Art/Voxels/Avioes/Guarani/` (prévias PNG e `guarani-gerado.vox`).
- **Arquivos alterados:** `Voxels/VoxelMeshBuilder.cs` (+ `BuildGreedy`), `Voxels/VoxelModel.cs` (+ `TryGet`, `Remove`), `Voxels/PlaneParts.cs` (+ campos por avião), `Editor/PrototypeSceneBuilder.cs` (usa o Guarani), `docs/arte/guia-voxel.md`, `docs/decisoes.md`. A física (`AeroMath`, `AircraftController`, `MissionManager`, `Core/**`) **não foi tocada**.
- **Como testar (passo a passo para o dono):**
  1. Veja as imagens em `Assets/Art/Voxels/Avioes/Guarani/` (comece por `previa-geral.png`).
  2. Abra a Unity e espere compilar. Confira que o Console está sem erros.
  3. Abra a cena `Assets/Scenes/Prototipo.unity`.
  4. Menu **Aviao > Trocar aviao para Guarani**. O avião da cena é trocado e o Console mostra a contagem de triângulos. Aperte **Ctrl+S** para salvar a cena. (Ctrl+Z desfaz.)
  5. Aperte Play. Voe e olhe o avião pela câmera externa: a hélice gira com a potência (Ctrl/Shift ou gatilhos). Quando o motor falhar, ela desacelera e vira "molinete".
  6. Opcional: para recriar a cena inteira do zero, use **Aviao > Montar cena do protótipo** (já usa o Guarani).
  7. Para conferir os números sem abrir a Unity: `python tools/guarani_preview.py` (termina com "AUTOTESTE: OK").
- **Avisos importantes:**
  - O `guarani-gerado.vox` é só para **olhar** no MagicaVoxel. Editar nele não muda o jogo, e rodar o script de novo sobrescreve.
  - O botão de trem do protótipo ainda esconde as rodas (`AircraftController.ApplyGearVisual`): **é com o agente de física remover**. Até lá, apertar a tecla do trem faz as rodas sumirem.
  - A cabine em primeira pessoa ainda usa o olho do avião de asa alta; precisa ser ajustada pelo `interiores-cabine` (ficha: olho em x = -0,28, y = 0,45). Na vista de cabine a fuselagem e o motor ficam invisíveis, mas a hélice continua visível (é filha do motor): isso é intencional.
  - Nenhum `.meta` foi criado à mão: a Unity cria ao importar.
- **Pendências / próximos passos:** olhar o resultado jogando e pedir ajustes de cor/forma; teste de FPS no RTX 3050; `DebrisSpawner` com cubos de 0,08 a 0,16 m; matrícula também na fuselagem (hoje só nas asas); colocar `VoxelPlaneInfo.GroundOffsetM` em uso nos scripts de pouso.


## 2026-12-20 — Revisão sênior da fundação de dados (tech-lead)
- **Quem:** Claude (tech-lead)
- **O que foi feito:** revisei o trabalho do backend (dados, fluxo, salvamento e testes). A base está boa: com os valores padrão o avião voa igual ao protótipo (os números salvos na cena são os mesmos), reiniciar a fase não deixa lixo na memória e o salvamento não trava se o arquivo estragar. Corrigi 4 coisas:
  1. **Número errado no Inspector derrubava a física.** Se alguém zerasse o ângulo de estol ou a velocidade de referência, a conta dividia por zero, dava "NaN" e o avião sumia ou explodia. Agora cada arquivo de dados tem um `Sanitize()` que corrige só os valores impossíveis (os válidos não mudam). Ele roda no Inspector e quando o jogo aplica os dados.
  2. **"Novo recorde" depois de uma queda.** Na 1ª tentativa, cair com nota 0 contava como recorde. Agora só um pouso grava recorde.
  3. **Erro ao salvar era silencioso.** Agora aparece um aviso no Console, mostrando só o tipo do erro e nunca a pasta, porque o caminho tem o nome do usuário do Windows.
  4. **Aviso de estol ao ajustar ao vivo.** A velocidade de estol ficava guardada do início. Agora é recalculada a cada passo, então mudar a massa ou a asa durante o Play vale na hora.
- **Por quê:** os arquivos de dados existem para o dono mexer, então precisam aguentar valores errados. E o resultado da fase tem que ser honesto.
- **Arquivos alterados:** `Assets/Scripts/Core/Data/{AircraftSpecs,AircraftDefinition,FailureSpec,MissionDefinition,MissionRules,ScoringConfig,ScoringRules}.cs`, `Core/ScoreSystem.cs`, `Core/Save/SaveService.cs`, `Flight/AircraftController.cs`, `Gameplay/MissionManager.cs`, `Assets/Tests/EditMode/{DataDefaultsTests,SaveServiceTests}.cs` (3 testes novos e 1 ampliado), `docs/decisoes.md`
- **Como testar:**
  1. Clique na janela da Unity e espere ela importar os scripts novos. A barra de progresso aparece e os arquivos `.meta` são criados.
  2. Confira que o Console está sem erros.
  3. Abra Window → General → Test Runner → EditMode → Run All. Tudo tem que ficar verde.
  4. Dê Play em `Prototipo.unity`: o voo tem que ser igual ao de antes, com o motor falhando aos 10 s.
  5. O aviso de "novo recorde" ainda não aparece na tela: a tela de resultado chega no Sprint 3. Por enquanto, quem confere isso são os testes automáticos.
- **Pendências / próximos passos:** os testes ainda não rodaram dentro da Unity (ela estava aberta), só a compilação foi conferida: 0 erros e 0 avisos. Os `.meta` dos arquivos novos precisam entrar no PR. A pista desenhada pelo `PrototypeSceneBuilder` ainda é fixa (30 × 1.200 m) e precisa bater com o `RunwaySpec` quando o aeroporto novo vier (Sprint 2).

## 2026-12-20 — Plugin oficial da Unity e regras de skills
- **Quem:** Claude (principal), com aprovação do dono
- **O que foi feito:**
  - Diagnóstico só de leitura: nenhum `find-skills` e nenhuma skill avulsa da Unity instalados.
  - Instalei o plugin oficial **`unity@unity-agent-plugin`** (Unity Technologies, licença Unity Companion) **só neste projeto** (`--scope local`, gravado em `.claude/settings.local.json`, que não vai para o git).
  - Adicionei a seção "Skills e plugins" no `CLAUDE.md`: `find-skills` só manual, nada de instalar skills de terceiros sem revisão, priorizar o plugin da Unity e no máximo 1 ou 2 agentes em paralelo.
- **Por quê:** segurança (nada instalado sem revisão) e economia de contexto.
- **Arquivos alterados:** `CLAUDE.md`, `docs/diario.md` (o plugin fica nas configurações locais do Claude Code)
- **Como testar:** reinicie a sessão do Claude Code; a skill `using-unity` passa a aparecer.

## 2026-12-20 — Ficha do 1º avião original: Guarani G-180
- **Quem:** Claude (referencias-avioes)
- **O que foi feito:** criei `docs/arte/avioes/aviao-01.md`, a ficha do **Guarani G-180** (monomotor a pistão, asa baixa, 4 lugares, inspirado no Tupi/PA-28-181 Archer). Tem: nome (Guarani, escolhido pelo dono, mais 3 alternativas) e checagem de nome (existiu o FMA IA 50 Guaraní II argentino, bimotor turboélice, bem diferente); dados reais com fontes (AOPA, Plane & Pilot, RotatePilot, MGA, Embraer); **10 diferenças visuais** (asa toda afilada com bordo enflechado, ponta de asa levantada laranja, mais diedro, calças nas rodas, cauda arredondada com aleta dorsal, entrada de ar no queixo, hélice de 3 pás, para-brisa de peça única, portas dos dois lados, dorso em "tartaruga"); pintura com 8 cores RGB (verde-mata, amarelo-ipê, laranja-urucum etc.); medidas em metros e voxels; tabela "Dados para o jogo" (velocidades V, desempenho, massas, aerodinâmica, motor, comandos, estol) em SI e nós/pés, com a origem de cada número (manual, cálculo ou estimativa); notas de cabine; procedimento de falha de motor e a "curva impossível".
- **Recomendações principais:** voxel de **0,08 m** (em vez de 0,12 m) para a fuselagem de 1,12 m ter janelas legíveis; massa 1.000 kg; asa 15,8 m²; CLmax limpo 1,6; estol 25 m/s; melhor planeio 36,5 m/s com razão 9,6:1; empuxo estático 2.900 N; velocidade máxima ~67 m/s.
- **Por quê:** o dono quer um avião original com "alma brasileira" e física realista, sem marca real.
- **Limitação:** os manuais completos (POH/AFM) estão online só como PDF escaneado, que não consegui ler. Os números vêm de fichas em texto (AOPA, Plane & Pilot, RotatePilot) e de contas; faixa de CG, deflexão dos comandos, diâmetro da hélice e o checklist de emergência estão marcados como estimativa para conferir.
- **Arquivos alterados:** `docs/arte/avioes/aviao-01.md` (novo), `docs/diario.md`
- **Como testar:** ler a ficha; o `voxel-art` e o `backend` usam as seções 5 e 6.
- **Pendências / próximos passos:** o dono confirma "Guarani G-180"; decidir voxel 0,08 m; decidir o que fazer com o botão do trem (trem fixo no avião real); se for vender, revisão profissional (INPI e desenho industrial).

## 2026-12-20 — Sprint 1: fundação de dados, fluxo e salvamento
- **Quem:** Claude (backend)
- **O que foi feito:**
  - **Dados em arquivos (ScriptableObjects):** `AircraftDefinition` (avião), `MissionDefinition` (fase) e `ScoringConfig` (pontuação). Todos os números que estavam dentro do código agora ficam nesses arquivos, com valores padrão iguais aos de antes. O `AircraftDefinition` já tem campos preparados (neutros, ainda sem efeito) para os dados reais do Guarani: corda, alongamento, Oswald, CL por flap, V-speeds, hélice em molinete e efeito solo.
  - **Lógica pura testável:** `GameFlow` (Menu → Briefing → Voando → Pausado → Resultado, mais Reiniciar), `FailureScheduler` (quando a falha acontece) e `SaveData`/`SaveService` (melhor nota e estrelas por fase + configurações).
  - **Salvamento seguro:** grava em arquivo temporário, confere, troca o definitivo, guarda cópia `.bak` e usa checksum SHA-256. Se o arquivo estragar, volta do `.bak`; se tudo estragar, abre com dados novos sem travar. Tem versão do formato para migrar saves antigos. Não guarda dado pessoal.
  - **Integração:** `AircraftController` lê o `AircraftDefinition`; `MissionManager` lê `MissionDefinition` + `ScoringConfig`, usa `FailureScheduler` e `GameFlow` e, no fim da fase, grava a melhor nota/estrelas (só se for melhor). Sem nada ligado no Inspector, o jogo usa os padrões e se comporta como antes.
  - Menu do editor **Aviao → Criar dados padrao** (cria `Assets/Data/*` sem sobrescrever).
  - **Testes novos** (EditMode): GameFlow, FailureScheduler, ScoringConfig, SaveService e "valores padrão = valores antigos".
- **Por quê:** o plano do MVP pede dados fora do código, regras testadas e salvamento seguro (RF-44, RF-60, RNF-11).
- **Arquivos alterados/criados:** `Assets/Scripts/Core/Data/*`, `Core/Flow/*`, `Core/Save/*`, `Core/AeroMath.cs`, `Core/ScoreSystem.cs`, `Flight/AircraftController.cs`, `Gameplay/MissionManager.cs`, `Editor/DefaultDataCreator.cs`, `Assets/Tests/EditMode/{GameFlow,FailureScheduler,DataDefaults,ScoringConfig,SaveService}Tests.cs`, `docs/dados.md`, `docs/decisoes.md`
- **Como testar:** veja `docs/dados.md` (menu Aviao → Criar dados padrao, ligar os arquivos, Play). Testes: Window → General → Test Runner → EditMode → Run All.
- **Pendências / próximos passos:** a execução dos testes não foi feita (Unity aberta no PC); só a compilação foi conferida (0 erros, 0 avisos). Falta: telas (menu, briefing, pausa), BirdStrike (Sprint 3), calibrar o voo com os números reais do Guarani.

## 2026-12-20 — Equipe ampliada: níveis júnior, pleno e sênior
- **Quem:** Claude (principal), com autorização do dono para criar agentes
- **O que foi feito:** criei 4 agentes novos em `.claude/agents/`:
  - `tech-lead` (sênior), que revisa todo código antes de ir para o dono;
  - `fisica-voo` (sênior), que deixa o voo realista com dados reais do manual;
  - `audio` (pleno), responsável pelos sons, só gratuitos e CC0;
  - `dev-junior` (júnior), para tarefas simples.

  O nível define o modelo de IA usado: sênior = Opus (mais forte), pleno = Sonnet, júnior = Haiku (mais rápido e barato).
- **Por quê:** o dono pediu MVP de altíssimo nível e voo realista com dados técnicos reais.
- **Arquivos alterados:** `.claude/agents/tech-lead.md`, `fisica-voo.md`, `audio.md`, `dev-junior.md`, `CLAUDE.md`, `README.md`
- **Como testar:** os agentes aparecem na lista de agentes do Claude Code nas próximas tarefas.

## 2026-12-20 — GIFs de destaque e controle funcionando em segundo plano
- **Quem:** Claude (principal)
- **O que foi feito:**
  - Editei a gravação de tela do dono (3 min) em 4 GIFs e 1 vídeo curto de highlights, em `docs/midia/`: `pouso-cabine.gif`, `pouso-externo.gif`, `batida-predio.gif`, `queda-parafuso.gif` e `highlights.mp4` (~50 s). A barra da Unity foi cortada e os pousos foram acelerados 1,5x.
  - Corrigi o controle de PS4, que parava de funcionar durante a gravação: quando outra janela (o gravador do Windows) pega o foco, o Input System ignorava o gamepad. Agora `FlightInput` liga `Application.runInBackground`, `backgroundBehavior = IgnoreFocus` e, no editor, manda toda entrada para a Game view.
- **Por quê:** material visual para o PR e o perfil do GitHub; poder gravar jogando com o controle.
- **Ferramenta nova:** FFmpeg (Gyan.FFmpeg via winget, uso local para editar vídeo; não vai junto com o jogo).
- **Arquivos alterados:** `Assets/Scripts/Input/FlightInput.cs`, `docs/midia/*`, `docs/diario.md`
- **Como testar:** abra a gravação de tela do Windows, clique nela e jogue com o controle — o avião deve responder e o HUD deve mostrar "Controle: Wireless Controller".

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

## 2026-12-20 — Blindagem da base e recorte do MVP (Fase B)
- **Quem:** Claude (coordenação)
- **O que foi feito:** acrescentei 2 regras ao `CLAUDE.md` (nada de Git automático; builds fora do Git) e travas ao `dev-junior` (não editar `.unity`, `.prefab` ou `.meta` à mão). Completei o `.gitignore`, criei o `.gitattributes` (Git LFS e Smart Merge) e configurei os dois neste computador. Registrei o novo recorte do MVP no `00-ideia.md`.
- **Por quê:** proteger o projeto antes de crescer e deixar claro o que o MVP precisa entregar.
- **Arquivos alterados:** `CLAUDE.md`, `.claude/agents/dev-junior.md`, `.gitignore`, `.gitattributes`, `docs/{00-ideia,decisoes,diario}.md`
- **Como testar:** `git check-attr merge -- Assets/Scenes/Prototipo.unity` deve mostrar `unityyamlmerge`; `git lfs env` deve rodar sem erro.
- **Observações:** a skill `find-skills` não está instalada, então não houve o que alterar nela. A configuração do LFS e do Smart Merge é local: em outro computador, repetir.
- **Pendências / próximos passos:** abrir a Unity para gerar os `.meta` dos arquivos novos antes de commitar; completar o `02-engine.md` (o texto do pedido veio cortado); atualizar `04-mvp-plano.md` e `01-requisitos.md` para o novo recorte.

## 2026-12-20 — Arquivos .meta gerados pela Unity
- **Quem:** Claude (coordenação)
- **O que foi feito:** abri o projeto na Unity 6000.7.1f1, que criou os 42 arquivos `.meta` que faltavam. Compilação conferida com `tools/compile_check.py`: 0 erros e 0 avisos.
- **Por quê:** sem os `.meta`, a Unity perde as ligações entre arquivos em outro computador.
- **Arquivos alterados:** 42 arquivos `.meta` novos, `docs/diario.md`
- **Como testar:** com a Unity aberta, o Console não deve mostrar erros.
- **Pendências / próximos passos:** os testes EditMode não foram rodados.

## 2026-12-20 — Testes EditMode em modo automático
- **Quem:** Claude (coordenação)
- **O que foi feito:** rodei os testes EditMode pela linha de comando (Unity em *batchmode*): **74 de 74 passaram**, nenhuma falha.
- **Por quê:** confirmar que a lógica (pontuação, fases, salvamento, física) está funcionando antes de mudar o MVP.
- **Arquivos alterados:** `docs/diario.md`
- **Como testar:** feche a Unity e rode `Unity.exe -batchmode -projectPath <pasta> -runTests -testPlatform EditMode -testResults resultado.xml`; ou, com ela aberta, **Window > General > Test Runner**.
- **Pendências / próximos passos:** ainda não há testes PlayMode.

## 2026-12-20 — Bug: controle PS4 parou de funcionar (resolvido)
- **Quem:** Claude (coordenação) + dono
- **O que aconteceu:** o DualShock 4 aparecia no Bluetooth, mas não funcionava no jogo.
- **Causa encontrada:** o Windows não conseguia iniciar o dispositivo de jogo do controle (Gerenciador de Dispositivos, código 10). Não achei nada no código do jogo que explicasse. Não sabemos por que o Windows falhou.
- **Solução:** o dono seguiu o passo sugerido (reiniciar o notebook) e confirmou que voltou a funcionar. Nenhum arquivo do jogo foi alterado.
- **Se acontecer de novo:** abrir `joy.cpl` (Win + R); se o controle não aparecer, reiniciar o PC ou usar o cabo USB.

## 2026-12-20 — Visual de fim de tarde, menu de avião, cabine do Guarani e sons
- **Quem:** Claude (coordenação, fazendo o papel de iluminação, cabine e áudio)
- **O que foi feito:**
  - **Visual:** sol baixo, céu com nuvens em blocos, neblina, sombras e efeitos de câmera, campos, árvores (com colisão), montanhas, janelas nos prédios e luzes de pista. Duas causas do visual "cru" foram corrigidas: o projeto estava em espaço de cor **Gamma** (agora Linear) e o renderizador estava **sem o arquivo de efeitos de câmera**.
  - **Menu de avião:** escolhe entre o Guarani e o monomotor de asa alta, ao iniciar ou com **M / Share**. Só muda o modelo; a física é a mesma.
  - **Cabine do Guarani:** dois assentos, dois manches, para-brisa de peça única, banco traseiro, sem alavanca de trem.
  - **Sons gerados por código:** motor, vento, rolagem, alarme de estol, alarme de falha, toque, peça quebrando e explosão. Nenhum arquivo de terceiros.
- **Por quê:** o dono pediu o jogo bonito, com escolha de avião, visão interna e som para testar.
- **Arquivos:** novos `Assets/Art/{Shaders,Cenario}/`, `Scripts/Editor/{VisualUpgrade,VisualCapture}.cs`, `Scripts/UI/PlaneSelector.cs`, `Scripts/Cockpit/GuaraniCockpit.cs`, `Scripts/Audio/AircraftAudio.cs`; alterados cena, materiais, `Assets/Settings/`, `ProjectSettings.asset`, `CockpitBuilder.cs`, `CockpitInstruments.cs`, `PrototypeSceneBuilder.cs`.
- **Como testar:** abrir a cena `Prototipo`, apertar Play, escolher o avião, ligar o som; **C** (ou R3) entra na cabine; **M** (ou Share) reabre o menu.
- **Conferido:** compilação com 0 erros e 0 avisos, 74 testes EditMode, teste em Play sem erros e fotos do visual e da cabine.
- **Pendências:** FPS **não medido**; sons não foram ouvidos por ninguém ainda; o botão de trem continua escondendo as rodas do Guarani.

## 2026-12-20 — Bug: estrelas sobrepostas na tela de resultado
- **Quem:** Claude (frontend), a partir de uma captura do dono
- **O que foi feito:** com o mouse sobre as estrelas, a sombra saía branca e parecia uma estrela por cima da outra. Agora a sombra continua escura e cada estrela tem seu próprio espaço.
- **Arquivos alterados:** `Assets/Scripts/UI/Hud.cs`
- **Como testar:** bater o avião e passar o mouse sobre as estrelas: devem aparecer 3, separadas.
- **Pendências:** falta o dono conferir na tela.

## 2026-12-20 — Bug: motor fazia barulho depois de falhar
- **Quem:** Claude (áudio), a partir do teste do dono
- **O que foi feito:** com a falha, o som do motor agora some em cerca de 1 s. Ficam o vento e o alarme.
- **Arquivos alterados:** `Assets/Scripts/Audio/AircraftAudio.cs`
- **Como testar:** esperar a falha de motor no Play e ouvir.
- **Teste do dono no mesmo dia:** 119 FPS (mínimo 61) dentro da Unity.

## 2026-12-20 — Cabines com mais detalhes, bonecos, lojinha e o Carcará X-9
- **Quem:** Claude (cabine, voxel e interface)
- **O que foi feito:**
  - Cabines com parafusos, chaves, saída de ar, fone de ouvido, copo e bússola que funciona.
  - Bonecos que balançam conforme as acelerações do avião: cachorrinho (grátis), havaiana e pilotinho. Pinheirinho e foto são imagens 2D em camadas.
  - Lojinha no menu do avião (**I** ou bolinha). Os pontos vêm de pousos bem-sucedidos; não existe dinheiro de verdade.
  - Terceiro avião, **Carcará X-9**, inspirado no jeitão de um turboélice militar de treinamento, com desenho e nome próprios, sem armas nem emblemas. Trem retrátil, cabine própria.
- **Por quê:** pedidos do dono (mais detalhes, itens de enfeite e um avião novo, com fotos de referência).
- **Como testar:** M/Share abre o menu; escolher o Carcará; C/R3 entra na cabine; fazer curvas e ver os bonecos; pousar para ganhar pontos.
- **Pendências:** a física ainda é a mesma para os três (ficha de voo de cada um é o próximo passo); FPS não medido com os itens novos.

## 2026-12-20 — Prédios e árvores com colisão só a 200 m
- **Quem:** Claude (lógica)
- **O que foi feito:** longe do avião, prédios e árvores são só visuais; a colisão liga a 200 m. O desenho não muda.
- **Por quê:** pedido do dono, para permitir mais prédios gastando menos.
- **Arquivos:** `Assets/Scripts/Gameplay/ProximityColliders.cs`, `PlaneSelector.cs`.
- **Como testar:** bater num prédio e numa árvore: o dano deve acontecer como antes.
- **Pendências:** o ganho de FPS não foi medido; colisores parados custam pouco, então pode ser pequeno.

## 2026-12-20 — Comandos mais exigentes, freio aéreo e vento com turbulência
- **Quem:** Claude (`fisica-voo`)
- **O que foi feito:**
  - **Física calibrada com a ficha do Guarani** (1.000 kg, asa de 15,8 m², 180 hp). Os testes comparam o jogo com o manual: estol a 90 km/h, planeio de ~10:1 a ~130 km/h com o manche solto, subida de 3,5 m/s no peso máximo (o manual diz 3,4). Vale para os três aviões (a física ainda é uma só).
  - **Comandos mais difíceis e mais reais:** rolagem ~3× mais lenta (28°/s a 185 km/h, metade disso perto do estol); as asas **não nivelam sozinhas**; o manche pede ângulo de ataque, então **puxar tudo e segurar estola o avião**. No estol o nariz cai, uma asa cai e o avião perde ~55 m. Em baixa velocidade os comandos ficam moles.
  - **Freio aéreo:** **F** no teclado, **L1** no controle. Cada toque **abre ou fecha** (não precisa segurar). Abre em 1,5 s, **dobra a descida** no planeio e quase não muda o estol. O HUD mostra `Freio aéreo: ABERTO/FECHADO`.
  - **Vento e turbulência:** vento de 330° a 25 km/h (de frente, um pouco pela esquerda, na pista), mais fraco perto do chão, e rajadas **suaves** pelo modelo Dryden (o usado em simuladores de engenharia), mais fortes perto do chão e dos prédios. O velocímetro mostra a **velocidade do ar**. O HUD mostra `Vento: 330° 25 km/h (frente-esq.)`.
- **Por quê:** o dono achou o controle fácil demais e pediu o freio aéreo e o vento com turbulência, com bastante realismo.
- **Arquivos novos:** `Assets/Scripts/Core/{HandlingModel,WindModel,WindSettings}.cs`, `Assets/Tests/EditMode/{FlightSim2D,FlightValidationTests,WindModelTests}.cs`, `docs/fisica-voo.md` (fórmulas, origem dos números e tabela "manual × jogo").
- **Arquivos alterados:** `Core/AeroMath.cs`, `Core/Data/AircraftSpecs.cs`, `Flight/AircraftController.cs`, `Input/FlightInput.cs`, `UI/Hud.cs`, `Tests/EditMode/DataDefaultsTests.cs` (os valores padrão agora são os do Guarani, de propósito).
- **Onde ajustar:** comandos em `AircraftSpecs.cs`, seções "Comandos em voo (ajuste aqui)", "Estol" e "Freio aéreo"; vento no Inspector do `AircraftController`, seção "Vento" (`turbulenceScale` 0 = ar liso, 2 = forte; `speedAt6mMs` = força do vento).
- **Como testar:**
  1. Play. O HUD mostra o vento e o freio aéreo; o velocímetro oscila um pouco com as rajadas.
  2. Incline as asas e solte o comando: o avião **continua inclinado** (antes voltava sozinho).
  3. Puxe o manche todo e segure: o nariz sobe, a velocidade cai, soa o alarme de estol, o nariz e uma asa caem. Solte, ponha potência e puxe devagar para sair.
  4. Aperte **F/L1** na descida: em ~1,5 s a descida fica bem mais rápida, sem ganhar velocidade. Aperte de novo para fechar.
  5. Na final, perto do chão, as rajadas ficam mais fortes e o vento de través empurra o avião para a direita: corrija com o aileron e o leme.
- **Verificado:** compilação com 0 erros e 0 avisos. 46 testes puros rodados **fora da Unity** (com o compilador da própria Unity e o .NET 8), todos passando; 2 testes antigos precisam da Unity e não rodaram ali. **Não rodei** o Test Runner da Unity nem joguei no Play.
- **Pendências:**
  - O dono precisa jogar e dizer se ficou difícil demais. O jeito mais rápido de aliviar é baixar `turbulenceScale` ou subir `maxRollRate`.
  - **Conflito de tecla:** o plano do MVP (`docs/00-ideia.md`) reserva **F/V para os flaps**, que ainda não existem. Quando os flaps entrarem, decidir outra tecla para um deles.
  - Faltam para ficar fiel: flaps, efeito solo, freio de rodas pela corrida de pouso do manual, parafuso e limite de carga (lista completa em `docs/fisica-voo.md`, seção 5).
  - A Unity vai criar sozinha os `.meta` dos arquivos novos ao importar.

## 2026-12-20 — Menu de pausa, opções e tela de controles
- **Quem:** Claude (interface)
- **O que foi feito:**
  - Pausa com **Esc / P** ou **Options**: continuar, controles, opções, reiniciar, menu principal e sair.
  - Opções (ficam salvas): volume, vento ligado/desligado e turbulência (sem, normal, forte).
  - Tela de controles: aparece na primeira vez e pode ser aberta pela pausa ou pelo menu principal.
  - No controle, **Options** deixou de reiniciar durante o voo (agora pausa); na tela de resultado continua reiniciando.
  - Corrigido: a colisão por distância podia impedir o vento de registrar os prédios.
- **Arquivos:** `UI/PauseMenu.cs`, `UI/PlaneSelector.cs`, `Input/FlightInput.cs`, `Gameplay/ProximityColliders.cs`.
- **Como testar:** Play, apertar Esc ou Options, passar por cada item.
- **Pendências:** a aparência das telas não foi vista (só o funcionamento foi testado).

## 2026-12-20 — Mais imersão, som na falha, boneco e blocos do avesso
- **Quem:** Claude
- **Por quê:** no vídeo do dono o voo parecia fácil e parado, o motor "continuava" após a falha e o cachorro não se entendia.
- **O que foi feito:**
  - Câmera com tremor do motor, rajadas, estol, rolagem e pancada no toque; visão abre com a velocidade; hélice vira um disco na cabine.
  - Som: o vento virou um chiado mais baixo (antes parecia motor) e o motor engasga ao falhar.
  - Pouso: fora da pista tira 2.500 pontos; toque torto ou rápido no mato quebra uma roda.
  - Cachorro cabeçudo redesenhado, maior.
  - **Corrigido:** os blocos de voxel (aviões, cabine e enfeites) eram desenhados do avesso desde o protótipo.
- **Como testar:** Play; voar por dentro (C ou R3), esperar a falha e pousar fora da pista.
- **Conferido:** compilação sem erros, 113 testes, fotos. Tremor e som não foram sentidos por uma pessoa.

## 2026-12-20 — Cada avião com a sua física (dados do fabricante)
- **Quem:** `fisica-voo`
- **Por quê:** o dono pediu física própria para cada avião, com números reais publicados pelo fabricante. Antes os três voavam igual.
- **O que foi feito:**
  - Três fichas de voo em `Core/Data/AircraftCatalog.cs`, cada número com a origem ao lado:
    - **Guarani G-180**: igual a antes (Piper Archer / Embraer Tupi).
    - **Monomotor de asa alta**: dados do **Cessna 172S** (site da Textron e manual): estol 98 km/h no peso máximo, planeio 9,1:1, sobe 3,7 m/s, corre 175 m no pouso. Mais estável em rolagem.
    - **Carcará X-9**: dados do **Super Tucano** (Jane's, SNC e um ensaio em voo; o site da Embraer não deixa ler automaticamente): 1.600 shp, 590 km/h, sobe 16 m/s, estola a ~173 km/h sem flaps, rola 140°/s. Hélice embandeira na falha e o trem recolhe.
  - O menu de aviões agora aplica a ficha escolhida e mostra "Estol X km/h · Planeio Y km/h" em cada cartão.
  - Mais realismo no pouso (para todos): **efeito solo** (o avião flutua perto do chão), **freio que depende do peso nas rodas** (fraco logo após o toque), calibrado pela corrida de pouso de cada manual, e **trem fixo** no Guarani e no asa alta (HUD: "Trem: FIXO").
  - A fase começa na velocidade de planeio do avião (o Carcará estolaria a 140 km/h). Quebrar a roda da frente no mato agora depende do estol de cada avião.
  - Não há flaps: pousos são em configuração limpa, mais rápidos que no avião real (mais difícil, não mais fácil).
- **Arquivos:** `Core/Data/AircraftCatalog.cs` (novo), `Core/Data/AircraftSpecs.cs`, `Core/AeroMath.cs`, `Core/TouchdownRules.cs`, `Flight/AircraftController.cs`, `UI/PlaneSelector.cs`, `UI/Hud.cs`, `Gameplay/MissionManager.cs`, testes `AircraftCatalogTests.cs` (novo) e `DataDefaultsTests.cs`, `docs/fisica-voo.md` (seção 6), `docs/decisoes.md`.
- **Como testar:** Play, M/Share, escolher cada avião. O Carcará começa a ~270 km/h, rola muito rápido e precisa de uma aproximação longa; com o trem baixado cedo ele não alcança a pista. Nos monomotores, chegar rápido demais faz o avião flutuar sobre a pista; segurar o freio logo após o toque freia pouco no começo.
- **Conferido:** compilação 0 erros e 0 avisos; 138 testes EditMode passando (25 novos, com a tabela "manual × jogo" de cada avião). **Não conferido jogando:** a sensação na cena, o efeito solo com prédios embaixo, e a decolagem do Carcará.
- **Pendências:** limite de g (+7 no Carcará), ponteiro do velocímetro da cabine para até 300 km/h, som de turbina para o Carcará, flaps.

## 2026-12-20 — Carcará completo: turbina, velocímetro e limite de G
- **Quem:** Claude
- **O que foi feito:**
  - Som de turboélice; na falha o assobio desce e some.
  - Velocímetro da cabine vai até 700 km/h no Carcará (nos outros continua 300).
  - Limite de +7 / -3,5 g: acima disso o avião se danifica; acima de 1,5 x o limite uma asa arranca. Aviso na tela.
- **Como testar:** no Carcará, ganhar velocidade e puxar tudo de uma vez.
- **Conferido:** compilação sem erros, 142 testes, Play na cópia (G chegou a 10,4 e causou 3% de dano). A asa arrancando em voo não foi vista; o som não foi ouvido.
- **Pendência:** Guarani e asa alta continuam sem limite de G.

## 2026-12-20 — Tremor mais suave e velocidade zero parado
- **Quem:** Claude
- **Por quê:** o dono sentiu desconforto com o tremor e viu 20 km/h com o avião parado (era o vento).
- **O que foi feito:** tremor e balanço da câmera reduzidos para 30%; abertura do campo de visão menor; no chão, tela e velocímetro mostram a velocidade no chão.
- **Como testar:** voar pela cabine e parar o avião na pista: deve marcar 0.
- **Não conferido:** o conforto do tremor só o dono pode avaliar.

## 2026-12-20 — Estol mais difícil: queda de asa e parafuso
- **Quem:** `fisica-voo` (Claude)
- **Por quê:** o dono forçou o estol e recuperou sem esforço.
- **O que muda para o jogador:**
  - A buzina e a luz de estol tocam **antes** do estol (asa alta mais cedo, Carcará quase em cima). No HUD: "ESTOL" e "PARAFUSO".
  - Estolado, **uma asa cai** e o aileron quase não ajuda (no Carcará piora). Quem segura a asa é o leme.
  - Manche atrás + leme = **parafuso**: o avião gira e despenca 40 a 60 m/s.
  - **Soltar o manche não basta** no Guarani e no Carcará; o asa alta sai sozinho, mas perde ~480 m.
  - Recuperar: motor em marcha lenta, **leme todo contra o giro**, manche um pouco à frente; quando parar de girar, leme neutro e **puxar devagar**. Puxar tudo cedo estola de novo.
  - Ordem de dificuldade: asa alta (mais perdoador), Guarani, Carcará (mais traiçoeiro).
  - Tremor da câmera **não** foi aumentado.
- **Arquivos:** `Core/HandlingModel.cs`, `Core/Data/AircraftSpecs.cs`, `Core/Data/AircraftCatalog.cs`, `Core/AeroMath.cs` (arrasto depois do estol), `Flight/AircraftController.cs` (`StallWarning`, `SpinFraction`, `IsSpinning`), `UI/Hud.cs`, `Audio/AircraftAudio.cs` e `Cockpit/CockpitInstruments.cs` (buzina/luz antes do estol), testes `FlightSim3D.cs` e `StallSpinTests.cs` (novos), `docs/fisica-voo.md` (seção 7).
- **Como testar:** a 1.000 m ou mais, motor em marcha lenta, puxar o manche todo e segurar; ao estolar, leme todo para um lado. Depois tentar: soltar tudo; e o procedimento acima.
- **Conferido:** compilação 0 erros e 0 avisos; 153 testes EditMode passando na cópia (11 novos; os antigos de desempenho e de estol continuam passando).
- **Não conferido jogando:** a sensação no jogo, a leitura do HUD, o giro visto da cabine e com o controle DualShock.

## 2026-12-20 — Hélice presa ao nariz e cenário mais cheio
- **Quem:** Claude
- **O que foi feito:**
  - Na cabine, o nariz do avião aparece (rebaixado para não tapar a pista), e a hélice deixou de flutuar.
  - Mais árvores (com pinheiros), arbustos, fardos de feno, casas, hangar, biruta e caixa d'água, criados quando o jogo começa.
- **Como testar:** Play, visão de cabine (C ou R3); sobrevoar os arredores da pista.
- **Conferido:** compilação sem erros, testes, fotos e Play na cópia. Desempenho (FPS) com o cenário novo não foi medido.

## 2026-12-20 — Hélice igual por fora e por dentro; vento mais fraco
- **Quem:** Claude
- **Por quê:** no vídeo do dono a hélice parecia lenta por fora, e o avião parecia planar devagar demais (vento de frente de ~42 km/h no alto).
- **O que foi feito:**
  - Motor girando: a hélice vira um disco nas duas câmeras. Motor parado: aparecem as pás girando devagar.
  - Vento padrão agora é "moderado" (cerca de metade do anterior). Opções: sem, moderado, forte.
- **Como testar:** Play; comparar as duas câmeras; ver o vento no canto da tela e em Opções.
- **Conferido:** compilação sem erros, testes e Play na cópia. A aparência da hélice em movimento não foi vista por uma pessoa.

## 2026-12-20 — Fechamento do dia
- **Estado:** o dono testou e aprovou a velocidade com o vento moderado. Nada foi commitado.
- **Para a próxima vez:**
  - Olhar o FPS com o cenário novo.
  - Guarani e asa alta não têm limite de força G.
  - Ninguém testou ainda: asa arrancando por excesso de G.
  - `docs/01-requisitos.md` e `docs/04-mvp-plano.md` estão desatualizados.

## 2026-12-22 — Nome do monomotor de asa alta: Alvorada A-160
- **Quem:** Claude
- **O que foi feito:** o nome exibido no menu e nos padrões internos passou de "Monomotor de asa alta" para **Alvorada A-160**. Atualizados: `AircraftCatalog.cs`, `PlaneParts.cs`, `VoxelPlaneInfo.cs`, `docs/fisica-voo.md`, `docs/arte/cabines.md` e `docs/arte/guia-voxel.md`.
- **Mantido:** o histórico deste diário e os comentários "asa alta" (descrição, não nome). Nenhuma classe C# foi renomeada.
- **Pendente:** checagem de marca (agente `referencias-avioes`) e a ficha original em `docs/arte/avioes/`.
- **Como testar:** Play, abrir o menu de aviões (M): o nome do segundo cartão deve ser Alvorada A-160.

## 2026-12-22 — Checagem do nome Alvorada A-160
- **Quem:** `referencias-avioes`
- **Resultado:** risco médio. Existiu o projeto brasileiro Avibras A-90 Alvorada (treinador dos anos 1960). O nome exato "Alvorada A-160" não foi achado. INPI e registro da ANAC não foram consultados.
- **Ficha:** rascunho em `docs/arte/avioes/alvorada-a-160-rascunho.md`.

## 2026-12-22 — Nome Alvorada A-160 confirmado
- **Quem:** dono
- **Decisão:** manter o nome, mesmo com risco médio. Antes de vender o jogo, consultar INPI e ANAC.

## 2026-12-22 — Hélice do Alvorada A-160 passa a girar
- **Quem:** Claude
- **Problema:** as pás do Alvorada faziam parte do bloco do motor, então ficavam paradas o voo inteiro. A física do avião estava certa (conferida contra a ficha).
- **O que foi feito:** as pás viraram uma peça própria que gira (`PlaneModelFactory.cs`), com a mesma colisão de antes. A regra de rotação ficou em um só lugar (`Core/PropellerModel.cs`): potência com motor ligado, vento depois da pane, parada se estiver lento.
- **Mudou também no Guarani e no Carcará (só visual):** a hélice já começa girando no primeiro quadro, e o molinete usa a velocidade do ar em vez da velocidade em relação ao chão.
- **Testes:** 156/156 automáticos (3 novos) e checagem em jogo, numa cópia, nos três aviões.
- **Como testar:** escolher o Alvorada, olhar por fora e pela cabine (C): disco com o motor ligado; depois da pane (10 s), pás girando devagar.
- **Pendente:** a hélice do Carcará gira com o vento depois da pane, mas a ficha diz que ela fica embandeirada (quase parada).

## 2026-12-22 — Progressão de 5 fases
- **Quem:** Claude
- **O que foi feito:** o jogo agora abre numa tela de fases. Cada fase é um arquivo (`Assets/Resources/Fases/Fase01` a `05`) carregado na mesma cena; dá para ajustar os valores no Inspector. Fases 1 a 3 com o Alvorada, 4 com o Guarani, 5 com o Carcará. A física dos aviões não mudou.
- **Progresso:** pousar com a nota da meta libera a próxima. O jogo guarda a fase liberada e o melhor desfecho (Pouso Seguro ou Brusco) e nota de cada uma; há botão de resetar.
- **Telas:** "Próxima fase" (N, Enter ou X) no resultado; R repete a fase; M/Share abre as fases; "Voo livre" mantém a escolha de avião e os enfeites.
- **Cenário por fase:** pista de 700 m nas fases 3 e 4 e uma faixa de terra ao lado (pousar nela tira 1.000 pontos).
- **Testes:** 172/172 automáticos (16 novos). Numa cópia do projeto, as 5 fases abriram e terminaram sem erro do jogo (o avião foi colocado sobre o chão, não voado). Recarregar a fase levou de 0,2 a 0,3 s no editor.
- **Como testar:** Play; fase 1: plane depois da pane (10 s) e pouse; confira "Próxima fase", R, M e "Resetar progresso".
- **Falta:** voar as 5 fases para ajustar metas, altitudes e distâncias.

## 2026-12-28 — README com as novidades
- **Quem:** Claude
- **O que foi feito:** 7 GIFs e 5 imagens novas em `docs/midia/v2/`, tirados das gravações de 22/12 e 28/12, e README reescrito (novidades desde a v1, testes e agentes de IA).
- **Como testar:** abrir o `README.md` e conferir se todas as imagens aparecem.
- **Falta:** commit e envio para o GitHub (feitos pelo dono).
