# Requisitos

> Mantido pelo agente `requisitos`. Baseado em `docs/00-ideia.md` (2026-12-20).
> **Este documento não depende de engine.** A engine ainda não foi escolhida (ver `docs/02-engine.md`).
> Escrito para iniciante. Valores marcados como "a validar" são estimativas que serão testadas jogando.

## Como ler
- **Prioridade:** **Essencial** (sem isso o jogo não existe), **Importante** (deixa o jogo bom, entra logo depois), **Desejável** (bom ter, pode ficar para o futuro).
- **MVP:** coluna que diz se o item entra na primeira versão jogável (Sim / Parcial / Não). Detalhes na seção "Escopo do MVP".
- **Critério de aceite:** frase que diz como saber, de forma que dá para medir, se o item está pronto.
- Termos: **FPS** = quadros por segundo (quanto mais, mais fluido). **Voxel** = cubinho 3D (o "pixel" em 3D). **HUD** = informações na tela (velocidade, altitude etc.).

---

## Requisitos funcionais (RF)

### A. Fases de emergência
| ID | Descrição | Prioridade | MVP | Critério de aceite |
|---|---|---|---|---|
| RF-01 | O jogo tem **fases**; cada fase é um cenário de pouso de emergência com um avião, um local, uma falha e um clima definidos. | Essencial | Sim | Existe pelo menos 1 fase que inicia, roda e termina (pouso ou falha) sem fechar o jogo. No MVP: 2 fases. |
| RF-02 | Fase de **falha em um motor** (ex.: motor esquerdo para). O avião puxa para o lado do motor parado e perde potência. | Essencial | Sim | Ao iniciar a fase, o motor está parado; o avião tende a virar para esse lado e o jogador precisa corrigir. Um jogador de teste consegue pousar em até 5 tentativas. |
| RF-03 | Fase de **bird strike** (pássaros atingem o avião e danificam um motor durante a fase). | Essencial | Sim | O impacto acontece em ponto definido da fase, com aviso visual/sonoro; o motor passa a falhar e há dano visível. |
| RF-04 | Fase de **falha nos dois motores** (planar até pousar). | Importante | Não | Sem potência, o avião perde altitude de forma previsível e dá para planar até uma pista ou área de pouso. |
| RF-05 | Fase de **trem de pouso que não abre** (pouso de barriga). | Importante | Não | O trem não desce; o toque na pista acontece com a barriga e gera atrito, faíscas e dano proporcional. |
| RF-06 | Fase de **pouco combustível** (tempo limitado; motor pode parar no meio da fase). | Importante | Não | Um indicador de combustível diminui; ao zerar, o motor para. |
| RF-07 | Fase de **falha hidráulica** (comandos pesados, lentos ou travados). | Importante | Não | Os comandos respondem mais devagar ou com limite de movimento, perceptível em teste. |
| RF-08 | Fase de **tempo ruim** (vento cruzado, chuva, neblina, turbulência). | Importante | Não | Vento lateral empurra o avião visivelmente; neblina reduz a visibilidade a uma distância definida (a validar). |
| RF-09 | Fase de **fogo a bordo** (pousar o mais rápido possível). | Importante | Não | Há fogo/fumaça crescendo; se passar de um tempo limite, o avião é destruído (missão falha). |
| RF-10 | As fases podem **combinar falhas** (ex.: motor + tempo ruim). | Desejável | Não | Pelo menos 1 fase com 2 falhas ao mesmo tempo funciona sem erros. |
| RF-11 | Cada fase mostra um **briefing** antes de começar (qual é a emergência, qual avião, objetivo). | Importante | Parcial | Antes de jogar aparece um texto curto e o jogador começa só ao confirmar. |
| RF-12 | O jogador pode **reiniciar a fase** a qualquer momento. | Essencial | Sim | Pelo menu de pausa, a fase recomeça do zero em até 5 segundos. |

