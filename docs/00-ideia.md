# A Ideia do Jogo

> Registrado a partir da explicação do dono em 2026-12-20.

## Em uma frase
Um jogo **3D de avião**, misto de **simulação e arcade**, em que cada fase é uma **emergência** e o jogador precisa **pousar em segurança**. Se errar, o avião cai, explode e se destrói de forma realista.

## Nas palavras do dono (resumo)
- Várias **fases**, e cada fase é um **cenário de pouso de emergência**.
  - Exemplo: o avião está com **falha no motor esquerdo** e precisa pousar em segurança.
- Se o pouso não for feito do jeito certo, o avião **cai, explode, se destrói todo** e a **missão falha**.
- Plataforma: **só PC** por enquanto.
- **Destruição bem detalhada e realista** é uma prioridade.
- Visual: **voxel art** (tudo feito de pequenos cubos 3D, como "pixels em 3D") com **iluminação realista** (luz, sombras, reflexos, fumaça e fogo realistas). Principal inspiração de estilo: Teardown.

## O que já está definido
| Item | Definição |
|---|---|
| Gênero | Simulação + arcade de aviação (pouso de emergência) |
| Dimensão | 3D |
| Plataforma | PC (Windows) |
| Estrutura | Fases/missões, cada uma com uma falha diferente |
| Condição de vitória | Pousar em segurança |
| Condição de derrota | Pouso errado → queda, explosão e destruição |
| Estilo visual | Voxel art (cubos pequenos) com iluminação realista |
| Destaque técnico | Destruição realista do avião |

## Ideias de falhas para as fases (sugestões, a confirmar)
- Falha em um motor (ex.: motor esquerdo)
- Falha nos dois motores (planar até pousar)
- Trem de pouso que não abre (pouso de barriga)
- Pouco combustível
- Falha hidráulica (comandos pesados ou travados)
- Tempo ruim (vento cruzado, chuva, neblina)
- Fogo a bordo / pouso o mais rápido possível

## Respostas do dono (2026-12-20)
| Pergunta | Resposta |
|---|---|
| Pilotagem | **Meio-termo**: controles simples, mas o avião reage de forma realista às falhas |
| Controles | **Teclado e mouse** + **controle (gamepad)**. Controle de teste do dono: **PS4 (DualShock 4) via Bluetooth** no Windows. Requisito: suportar o DualShock 4 direto, sem programa extra (o Windows não reconhece ele como controle de Xbox) |
| Câmera | **As duas**: cabine e visão de fora (atrás do avião), com troca |
| Onde pousar | **Pistas e locais improvisados** (rio, campo, estrada) |
| Aviões | **Vários tipos**, do pequeno ao gigante. Exemplos citados pelo dono: Cessna 172, Airbus A380, Boeing 747 e Embraer C-390 Millennium. O dono gosta muito da Embraer |

### Aviões: categorias propostas
Cada categoria muda o jeito de pilotar e as falhas possíveis:

| Categoria | Inspirado em | Motores | Como pilota |
|---|---|---|---|
| Monomotor pequeno | Cessna 172 | 1 hélice | Leve, lento, perdoa erros. Bom para as primeiras fases |
| Jato regional | Família E-Jets da Embraer | 2 jatos | Médio, ágil |
| Cargueiro militar | Embraer C-390 | 2 jatos, asa alta | Pesado, pousa em pista curta ou de terra |
| Jumbo / gigante | Boeing 747, Airbus A380 | 4 jatos | Muito pesado, lento para reagir, pista longa |

**Atenção (marcas registradas):** Cessna, Boeing, Airbus e Embraer são marcas. Num jogo publicado, usar os nomes e o visual exato dos aviões pode exigir licença do fabricante. Proposta: aviões **originais inspirados** nessas categorias, com nomes próprios. Exemplo: um jato brasileiro fictício como homenagem à Embraer, sem usar o nome nem o logo dela.

**MVP:** começar com **1 avião** (sugestão: o monomotor pequeno, mais simples de modelar e de pilotar). Os outros entram nos ciclos seguintes.

| Online | **Totalmente offline**. Sem contas, sem servidor, sem internet |
| Publicar/vender | **Possivelmente** (ex.: Steam). Primeiro o dono quer ver a ideia funcionando. Por isso o projeto já nasce com licenças e assets que permitam vender |

## Sistema de pontuação
Ideia do dono: o jogador **começa com 10.000 pontos** e **perde pontos** a cada erro ou avaria. Quanto mais destruído o avião, menos pontos.

### Penalidades (valores sugeridos, ajustáveis nos testes)
| Situação | Penalidade sugerida |
|---|---|
| Avarias no avião (proporcional ao dano) | até −5.000 |
| Curva ou manobra muito brusca | −100 a cada vez |
| Pouso com muita força (velocidade vertical alta no toque) | −500 (forte) / −1.500 (muito forte) |
| Pouca pista restante ao parar | −500 |
| Passar do fim da pista | −2.000 |
| Sair da pista pelos lados | −1.000 |
| Queda / explosão / destruição | **missão falha**, 0 pontos |

### Estrelas
| Estrelas | Pontos |
|---|---|
| ⭐⭐⭐ | **9.000 ou mais** (definido pelo dono) |
| ⭐⭐ | 7.000 a 8.999 (sugestão) |
| ⭐ | 5.000 a 6.999 (sugestão) |
| Sem estrelas | Abaixo de 5.000, mas sobreviveu (sugestão) |

### Exemplo de fase (do dono): bird strike
Pássaros atingem o avião e danificam um motor. O piloto precisa pousar sem fazer curvas bruscas, sem pousar com força e parando antes do fim da pista.

## Perguntas em aberto
- Valores exatos das penalidades e faixas de 1 e 2 estrelas (ajustar jogando)

## Referências visuais (enviadas em 2026-12-20)
O dono mostrou imagens de **Teardown** e de vídeos de aviões feitos de voxels caindo, pegando fogo e batendo em prédios.

O que tiramos delas:
- **Voxels**: avião, prédios e cenário montados com pequenos cubos.
- **Iluminação realista**: céu, sombras suaves, reflexos e neblina dão o ar "realista".
- **Destruição por pedaços**: a asa quebra, o motor solta, os cubos se espalham, e tem fumaça preta e fogo.
- **Destruição do cenário**: o avião abre buracos em prédios e no chão.

Importante: é só **inspiração de estilo**. O jogo é original: nome, aviões, companhias, cenários e arte próprios, sem copiar nada desses jogos.
