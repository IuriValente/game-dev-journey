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

---

## Definição consolidada do MVP (2026-12-20)
> Acrescentada a pedido do dono. **Onde esta seção divergir do texto acima, vale esta** (o texto acima fica como registro da ideia original e da visão de futuro).

- **Codinome:** Mayday Voxel
- **Gênero:** Simulação leve / estratégia de decisão em 3D (voxel art)
- **Engine:** Unity 6
- **Plataforma inicial:** PC (Windows, 1920x1080)
- **Aeronave:** Guarani G-180 (original, ver `arte/avioes/aviao-01.md`), sem marcas reais

### Conceito e pilares
Uma emergência curta, em que o jogador precisa decidir rápido e voar bem.
1. **Decisão sob pressão**
2. **Física legível** (dá para entender por que deu certo ou errado)
3. **Ciclo curto e repetível** (2 a 4 minutos, reinício rápido)

### Loop principal
Briefing relâmpago (5 s) → falha disparada → gerenciar e escolher (pista principal no limite **ou** área alternativa) → toque e frenagem (*flare*) → avaliação por telemetria → reinício imediato.

### Diretriz de realismo
Simulação técnica acessível por teclado, sem "avião de papel". Os números são calibrados pelo agente `fisica-voo`.
- A razão de planeio (L/D) cai bastante fora da melhor velocidade de planeio (**Vbg**).
- Curvas custam energia e aumentam a velocidade de estol (**Vs**) pelo fator de carga n = 1/cos(phi).
- **Estol real:** pré-estol (alerta e vibração leve), perda abrupta de sustentação, queda de nariz (e tendência de queda de asa em assimetria). Só se recupera empurrando o nariz para baixo, sacrificando altitude.
- **Efeito solo** curto (altura proporcional à envergadura) e **flare** preciso: cedo demais, flutua e estola; tarde demais, quebra o trem de pouso.
- **Flaps em 3 posições** (recolhido, parcial, total), com troca real entre sustentação, velocidade de toque e arrasto.
- **HUD limpo, sem guia ou mira de impacto:** velocímetro com faixas de Vs e Vbg, altímetro, variômetro, indicador de flaps e alerta de pré-estol.

### Recorte do MVP (Fase 4)
- **1 pane:** perda total de motor (corte seco de empuxo em cruzeiro baixo). O arrasto da hélice girando livre (*windmilling*) ou parada será calibrado por `fisica-voo`.
- **1 aeronave:** Guarani G-180.
- **1 cenário:** corredor aberto, altitude inicial sem margem confortável, pista principal no limite do alcance, clareira lateral alternativa e obstáculos simples nas cabeceiras.
- **Câmera:** externa, em 3ª pessoa.
- **Controles (teclado):**

| Tecla | Ação |
|---|---|
| W/S ou setas cima/baixo | Arfagem (nariz) |
| A/D ou setas esquerda/direita | Rolagem (asas) |
| F / V | Avançar / recolher flaps (3 estágios) |
| Espaço | Freio após o toque |
| R | Reiniciar (em menos de 2 s) |
| Esc | Pausar |

- **3 desfechos rígidos e determinísticos:** Pouso Seguro, Pouso Brusco (Danificado) e Falha (Impacto).
- A pontuação (10.000 pontos e estrelas) continua: o desfecho decide o resultado e a nota detalha.
- O que o protótipo já tem (controle PS4, cabine, destruição) **continua no código**, mas não é exigido para o MVP sair.

### MVP (Fase 4) x Fase 5+
| Tema | MVP (Fase 4) | Fase 5+ |
|---|---|---|
| Aeronaves | 1 (Guarani) | Várias |
| Panes | Perda total de motor | Fogo e outras panes |
| Clima e navegação | Ar calmo | Vento, turbulência, glissada |
| Câmera | Externa, 3ª pessoa | Cabine em 1ª pessoa |
| Destruição | Desfecho calculado | Destruição visual em voxel |
| Áudio | Só o essencial (alerta de pré-estol) | Catálogo completo de sons CC0 |
| Dados | Sem replay | Save e replay |
| Testes | EditMode | PlayMode e perfis comparativos |

### Critérios de saída do MVP
- [ ] Loop completo, com reinício em menos de 2 s.
- [ ] Os 3 desfechos saem de forma consistente.
- [ ] Sente-se claramente a perda de energia fora da Vbg e em curvas fechadas.
- [ ] Física e avaliação do toque em **C# puro** (fora de MonoBehaviour), com testes EditMode ("manual x jogo").
- [ ] Build Windows estável a 60 FPS em 1920x1080 no Dell G15 (i5-13450HX, RTX 3050 6 GB, 16 GB de RAM).
- [ ] Pelo menos 1 bug real ou calibração documentada no `diario.md`.