### B. Pilotagem (meio-termo: arcade com reações realistas)
| ID | Descrição | Prioridade | MVP | Critério de aceite |
|---|---|---|---|---|
| RF-13 | Pilotagem **simples** (controla inclinação, curva, potência) mas o avião **reage de forma realista**: perde sustentação com pouca velocidade (estol), puxa para o lado do motor falho, sente vento, é mais lento para reagir quando é pesado. | Essencial | Sim | Em teste: com velocidade abaixo da mínima o avião perde altitude; com 1 motor parado ele puxa para o lado; um iniciante consegue manter o avião no ar em até 10 minutos de prática. |
| RF-14 | O jogador controla **potência (motor)**, **inclinação (nariz sobe/desce)**, **giro (inclinar as asas)** e **leme (guinada)**. | Essencial | Sim | Cada controle altera o avião de forma visível em até 0,2 s após o comando. |
| RF-15 | O jogador controla o **trem de pouso** (subir/descer) e **flaps** (aletas que ajudam a pousar mais devagar). | Importante | Parcial (trem sim; flaps podem ficar de fora) | Apertar o botão muda o estado e o HUD mostra o estado atual. |
| RF-16 | Existe **freio** na pista e o avião **para** de forma realista (distância depende da velocidade e do peso). | Essencial | Sim | Após o toque, usar o freio faz o avião parar; sem freio ele rola mais longe. |
| RF-17 | **HUD** mostra: velocidade, altitude, potência, estado do trem, aviso de falha e (se aplicável) combustível. | Essencial | Sim | Todas as informações aparecem legíveis a 1920x1080 e atualizam pelo menos 10 vezes por segundo. |
| RF-18 | **Ajuda de pouso** opcional (guia visual da rampa de descida e da pista). | Desejável | Não | Pode ser ligada/desligada nas configurações. |
| RF-19 | Cada avião tem **comportamento próprio** (peso, velocidade, alcance de pista necessário). | Importante | Não (MVP tem 1 avião) | Dois aviões diferentes têm tempos de resposta e distâncias de pouso diferentes, medidos em teste. |

### C. Controles
| ID | Descrição | Prioridade | MVP | Critério de aceite |
|---|---|---|---|---|
| RF-20 | **Teclado e mouse** funcionam para pilotar todo o jogo e navegar nos menus. | Essencial | Sim | Uma fase completa pode ser jogada só com teclado/mouse. |
| RF-21 | **Controle PS4 (DualShock 4) via Bluetooth** funciona **sem programa extra** (sem instalar nada além do jogo). | Essencial | Sim | Com o controle pareado no Windows, o jogo reconhece e permite jogar uma fase completa e navegar nos menus. Teste no controle do dono. |
| RF-22 | Os **botões na tela mudam** conforme o dispositivo (ícones de teclado ou de controle PS4). | Importante | Parcial | Ao trocar de dispositivo, os textos de ajuda mudam em até 2 s. |
| RF-23 | Trocar de teclado para controle (e vice-versa) funciona **sem reiniciar**, até durante a fase. | Importante | Sim | Pegar o controle no meio da fase passa a valer imediatamente. |
| RF-24 | **Zona morta** e sensibilidade ajustáveis para o analógico (evita o avião "tremer" com o controle parado). | Importante | Parcial | Com o analógico solto, o avião não se mexe; existe controle deslizante de sensibilidade. |
| RF-25 | **Remapear controles** (trocar qual tecla/botão faz o quê), para teclado e controle. | Importante | Não | O jogador troca uma tecla, a mudança vale na hora e permanece depois de fechar o jogo. |
| RF-26 | Outros controles (ex.: Xbox) funcionam. | Desejável | Não | Um controle Xbox é reconhecido sem configuração. |
| RF-27 | Vibração do controle (ex.: no toque, fogo, estol). | Desejável | Não | O controle vibra em pelo menos 3 eventos; pode ser desligada. |

### D. Câmeras
| ID | Descrição | Prioridade | MVP | Critério de aceite |
|---|---|---|---|---|
| RF-28 | **Câmera externa** (atrás do avião, seguindo). | Essencial | Sim | A câmera segue o avião sem tremer e sem atravessar o chão ou prédios. |
| RF-29 | **Câmera de cabine** (visão do piloto, com painel de instrumentos). | Importante | Parcial (pode ficar para depois do MVP) | A visão mostra o painel e o horizonte e permite pousar. |
| RF-30 | **Trocar de câmera** com um botão/tecla durante a fase, sem pausar. | Importante | Parcial (MVP: só se a cabine existir) | A troca leva menos de 1 segundo e mantém a posição do avião. |
| RF-31 | **Câmera de destruição** (acompanha a queda/explosão de longe, em câmera lenta opcional). | Desejável | Não | Ao falhar, a câmera mostra a destruição por pelo menos 5 segundos antes da tela de resultado. |
| RF-32 | Olhar em volta (mouse ou analógico direito) na cabine. | Desejável | Não | A cabeça gira pelo menos 90° para cada lado. |

### E. Locais de pouso
| ID | Descrição | Prioridade | MVP | Critério de aceite |
|---|---|---|---|---|
| RF-33 | **Pouso em pista** (aeroporto), com cabeceiras, marcações e comprimento conhecido. | Essencial | Sim | A pista tem comprimento definido; o jogo sabe quando o avião está sobre ela, onde parou e quanto sobrou. |
| RF-34 | **Pouso improvisado** (campo, estrada, rio/água). Cada superfície tem efeito próprio (campo = mais atrito e risco; água = afunda/derrapa). | Importante | Não | Pelo menos 2 tipos de superfície se comportam de forma diferente em teste. |
| RF-35 | O **cenário** tem terreno, céu, pelo menos obstáculos simples (prédios, árvores, postes) e horizonte. | Essencial | Sim | O cenário do MVP tem pista, terreno e pelo menos 10 obstáculos destrutíveis. |
| RF-36 | O jogo detecta **onde e como** o avião tocou (pista, fora da pista, obstáculo, água) para a pontuação. | Essencial | Sim | A cada pouso o jogo registra: velocidade vertical no toque, local, distância de pista restante. |

### F. Pontuação e estrelas
| ID | Descrição | Prioridade | MVP | Critério de aceite |
|---|---|---|---|---|
| RF-37 | A pontuação **começa em 10.000** e só diminui durante a fase. | Essencial | Sim | No início da fase o valor é 10.000; nunca fica abaixo de 0 nem acima de 10.000. |
| RF-38 | **Penalidade por avarias** proporcional ao dano, até -5.000. | Essencial | Sim | Com o avião 50% danificado, a perda por avaria é próxima de 2.500 (margem de 10%). |
| RF-39 | **Penalidade por curva/manobra brusca**: -100 a cada vez. | Essencial | Sim (na fase de bird strike) | Uma manobra acima do limite (a definir em testes) desconta 100 uma vez, e só pode descontar de novo depois de voltar ao normal. |
| RF-40 | **Penalidade por pouso forte**: -500 (forte) ou -1.500 (muito forte), pela velocidade vertical no toque. | Essencial | Sim | Limites de velocidade documentados; um pouso suave não perde pontos, um pouso forte perde 500, um muito forte perde 1.500. |
| RF-41 | **Penalidade por pouca pista restante** ao parar (-500), **passar do fim da pista** (-2.000) e **sair pelos lados** (-1.000). | Essencial | Sim | Cada situação desconta o valor uma vez por pouso; os limites (ex.: "pouca pista" = menos de X metros) ficam em um arquivo de configuração. |
| RF-42 | **Queda/explosão/destruição total = missão falha** e pontuação 0. | Essencial | Sim | Se o avião for destruído (critério de destruição definido em RF-47), a fase termina como "Falhou" com 0 pontos. |
| RF-43 | **Estrelas** (valores sugeridos, ajustáveis): 3 estrelas com 9.000 ou mais; 2 com 7.000 a 8.999; 1 com 5.000 a 6.999; 0 com menos de 5.000 mas sobreviveu. | Essencial | Sim | Testes automáticos confirmam o número de estrelas nos valores 4.999, 5.000, 6.999, 7.000, 8.999, 9.000 e 10.000. |
| RF-44 | **Todos os valores** (penalidades, limites, faixas de estrela) ficam em **arquivo de configuração**, fáceis de ajustar sem mexer na lógica. | Importante | Sim | Alterar um valor no arquivo muda o resultado no jogo sem recompilar o código (ou com rebuild simples). |
| RF-45 | **Pontuação ao vivo** visível durante a fase (ou aviso quando perde pontos, mostrando o motivo). | Importante | Parcial | Ao perder pontos aparece um aviso curto com o motivo e o valor. |
| RF-46 | **Medalhas/objetivos extras** (ex.: "pouso perfeito", "sem nenhuma avaria"). | Desejável | Não | Pelo menos 3 objetivos extras com registro salvo. |

### G. Destruição em voxels
| ID | Descrição | Prioridade | MVP | Critério de aceite |
|---|---|---|---|---|
| RF-47 | O avião é feito de **voxels** e **sofre dano por região** (asa, motor, cauda, fuselagem, trem de pouso). Cada região tem um nível de dano. A **destruição total** é definida por regra clara (ex.: perda de mais de X% do avião ou fuselagem partida). | Essencial | Sim | Ao bater, as regiões atingidas mostram dano visível; o nível de dano total vira um número de 0 a 100%. |
| RF-48 | **Pedaços se soltam** (asa, motor, cauda) e caem/rolam com física plausível. | Essencial | Sim (versão básica: pelo menos asa e motor soltam) | Em um impacto forte, pelo menos 3 pedaços grandes se separam do avião e se movem sozinhos. |
| RF-49 | **Voxels soltos** se espalham (poeira de cubos) em impactos e explosão. | Essencial | Sim | Cada impacto forte gera pelo menos centenas de voxels soltos (número a validar), sem derrubar o FPS mínimo. |
| RF-50 | **Fumaça e fogo** quando o avião está danificado (motor em chamas, vazamento) e na explosão. | Essencial | Sim | Motor danificado emite fumaça; destruição total gera bola de fogo e coluna de fumaça. |
| RF-51 | **Explosão** quando a destruição é grave (queda forte, combustível). | Essencial | Sim | A queda forte dispara uma explosão visível e sonora em até 1 s após o impacto. |
| RF-52 | **Dano ao cenário**: o avião abre buracos no chão, derruba árvores e danifica prédios/obstáculos. | Importante | Parcial (MVP: obstáculos simples e marcas no chão) | Em teste, bater em um obstáculo o quebra em pedaços e o avião perde velocidade. |
| RF-53 | O dano do avião também afeta o **voo** (asa quebrada = não se sustenta; motor solto = perde potência). | Importante | Parcial | Perder uma asa muda o voo de forma perceptível em teste. |
| RF-54 | **Limite de pedaços/voxels** na tela para proteger o desempenho (pedaços antigos somem ou "dormem"). | Essencial | Sim | Com destruição total em cena, o FPS não cai abaixo do mínimo (30 FPS no hardware mínimo, 60 no recomendado; a validar). |
| RF-55 | Sons de impacto, motor, fogo e explosão. | Essencial | Sim | Cada evento tem um som associado; sons sobrepostos não passam de um limite de canais (a definir). |

### H. Telas, menus e progresso
| ID | Descrição | Prioridade | MVP | Critério de aceite |
|---|---|---|---|---|
| RF-56 | **Menu principal**: Jogar, Seleção de fase, Configurações, Sair. | Essencial | Sim | Todos os botões levam à tela certa e funcionam com teclado, mouse e controle. |
| RF-57 | **Seleção de fase** mostrando nome, avião, estrelas ganhas e se está bloqueada. | Essencial | Sim | Ao completar a fase 1, a fase 2 é liberada (se houver bloqueio). |
| RF-58 | **Menu de pausa**: continuar, reiniciar, configurações, voltar ao menu. | Essencial | Sim | A pausa congela o jogo por completo (sem som de motor nem física). |
| RF-59 | **Tela de resultado**: sucesso ou falha, pontuação final, **lista de penalidades** com valores, estrelas, botões "Tentar de novo", "Próxima fase", "Menu". | Essencial | Sim | A soma da lista de penalidades confere com a pontuação final (10.000 menos penalidades). |
| RF-60 | **Salvar progresso localmente**: melhor pontuação, estrelas e fases liberadas por fase, e configurações. | Essencial | Sim | Fechar e abrir o jogo mantém os dados. |
| RF-61 | **Configurações de gráficos**: qualidade (baixa/média/alta), resolução, tela cheia/janela, limite de FPS, VSync. | Importante | Parcial (qualidade + tela cheia) | Mudar a qualidade altera o visual e o FPS medido; a escolha é lembrada. |
| RF-62 | **Configurações de áudio**: volume geral, efeitos, música. | Importante | Parcial (volume geral) | Os controles deslizantes mudam o volume na hora. |
| RF-63 | **Configurações de controles**: sensibilidade, zona morta, inverter eixo, remapear (ver RF-24 e RF-25). | Importante | Parcial | Alterações salvas e aplicadas. |
| RF-64 | **Tutorial** curto (primeiros passos de voo e pouso). | Importante | Não (MVP: dicas na tela da fase 1) | Um jogador novo, sem ajuda externa, consegue controlar o avião e pousar na primeira fase em até 5 tentativas, usando só as dicas da tela. |
| RF-65 | **Replay/repetição** da destruição em câmera lenta. | Desejável | Não | Após a falha, o jogador pode assistir de novo. |
| RF-66 | **Modo livre** (voar sem emergência). | Desejável | Não | Existe uma opção que inicia o avião sem falhas. |

---

## Requisitos não funcionais (RNF)
| ID | Descrição | Meta / critério | Prioridade |
|---|---|---|---|
| RNF-01 | **Desempenho no hardware recomendado** | 60 FPS na maior parte do tempo em 1920x1080, qualidade alta, **incluindo** uma destruição total do avião. Médio de 60 e piso (1% mais baixo) de pelo menos 45 FPS (a validar). | Essencial |
| RNF-02 | **Desempenho no hardware mínimo** | 30 FPS estáveis em 1920x1080 (ou resolução menor) em qualidade baixa (a validar). | Essencial |
| RNF-03 | **Fluidez na destruição** | A explosão não pode "engasgar" o jogo por mais de 100 ms (travadas curtas). | Importante |
| RNF-04 | **Tempo de carregamento** | Abrir o jogo até o menu: até 15 s em SSD. Carregar uma fase: até 20 s em SSD (a validar). Reiniciar fase: até 5 s. | Importante |
| RNF-05 | **100% offline** | O jogo roda sem internet; nenhuma função precisa de conexão; nenhuma conexão de rede é aberta pelo jogo (verificável com monitor de rede). | Essencial |
| RNF-06 | **Sem coleta de dados pessoais** | O jogo não coleta, não envia e não guarda dados pessoais; sem contas, sem telemetria, sem anúncios. Só salva progresso e configurações no próprio PC. | Essencial |
| RNF-07 | **Idioma** | Português do Brasil (PT-BR) completo. Inglês (EN) desejável: todos os textos ficam em arquivos de tradução, não escritos direto no código. | Essencial (PT-BR) / Desejável (EN) |
| RNF-08 | **Acessibilidade básica** | Texto legível (tamanho mínimo ajustável); não depender só de cor para avisos (usar também ícone/som); opção de reduzir tremor de câmera e flashes da explosão; legendas para avisos sonoros importantes; menus utilizáveis só com teclado ou só com controle. | Importante |
| RNF-09 | **Licenças compatíveis com venda** | Engine, plugins, bibliotecas, modelos, texturas, **fontes, sons e músicas** precisam permitir uso comercial. Cada item usado entra em uma lista de licenças (nome, fonte, licença). Avisar o dono antes de usar algo GPL/AGPL ou "uso não comercial". | Essencial |
| RNF-10 | **Aviões e marcas originais** | Aviões, nomes, logos e companhias são originais, apenas inspirados em categorias reais. Nada de nomes ou logos de fabricantes (Cessna, Boeing, Airbus, Embraer) nem cópia fiel do visual. | Essencial |
| RNF-11 | **Salvamento resistente a corrompimento** | O salvamento é feito em arquivo temporário e depois trocado pelo definitivo, com cópia de segurança do arquivo anterior; se o arquivo estiver corrompido ou ausente, o jogo abre com dados padrão sem travar. Teste: matar o jogo no meio do salvamento 20 vezes não gera arquivo inválido. | Essencial |
| RNF-12 | **Estabilidade** | Sem travamentos em uma sessão de 1 hora jogando fases em sequência; nenhum erro que feche o jogo em 20 partidas seguidas (a validar). | Essencial |
| RNF-13 | **Uso de memória** | Não crescer sem parar durante a sessão (sem "vazamento"); abaixo de 6 GB de RAM no recomendado (a validar). | Importante |
| RNF-14 | **Resposta dos controles** | Atraso entre apertar e o avião reagir: máximo de 100 ms (a validar). | Importante |
| RNF-15 | **Qualidade dos testes** | Regras de pontuação e estrelas têm testes automáticos; cada fase tem roteiro de teste manual. | Importante |
| RNF-16 | **Manutenção** | Valores de equilíbrio (penalidades, dano, física) ficam em arquivos de configuração e não espalhados no código. | Importante |
| RNF-17 | **Instalação simples** | O jogo roda a partir de uma pasta ou instalador, sem instalar programas extras (nem driver de controle). | Essencial |
| RNF-18 | **Segurança básica** | Sem credenciais no código; arquivos de salvamento são lidos com validação (não confiar cegamente no conteúdo do arquivo). | Importante |

---

## Requisitos de sistema
**Plataforma-alvo:** PC com **Windows 10 ou 11, 64 bits**. Sem celular, console ou web por enquanto.
Todos os valores abaixo são **estimativas "a validar em testes"**, pois dependem da engine e do tamanho da destruição.

| | Mínimo (a validar em testes) | Recomendado (a validar em testes) |
|---|---|---|
| Meta de desempenho | 30 FPS, qualidade baixa | 60 FPS, qualidade alta, 1920x1080 |
| Plataforma | Windows 10 64-bit | Windows 10/11 64-bit |
| Processador | 4 núcleos, ~3 GHz (ex.: Intel Core i5 de 8ª geração ou Ryzen 5 2600) | 6+ núcleos, ex.: Intel Core i5-12ª geração / Ryzen 5 5600 ou melhor |
| Memória | 8 GB RAM | 16 GB RAM |
| Placa de vídeo | Placa dedicada com suporte a DirectX 11/12 ou Vulkan e 4 GB, ex.: GTX 1050 Ti / RX 570 | 6 GB de memória de vídeo, ex.: RTX 3050 ou melhor |
| Armazenamento | 5 GB livres, HD aceitável (carregamento mais longo) | 5 GB livres em SSD (MVP deve ocupar bem menos; vai crescer com mais aviões) |
| Internet | **Não precisa** (100% offline) | **Não precisa** |
| Entrada | Teclado e mouse | Teclado e mouse ou controle PS4 (DualShock 4) via Bluetooth |

**Máquina de teste do dono (referência):** Dell G15, Intel Core i5-13450HX, RTX 3050 6 GB (notebook), 16 GB de RAM, tela 1920x1080.
- Meta: o jogo deve rodar **pelo menos no nível "Recomendado"** nessa máquina (60 FPS, 1920x1080, qualidade alta).
- Observação: placa de notebook costuma ser mais fraca que a de PC de mesmo nome; por isso o desempenho será medido nessa máquina de verdade, com o notebook na tomada e em modo desempenho.
- O hardware mínimo será definido de fato testando com configurações mais fracas (ou simulando) quando houver protótipo.

---

## Escopo do MVP
**Objetivo do MVP:** ter algo **jogável e divertido de teste**: decolar já no ar, falhar o motor, pousar (ou destruir tudo) e ver a nota.

### Entra no MVP
| Item | Detalhe | Requisitos |
|---|---|---|
| 1 avião | Monomotor pequeno **original** (inspirado em aviões leves), feito de voxels, com regiões de dano | RF-13 a RF-16, RF-47 |
| 1 cenário | Um aeroporto com **1 pista**, terreno em volta e alguns obstáculos (prédios, árvores) | RF-33, RF-35 |
| 1 a 2 fases | Fase 1: **falha de motor**. Fase 2: **bird strike**. Se o tempo apertar, só a fase 1 | RF-01 a RF-03, RF-12 |
| Pilotagem | Meio-termo, estol, puxar para o lado, freio, trem de pouso | RF-13 a RF-17 |
| Controles | Teclado + mouse e controle PS4 via Bluetooth | RF-20, RF-21, RF-23 |
| Câmera | Câmera externa (cabine é Importante, entra se der tempo) | RF-28 |
| Pontuação | 10.000 pontos, penalidades e estrelas | RF-37 a RF-43, RF-45 |
| Destruição básica | Dano por região, asa e motor soltam, voxels espalhados, fumaça, fogo, explosão | RF-47 a RF-51, RF-54, RF-55 |
| Telas | Menu principal, seleção de fase, pausa, resultado | RF-56 a RF-59 |
| Salvamento | Melhor pontuação e estrelas, configurações básicas, salvamento seguro | RF-60, RNF-11 |
| Configurações | Qualidade gráfica, tela cheia, volume geral | RF-61, RF-62 |
| Não funcionais | 60 FPS no recomendado, offline, PT-BR, licenças corretas | RNF-01, 05, 06, 07, 09, 10 |

### Fica fora do MVP (vem depois)
- Outros aviões: jato regional, cargueiro militar, jumbo (RF-19).
- Fases de dois motores, trem de pouso, combustível, hidráulica, tempo ruim, fogo (RF-04 a RF-09) e fases combinadas (RF-10).
- Pousos improvisados em rio, campo e estrada (RF-34).
- Dano completo ao cenário: buracos no chão, prédios desmoronando (RF-52 completo).
- Câmera de cabine completa e troca de câmera, se não der tempo (RF-29, RF-30); câmera de destruição, replay (RF-31, RF-65).
- Remapear controles, controle Xbox, vibração (RF-25, RF-26, RF-27).
- Inglês, ajuda de pouso, tutorial completo, medalhas, modo livre.
- Publicação na loja (Steam), instalador, conquistas.

---

## Critérios que a escolha da engine deve atender
(para ser usado em `docs/02-engine.md`; sem indicar engine aqui)
1. **Destruição de voxels em tempo real** (peça-chave): quebrar muitos cubos, soltar pedaços com física, manter FPS. Se a engine não tiver pronto, precisa permitir criar isso com bom desempenho.
2. **Gráficos 3D com iluminação realista**: sombras suaves, reflexos, névoa, fumaça e fogo.
3. **Reconhecer o DualShock 4 via Bluetooth direto**, sem programa extra, além de teclado e mouse.
4. **Windows 10/11 64-bit**, com exportação simples para PC.
5. **Licença que permita vender** sem tarifas inesperadas (ou com tarifas claras e aceitáveis); plugins/assets também com licença comercial.
6. **Física de voo e veículos** possível (ou fácil de criar), e controle de física de muitos objetos.
7. **Fácil para iniciante** e com boa documentação/comunidade, para um primeiro projeto.
8. **Funcionar offline** (sem exigir login ou serviço online para o jogo rodar).
9. **Boa ferramenta de desempenho** (medir FPS, memória, gargalos).
10. Suporte a **salvar dados locais**, **textos traduzíveis** e **áudio** dentro do básico.

---

## Riscos
| # | Risco | Chance | Impacto | O que fazer |
|---|---|---|---|---|
| R-1 | **Destruição em voxels realista é o maior risco técnico**: muitos cubos com física pesam muito e podem derrubar o FPS. | Alta | Alto | Fazer **protótipo só da destruição** antes de qualquer outra coisa (antes da escolha final). Limitar pedaços (RF-54), usar efeitos para parecer mais do que é, testar no notebook do dono. |
| R-2 | **Desempenho** no notebook do dono (RTX 3050 6 GB) com iluminação realista + destruição. | Média | Alto | Medir cedo e sempre; ter níveis de qualidade; definir "orçamento" de voxels. |
| R-3 | **Escopo: muitos aviões** (cada avião exige modelo, dano, física e fases). | Alta | Alto | MVP com 1 avião; adicionar 1 avião por ciclo só depois do MVP aprovado. |
| R-4 | **Física de voo "meio-termo"** é difícil de acertar (nem chato, nem impossível). | Média | Médio | Ajustar com testes jogando; valores em arquivo de configuração; mostrar versões para o dono testar cedo. |
| R-5 | **Equilíbrio da pontuação** (penalidades justas). | Média | Médio | Valores em arquivo de configuração e testes jogando (já previsto). |
| R-6 | **Controle PS4** pode ter diferenças entre engines/Windows (botões, gatilhos, giroscópio). | Média | Médio | Testar no controle do dono logo no protótipo; ser critério da engine. |
| R-7 | **Marcas registradas** ao inspirar-se em aviões reais. | Baixa | Alto (se publicar) | Aviões originais (RNF-10). |
| R-8 | **Licenças de assets/fontes/sons** erradas atrapalham a venda. | Média | Alto | Lista de licenças desde o início (RNF-09). |
| R-9 | **Primeiro projeto do dono**: risco de desânimo se demorar para ver resultado. | Média | Médio | Ciclos de 1 semana, sempre com algo jogável. |
| R-10 | **Arte em voxels** (modelar aviões e cenário) dá trabalho e precisa de ferramenta. | Média | Médio | Definir ferramenta de modelagem voxel com licença comercial; começar com o avião mais simples. |
| R-11 | Fases de **tempo ruim** (chuva/neblina) pesam no desempenho. | Média | Médio | Ficam fora do MVP; testar depois. |

---

## Perguntas em aberto
Para o dono (curtas e diretas):

1. **Decolar:** o jogador **só pousa** (a fase começa no ar, já com a emergência) ou também **decola**? (Sugestão: só pousa, começa no ar.)
2. **Fase de motor no MVP:** quer que o motor falhe **logo no início** ou **durante o voo** (surpresa)? (Sugestão: já falhado no começo da fase 1 e surpresa na fase 2.)
3. **Como é "destruído total":** a missão falha em **qualquer queda/explosão**, ou só quando o avião perder muito dano? Pousar de barriga e sobreviver com muito dano é sucesso com poucos pontos? (Sugestão: sucesso se pousar parado com dano abaixo do limite.)
4. **Passageiros:** haverá tripulação/passageiros (que influenciam a pontuação ou a mensagem)? Impacto de tom do jogo (realismo vs. leve). Sugestão: não no MVP.
5. **Idioma extra:** além de PT-BR, o inglês é desejado já para a primeira versão pública?
6. **Música:** quer música no jogo ou só sons ambientes? (Sugestão: só sons no MVP, música depois.)
7. **Preço/venda:** a ideia de vender na Steam já tem prazo? (influencia a escolha da engine e das licenças.)
8. **Nome do jogo e dos aviões originais:** ainda não definidos. Quer ajuda para sugerir?
9. **Valores de pontuação:** os valores sugeridos (penalidades e faixas de 1 e 2 estrelas) são ajustados jogando; confirmar que podemos mudar à vontade nos testes.
10. **Máquina mínima real:** o dono tem acesso a outro computador mais fraco para testar o "mínimo"? (Se não, o mínimo ficará só estimado.)
