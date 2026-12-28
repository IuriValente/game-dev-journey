# Física de voo — Guarani G-180, Alvorada A-160 (asa alta) e Carcará X-9

> Escrito pelo agente `fisica-voo`. Guarani: ficha `docs/arte/avioes/aviao-01.md` (seção 6). Asa alta e Carcará: **seção 6** abaixo (dados do fabricante do avião de referência).
> **Cada avião tem a sua física** desde 2026-12-20: as fichas ficam em `Assets/Scripts/Core/Data/AircraftCatalog.cs` e o menu de aviões aplica a escolhida.
> **Legenda de origem:** **MAN** = número do manual (ou de uma fonte direta); **CALC** = calculado a partir do manual; **EST.** = estimativa de engenharia (ajustável jogando); **SIMPL.** = simplificação de propósito.
> Unidades no código: sempre SI (m, kg, s, N). Nós e pés aparecem só aqui.

## 1. Onde ajustar (um lugar para cada coisa)

| O quê | Arquivo | Seção |
|---|---|---|
| Ficha de cada avião (asa alta e Carcará) | `Assets/Scripts/Core/Data/AircraftCatalog.cs` | uma função por avião, cada número com a origem ao lado |
| Avião padrão = Guarani (massa, asa, arrasto, motor) | `Assets/Scripts/Core/Data/AircraftSpecs.cs` | "Massa e geometria", "Aerodinâmica", "Motor e hélice" |
| Rodas, freio, trem fixo/recolhível, efeito solo | `AircraftSpecs.cs` | "Rodas, freios e trem", "Efeito solo" |
| **Comandos** (o "peso" do avião) | `AircraftSpecs.cs` | **"Comandos em voo (ajuste aqui)"** e "Estol" |
| Freio aéreo | `AircraftSpecs.cs` | "Freio aéreo (botão F / L1)" |
| Vento e turbulência | `Assets/Scripts/Core/WindSettings.cs` (aparece no Inspector do `AircraftController`, seção "Vento") | todos os campos |

A cena não usa arquivo de dados (`definition` vazio): o `PlaneSelector` monta o avião escolhido e chama `AircraftController.ApplySpecs(AircraftCatalog.Create(n))` no `Awake` (ele roda antes dos outros scripts). Atenção: se uma fase (`MissionDefinition.aircraft`) tiver um arquivo de avião ligado, ele **substitui** a ficha do menu. Para testar outros números sem programar, crie um arquivo pelo menu **Aviao > Criar dados padrao** e arraste-o para o `AircraftController`.

## 2. As fórmulas, em palavras simples

- **Pressão do vento na asa:** `q = ½ · ρ · V²`, onde V é a velocidade **em relação ao ar** (velocidade sobre o chão menos o vento). ρ = 1,225 kg/m³ (atmosfera padrão ao nível do mar).
- **Sustentação:** `L = q · S · CL`. O CL cresce em linha reta com o ângulo de ataque até o **CLmax = 1,6** a 15°. Depois cai (estol).
- **Arrasto:** `D = q · S · CD`, com `CD = CD0 + k · CL²` (parasita + induzido) e mais uma parcela de "placa plana" depois de 12°.
  - CD0 = 0,027 (limpo) + 0,007 (trem) = **0,034** (ficha: trem fixo); +0,012 com a **hélice em molinete** (motor parado); +0,07 com o **freio aéreo**.
  - k = 1/(π · e · AR) = 1/(π · 0,75 · 7,4) = **0,057**.
- **Empuxo (hélice de passo fixo):** `T = mín(η(V) · P / V ; T_estático)`. P = 134 kW; T_estático = 2.900 N; η vai de 0,58 (até 38 m/s) a 0,80 (a partir de 60 m/s). Por isso o empuxo **cai** com a velocidade.
- **Estol:** `Vs = √(2 · peso / (ρ · S · CLmax))` = 25,2 m/s (90 km/h) a 1.000 kg.
- (Os números acima são do Guarani. Os do asa alta e do Carcará estão na seção 6; as fórmulas são as mesmas.)
- **Efeito solo (novo):** perto do chão o arrasto induzido é multiplicado por `φ = (16h/b)² / (1 + (16h/b)²)` (McCormick), com h = altura da asa e b = envergadura. Asa do Guarani a 0,9 m do chão: −36% de arrasto induzido. Resultado: o avião **flutua** na arredondada e "não quer pousar" se chegar rápido. A altura é medida com um raio para baixo (chão ou telhado). Ajuste: `groundEffectStrength` (1 = fórmula completa, 0 = desligado).
- **Rodas e freio (novo):** desaceleração = `μ · (g − L/m)`: o atrito depende do **peso que está nas rodas**. Logo após o toque a asa ainda sustenta e o freio "pega" pouco; ele melhora conforme o avião desacelera. μ de rolagem = 0,02 (asfalto, livro-texto); μ do freio é **calibrado pela corrida de pouso do manual** de cada avião. Antes eram 0,5 e 5 m/s² fixos.
- **Trem fixo (novo):** Guarani e asa alta têm trem fixo, como os reais: o botão do trem não faz nada e o HUD mostra "Trem: FIXO". Só o Carcará recolhe o trem.

### Comandos (`Core/HandlingModel.cs`)
- **Profundor pede ângulo de ataque, não giro.** Manche solto = 7,1° (o avião "fica sozinho" no melhor planeio, 36,5 m/s). Manche todo para trás = 22° (21° asa alta, 24° Carcará), **bem acima do estol**: devagar, puxar tudo e segurar estola o avião. Rápido (acima de 1,3 × a velocidade de estol), a **proteção de estol** para o manche 1,5° antes (seção 7). Todo para frente = −6°.
  O nariz funciona como uma mola com amortecedor: a mola cresce com V² e o amortecedor com V. Em baixa velocidade o comando fica **mole e lento**; em alta, firme.
- **Aileron pede taxa de rolagem proporcional à velocidade:** 28°/s a 100 kt (51,4 m/s), 14°/s perto do estol. Chega na taxa em ~0,3 s a 100 kt e mais devagar em baixa velocidade.
- **O avião não nivela as asas sozinho.** Só o **diedro** levanta a asa baixa quando o avião derrapa. A ajuda artificial (`autoLevel`) existe, mas vale **0** (o protótipo usava 0,6).
- **Leme pede derrapagem** (11° com o leme todo); o "cata-vento" alinha o nariz com o vento relativo.
- **Estol:** o nariz cai sozinho (2 rad/s² com o estol completo), os ailerons quase não funcionam e **uma asa cai**. Detalhes, parafuso e recuperação na **seção 7**.
- **No chão** (roda do nariz e rotação) continua **igual ao protótipo** (SIMPL.).

### Freio aéreo
- Abre e fecha em 1,5 s (sem tranco). Aberto: CD0 +0,07 e CL ×0,97.
- Resultado: no planeio a descida **dobra** (3,6 → 7,2 m/s) e o estol sobe só ~1,5%.
- **Alternar, não segurar.** No controle os dois polegares e os gatilhos já estão ocupados na aproximação; segurar L1 junto seria desconfortável. Num avião real a alavanca também fica onde o piloto a deixa. O HUD mostra o estado para o jogador não esquecer o freio aberto.
- O Guarani real **não tem freio aéreo**; esta é uma escolha de jogo (pedido do dono). Os números imitam os freios aéreos vendidos para monomotores (o fabricante diz que eles "dobram a razão de descida").

### Vento e turbulência (`Core/WindModel.cs`)
- **Vento médio:** direção e força constantes, **mais fraco perto do chão** (perfil logarítmico da camada-limite, rugosidade de 0,03 m = campo aberto). Padrão: **de 330°, 7 m/s (25 km/h) a 6 m de altura**. Na pista (que aponta para 0°) isso dá ~6 m/s de frente e ~3,5 m/s de través vindo da esquerda (o manual demonstra até 8,7 m/s de través).
- **Rajadas:** **modelo Dryden de baixa altitude (MIL-F-8785C)**, o mesmo usado em simuladores de engenharia:
  - intensidade vertical σw = 0,1 × vento a 20 ft (= 0,7 m/s no padrão);
  - horizontal σu = σw / (0,177 + 0,000823·h[ft])^0,4, ou seja, **mais forte perto do chão** (~2× a 3 m);
  - tamanho das rajadas: Lw = h e Lu = h / (0,177 + 0,000823·h)^1,2 (ft);
  - **rolagem por rajada** (uma asa recebe mais vento que a outra) pelo espectro de rolagem do Dryden.
- **Suave e determinístico:** em vez de sortear um número a cada quadro, cada rajada é uma **soma de 12 senos** com frequências e fases sorteadas **uma vez** a partir da **semente**. O avião "atravessa" esse campo de vento. Mesma semente = mesmas rajadas.
- **Rajadas menores que 4 envergaduras (~43 m) são cortadas.** A asa "mede a média" ao longo da envergadura, e isso evita o tremor.
- **Prédios:** a turbulência aumenta perto deles (até 2× colado no prédio, sumindo a 2 alturas do prédio). SIMPL.: não simula a esteira do lado de trás do prédio.
- O **velocímetro mostra a velocidade do ar** e o HUD mostra o vento: `Vento: 330° 25 km/h (frente-esq.)`.

## 3. Tabela "manual × jogo"

Medido com os testes `Assets/Tests/EditMode/FlightValidationTests.cs` (simulação com passo fixo de 0,02 s).

| Item | Manual / ficha | Origem | Jogo | Erro | Tolerância |
|---|---|---|---|---|---|
| Estol limpo, 1.000 kg | 25,1 m/s (49 kt) | CALC | 25,2 m/s | +0,3% | ±5% |
| Estol limpo, 1.157 kg | 25,7 m/s (50 KIAS) | MAN | 27,1 m/s | +5,3% | ±10% (a ficha explica: o velocímetro real "mente" perto do estol) |
| Melhor planeio (manche solto) | 36,5 m/s (71 kt) | MAN ×0,93 | 36,0 m/s | −1,3% | ±5% |
| Razão de planeio (hélice em molinete) | 9,6:1 | CALC (fontes: 9 a 10) | 10,1:1 | +5% | ±10% |
| Descida no planeio | 3,8 m/s (750 ft/min) | CALC | 3,6 m/s | −5% | ±10% |
| Subida, 1.157 kg, Vy | 3,4 m/s (667 ft/min) | MAN | 3,5 m/s | +3% | ±15% |
| Subida, 1.000 kg | ~4,3 m/s | EST. | 4,8 m/s | +11% | (sem teste) |
| Velocidade máxima nivelada | ~67 m/s (130 kt) | CALC | 66,9 m/s | 0% | ±10% |
| Taxa de rolagem a 100 kt | 25 a 30°/s | EST. | 28°/s | — | faixa |
| Taxa de rolagem perto do estol | ~15°/s | EST. | 14,2°/s | −5% | ±20% |
| Perda de altura no estol (puxar e segurar) | 30 a 60 m | EST. (escola de voo) | ~55 m | — | 30 a 90 m |
| Freio aéreo: descida no planeio | ~2× | fabricante (catálogo) | 2,0× | 0% | ±25% |
| Corrida de pouso, freio total, 1.157 kg, toque a 45 kt | 280 m (920 ft) | MAN | 280 m | 0% | ±20% (μ do freio calibrado por este número) |

Também testado: manche solto volta ao ângulo de trimagem; o comando é mais lento em baixa velocidade; nada vira NaN com velocidade zero, ângulos extremos ou passo de tempo variável; vento de frente não muda a velocidade do ar, mas encurta o planeio sobre o chão.

## 4. Antes × depois (o que o jogador sente)

| Número | Protótipo | Agora | Efeito |
|---|---|---|---|
| Massa / asa | 1.100 kg / 16 m² | 1.000 kg / 15,8 m² | ficha |
| CLmax / k / CD0 com trem | 1,7 / 0,085 / 0,031 | 1,6 / 0,057 / 0,034 | ficha |
| Arrasto da hélice em molinete | +0,004 | +0,012 | motor parado "freia" mais |
| Potência / empuxo estático | 100 kW (η = 1) / 3.500 N | 134 kW (η 0,58 a 0,8) / 2.900 N | empuxo cai com a velocidade |
| Rolagem máxima | 90°/s (já a ~145 km/h) | 28°/s a 185 km/h, 14°/s a 94 km/h | **~3× mais lento** |
| Nivelamento automático | 0,6 | 0 | **asas não voltam sozinhas** |
| Arfagem | giro de até 40°/s | pede ângulo de ataque (mola + amortecedor) | **puxar tudo estola** |
| Estol | só perdia sustentação | nariz cai, aileron fraco, asa cai | castiga o abuso |
| Vento | nenhum | 330°/7 m/s + turbulência Dryden | rajadas e gradiente na final |

## 5. O que é simplificação e o que ainda falta para ficar fiel

Simplificado de propósito:
- Asas e comandos são um modelo "de aceleração angular" calibrado (mola, amortecedor, taxa), e não forças de cada superfície. Em troca, ele é estável e fácil de ajustar.
- Sem guinada adversa do aileron, sem efeito da hélice (torque, P-factor e esteira no leme).
- Turbulência de prédio sem esteira direcional; vento médio sem mudança de direção com a altura.
- Dryden: só o modelo de baixa altitude (até 1.000 ft; acima disso usa o valor de 1.000 ft).
- No chão, arfagem e roda do nariz iguais ao protótipo.

Falta para ficar fiel (fora do escopo desta tarefa):
1. ~~Flaps~~ **feito** (2026-12-22): seção 8.
2. ~~Efeito solo~~ **feito** (2026-12-20): McCormick, só no arrasto induzido (o aumento de CL perto do chão ficou de fora).
3. ~~Freios e rolagem no chão~~ **feito** (2026-12-20): atrito × peso nas rodas, calibrado pela corrida de pouso do manual.
4. **Parafuso** (estol com leme cruzado virar giro contínuo) e recuperação com leme oposto.
5. **Limite estrutural de carga** (+3,8 g): hoje dá para puxar ~4 g a 50 m/s sem dano.
6. ~~Trem fixo~~ **feito** (2026-12-20): Guarani e asa alta não recolhem o trem.
7. Densidade do ar com a altitude, hélice parada (sem molinete), buzina de estol 5 a 10 kt antes e tremor (buffet).
8. Conferir no manual escaneado: deflexões dos comandos, taxa de rolagem e faixa de CG (a ficha marca como EST.).
9. **Limite de carga por avião** (Carcará +7 / −3,5 g, FAB): o Carcará a 160 m/s consegue puxar ~11 g sem quebrar. Falta dano por excesso de g (mexe no `DamageSystem`).
10. **Velocímetro da cabine** vai até 300 km/h: o Carcará planeia a ~270 e chega a ~570 km/h (o número digital mostra certo; o ponteiro para no fim). Tarefa do `interiores-cabine`.
11. **Som do motor** é o mesmo (pistão) nos três; o Carcará é turboélice (assobio de turbina). Tarefa do `audio`.
12. **Decolagem do Carcará** não foi validada (as fases começam no ar): o modelo dá ~450 m de corrida; o ensaio em voo mediu 800 m com 86% de torque num protótipo.

## 6. Fichas por avião (dados do fabricante)

**Legenda:** **FAB** = publicado pelo fabricante (site oficial ou manual/POH); **ENSAIO** = ensaio em voo publicado por revista técnica; **SEC.** = fonte secundária (enciclopédia, base de dados); **CALC** = conta feita a partir dos anteriores; **EST.** = estimativa de engenharia. **Confiança:** alta (FAB/POH), média (ENSAIO, SEC.), baixa (EST.).

Os números desta seção são da configuração **limpa** (flap recolhido). Os flaps estão na seção 8.

### 6.1 Alvorada A-160 (asa alta) — referência: Cessna 172S Skyhawk (Textron Aviation)

O avião do jogo tem desenho próprio; o 172S é a referência da classe (asa alta, 4 lugares, trem fixo, 180 hp). Peso do jogo **1.050 kg** (EST.: vazio 762 + 2 pessoas 160 + ~128 kg de gasolina).

| Dado | Valor real | Origem / confiança | No jogo |
|---|---|---|---|
| Envergadura / área da asa | 11,00 m / 16,17 m² (174 sq ft) | FAB [site Textron](https://cessna.txtav.com/en/piston/cessna-skyhawk) — alta | idem; AR 7,48 (CALC) |
| Peso vazio / máximo | 762 / 1.157 kg | FAB — alta | 1.050 kg (EST.) |
| Motor / hélice | Lycoming IO-360-L2A, 180 hp; McCauley bipá de passo fixo | FAB — alta | 134 kW; empuxo estático 2.800 N (EST.) |
| Estol flaps em cima / baixados | 53 / 48 KCAS a 1.157 kg | POH ([cópia em befa.org](https://www.befa.org/wp-content/uploads/2019/12/POH-Cessna-172S.pdf)); 48 KCAS também no site FAB — alta | CLmax 1,54 (CALC do 53 KCAS) |
| Melhor planeio | 68 KIAS a 1.157 kg; ~1,5 NM por 1.000 ft (≈ 9,1:1) | POH via [FlyAway Simulation](https://flyawaysimulation.com/ask/answers/cessna-172-best-glide-speed/) e regra das escolas — média | k = 0,0586 (e = 0,73) e CD0 = 0,051 com molinete (CALC) |
| Vx / Vy / Va / Vno / Vfe | 62 / 74 / 105 / 129 / 110 (85 flaps cheios) KIAS | POH (SEC. que reproduz a tabela) — média | só informativos |
| Vne | 163 KIAS (302 km/h) | FAB — alta | informativo |
| Subida | 730 ft/min (3,71 m/s), nível do mar, peso máximo | FAB — alta | η da hélice 0,60 em baixa (EST., calibrado) |
| Cruzeiro máximo | 124 KTAS | FAB — alta | CD0 0,039 (CALC); η alta 0,80 (EST.) |
| Corrida de pouso | 575 ft (175 m) | FAB — alta | μ do freio 0,15 (CALC) |
| Inércias (Ixx/Iyy/Izz) | 1.285 / 1.825 / 2.667 kg·m² | literatura clássica (Roskam) — média | idem |
| Comandos e estol | — | EST.: rolagem 25°/s a 100 kt; mais efeito diedro (asa alta); estol manso | — |
| Freio aéreo | o real **não tem** | escolha de jogo (mesma regra do Guarani: ~dobra a descida) | +0,10 de CD0 |

### 6.2 Carcará X-9 — referência: Embraer EMB-314 / A-29 Super Tucano

Configuração de **treino**, sem armas nem tanques. Peso do jogo **4.000 kg** (EST.: vazio 3.200 + tripulação ~200 + ~600 kg de querosene; o ensaio da Flight decolou com 4.155 kg incluindo 300 kg de equipamento de teste).
**Sobre as fontes:** o site e os folhetos da Embraer (defense.embraer.com, embraer.com/media) **bloqueiam leitura automática** (erro 403), então os números "do fabricante" vieram de quem os reproduz: Jane's 2010–2011 (citada na [Wikipedia](https://en.wikipedia.org/wiki/Embraer_EMB_314_Super_Tucano)) e a SNC, parceira da Embraer nos EUA. O comportamento em voo veio do [ensaio em voo da Flight International (2002)](https://flightglobal.com/flight-test-embraer-emb-314-super-tucano-amazon-warrior/42032.article). Vale conferir no folheto oficial ([PDF da Embraer](https://www.embraer.com/media/bwqlipfq/a-29-super-tucano-brochure-english.pdf)) abrindo no navegador.

| Dado | Valor real | Origem / confiança | No jogo |
|---|---|---|---|
| Envergadura / área / perfil | 11,14 m / 19,4 m² / NACA 63A415 (raiz) | FAB via Jane's — alta | AR 6,40 (CALC) |
| Peso vazio / máximo | 3.200 / 5.400 kg | FAB via Jane's e SNC — alta | 4.000 kg (EST.) |
| Motor | P&WC PT6A-68C, 1.196 kW (1.600 shp) | FAB — alta | 1.196 kW |
| Hélice | Hartzell 5 pás, 2,39 m, velocidade constante, **embandeira** | FAB via Jane's — alta | molinete +0,002 (hélice embandeirada, EST.) |
| Velocidade máxima / cruzeiro | 590 km/h (320 kt) / 520 km/h (280 kt) | FAB via Jane's; SNC: 320 KIAS máx. nivelada — média (altitude não informada) | CD0 0,020 e η 0,85 (EST., calibrados) |
| Subida | 16,4 m/s (3.230 ft/min) | FAB via Jane's — média (peso não informado) | η 0,63 a 50 m/s (EST., calibrado) |
| Estol | limpo: 94 kt a 4.065 kg (ensaio); 80 kt (Jane's) e 83 KCAS (SNC) provavelmente com flaps | ENSAIO — média | CLmax 1,43 (CALC do ensaio) |
| Limite de carga | +7 / −3,5 g | FAB via Jane's e SNC — alta | **ainda não aplicado** (pendência 9) |
| Vmo | 320 KIAS | SNC — média | informativo |
| Rolagem | giro completo a 200 kt em menos de 3 s | ENSAIO — média | 140°/s a 200 kt (EST.); giro em ~2,8 s |
| Estol (comportamento) | aviso a 100 kt, estol a 94 kt, balanço de asa ±10°, recupera soltando o manche | ENSAIO — média | queda de asa 1,0 rad/s² (EST.) |
| Pane: circuito de pouso sem motor | 120 kt a 2.000 ft, 110 kt na final, 100 kt na cabeceira (com flaps) | ENSAIO — média | serve de conferência (ver abaixo) |
| Freio aéreo | ventral (o real tem) | SEC. (relato de piloto) — média | +0,035 de CD0 (EST.) |
| Pouso / decolagem | ~860 m / ~900 m (sem condições informadas) | SEC. (aerocorner) — baixa | corrida ~470 m a partir de 100 kt; μ do freio 0,25 (EST.) |
| Melhor planeio | **não achei dado oficial** | — | CALC: ~145 kt, **13,5:1** limpo; ~10:1 com o trem baixado |

**Conferência do planeio:** com o trem baixado o modelo dá o melhor planeio perto de 125 kt e ~10:1, perto dos 120 kt do circuito de pane do ensaio (que baixa o trem antes da final). Limpo, ~145 kt e 13,5:1.
**Por que o empuxo cai com a velocidade na subida:** com empuxo constante (só o teto), a oscilação lenta de velocidade e altura (fugoide) **crescia sem parar** numa subida forte de manche solto (testado: 37 a 110 m/s em 4 minutos). Com potência constante (empuxo = η·P/V, como uma hélice de velocidade constante) ela amortece. O teto de 12.500 N só vale abaixo de ~60 m/s.

### 6.3 Tabela "manual × jogo" dos três aviões

Medido por `Assets/Tests/EditMode/AircraftCatalogTests.cs` (passo fixo de 0,02 s; planeio e subida: média de 100 s depois de 150 s, para a fugoide não atrapalhar).

| Item | Avião | Referência | Origem | Jogo | Tolerância |
|---|---|---|---|---|---|
| Estol limpo, 1.157 kg | Asa alta | 27,3 m/s (53 KCAS) | POH | 27,3 m/s | ±5% |
| Estol limpo, 4.000 kg | Carcará | 48,0 m/s (94 kt a 4.065 kg) | ENSAIO | 48,1 m/s | ±5% |
| Planeio, 1.157 kg | Asa alta | 68 KIAS (35,0 m/s), 9,1:1 | POH | 34,9 m/s, 9,1:1 | ±5% / ±10% |
| Planeio limpo | Carcará | ~74,5 m/s, 13,5:1 | CALC | 74,1 m/s, 13,5:1 | ±5% / ±10% |
| Subida, 1.157 kg | Asa alta | 3,71 m/s (730 ft/min) | FAB | 3,81 m/s | ±15% |
| Subida, 4.000 kg | Carcará | 16,4 m/s | FAB (Jane's) | 15,3 m/s | ±15% |
| Velocidade máxima | Asa alta | 63,8 m/s (124 kt) | FAB | 63,1 m/s | ±10% |
| Velocidade máxima | Carcará | 163,9 m/s (590 km/h) | FAB (Jane's) | 159,5 m/s (574 km/h) | ±10% |
| Corrida de pouso | Guarani | 280 m | MAN | 280 m | ±20% |
| Corrida de pouso | Asa alta | 175 m | FAB | 172 m | ±20% |
| Corrida de pouso, de 100 kt | Carcará | ~400 a 700 m | EST. | 472 m | faixa |
| Giro de 360° a 200 kt | Carcará | < 3 s | ENSAIO | ~2,8 s | 2 a 3 s |
| Rolagem a 70 m/s | todos | — | — | Guarani 38°/s, asa alta 34°/s, Carcará 95°/s | Carcará > 2× |

Também testado para cada avião: puxar o manche todo e segurar estola e perde altura; nada vira NaN com velocidade zero, ângulos extremos ou passo de tempo variável; o Carcará é mais de 2× mais rápido, rola mais de 2× mais rápido e sobe mais de 3× mais rápido que os outros dois (e, em troca, estola quase 2× mais rápido); só o Carcará recolhe o trem; o limite de "toque rápido no mato" acompanha o estol de cada avião (1,23 × Vs: Guarani 31 m/s, asa alta 32 m/s, Carcará 59 m/s).

**O que muda para o jogador:** a fase nunca começa abaixo da velocidade de planeio do avião (monomotores a 140 km/h, como antes; Carcará a ~270 km/h). O Carcará precisa de uma aproximação longa e rápida (~225 km/h sem flaps), corre ~450 m no chão e planeia longe só com o **trem recolhido** (baixar cedo encurta o alcance em ~25%). Os dois monomotores flutuam mais perto do chão (efeito solo) e freiam pouco logo após o toque.

## 7. Estol, queda de asa e parafuso (2026-12-20)

Pedido do dono: o estol estava fácil demais de recuperar. Agora a asa cai, o avião pode entrar em **parafuso** e sair dele exige o procedimento certo. Código: `Core/HandlingModel.cs` (termos novos), `Core/Data/AircraftSpecs.cs` (cabeçalho "Parafuso"), valores por avião em `AircraftCatalog.cs`. Testes: `Assets/Tests/EditMode/StallSpinTests.cs` com o simulador 3D `FlightSim3D.cs` (mesmas contas do `AircraftController`).

### Como funciona (em palavras simples)
- **Aviso de estol** (buzina e luz do painel) toca **antes** do estol: alguns graus de ângulo de ataque antes do ângulo de estol (`stallWarningMarginDeg`). No HUD aparece "ESTOL" (amarelo) quando estolado e "PARAFUSO" (vermelho, piscando) no parafuso. O tremor da câmera **não** foi aumentado (`CameraFeel.Comfort` continua 0,3).
- **Queda de asa:** passando o ângulo de estol, uma asa cai (forte nos 2 primeiros graus). O lado é o da derrapagem (leme), da rajada ou, sem nada disso, o do torque da hélice (`stallWingDropBias`, para a esquerda). **Quem segura a asa é o leme**, não o aileron: estolado, o aileron quase não funciona (Guarani 10%, asa alta 40%) e no Carcará **reverte** (−30%: tentar levantar a asa com aileron piora).
- **Autorrotação:** estolada, a asa que desce tem mais ângulo de ataque e estola mais, então o giro se alimenta sozinho até a taxa de parafuso (`spinAutorotation`, `spinRateDegS`). O giro é em torno da trajetória (que no parafuso é quase vertical), não do eixo do avião.
- **Profundor "na sombra":** no parafuso desenvolvido o profundor perde força (`spinElevatorBlanking`) e o giro segura o nariz alto (`spinAlphaDeg`). Por isso **soltar o manche não tira do parafuso**: primeiro o leme contrário tem que diminuir o giro.
- **Leme no parafuso** (`spinRudderPower`): a favor do giro aprofunda; contra o giro é o que tira o avião.
- **Arrasto depois do estol** passou de CD = sen²α para **1,8·sen²α** (asa atravessada no vento tem CD ~1,8). Isso deixa a descida do parafuso perto dos 40 a 60 m/s típicos (antes passava de 90 m/s). Não muda nada abaixo de 12° de ângulo de ataque.
- **Longe do estol nada muda:** todos os termos novos valem zero abaixo de (ângulo de estol − 8°) ou sem giro perto da taxa de parafuso (testado).
- **Manche todo atrás** agora pede 21° / 22° / 24° (antes 17° a 19°): devagar, puxar tudo estola o avião. Rápido, vale a proteção abaixo.

### Proteção de estol em alta velocidade (AJUDA ao jogador, 2026-12-22)
Pedido do dono: o avião estolava e entrava em parafuso mesmo rápido (Carcará entre 230 e 290 km/h, com estol a 173).

- **Real × jogo:** no avião real a asa estola por **ângulo**, não por velocidade: puxar forte rápido também estola ("estol acelerado"). A ajuda tira isso de propósito. `stallLimiterStrength = 0` devolve o comportamento real.
- **Como age:** até 1,1 × Vs não age. Entre 1,1 e 1,3 × Vs entra aos poucos. Acima de 1,3 × Vs o manche todo atrás pede no máximo o ângulo de estol − 1,5° (Guarani 13,5°, Alvorada e Carcará 14,5°). Até esse ponto o manche responde igual; só o fim do curso deixa de pedir mais.

| | Guarani | Alvorada | Carcará |
|---|---|---|---|
| Velocidade de estol (Vs) | 91 km/h | 94 km/h | 173 km/h |
| Ajuda inteira acima de 1,3 × Vs | ~118 km/h | ~122 km/h | ~225 km/h |

- **Parafuso falso corrigido:** rápido, girar de aileron e puxar já contava como parafuso 8° antes do estol, e isso levava o nariz para o estol. Agora, rápido, só conta colado no estol (`SpinFraction`).
- **Já em parafuso:** com a asa estolada e girando, a ajuda sai. Os números do parafuso não mudaram e soltar tudo continua não bastando no Guarani e no Carcará. A partir do mesmo parafuso, o procedimento perde 412 / 453 / 505 m (antes 411 / 453 / 491; Guarani / Alvorada / Carcará).
- **O que muda na prática:** o estol começa mais devagar. No Carcará, a entrada de teste chega ao procedimento com 0,9 × Vs em vez de 1,1 e a recuperação gasta ~775 m (antes ~490), porque falta velocidade. O Alvorada, com manche e leme segurados, sai sozinho do giro e vira espiral. O Guarani sai do giro rápido (~1,5 × Vs) e puxar tudo cedo já não o estola de novo; o Carcará, que sai devagar, ainda estola.
- **Lado negativo:** manche todo à frente pede −6°, longe do estol: nada mudou. **Cauda arrancada:** o profundor fraco não chega ao limite: nada mudou.
- **Carga (G) no Carcará:** puxando tudo a 3 × Vs (~520 km/h), o pico caiu de 8,9 para 6,9 g. A ~570 km/h ainda passa do limite de 7 g (8,3 g; antes 10,8). Como o avião não estola mais, ele fica mais tempo no limite: 4,5% de dano em 10 s (antes 2,4%). A ajuda **não** limita G.

Ajuste em `AircraftSpecs.cs`, "Protecao de estol em alta velocidade": `stallLimiterStrength`, `stallLimiterMarginDeg`, `stallLimiterOffSpeedRatio`, `stallLimiterFullSpeedRatio` (iguais nos três aviões; 1,1 e 1,3 são EST. de jogo). Testes: `StallLimiterTests.cs`.

### Como recuperar (o que o jogador faz)
1. **Motor em marcha lenta** (potência piora o parafuso).
2. **Leme todo contra o giro** (L2/R2 no controle, Q/E no teclado) e **manche um pouco à frente**. Aileron neutro.
3. Quando o giro **parar**, leme neutro: o avião está mergulhando.
4. **Puxar com suavidade** até nivelar, e só então dar potência. **Puxar tudo cedo = estol secundário** (o avião estola de novo e volta a girar).

### Números (EST. = estimativa de jogo; não há dado público de parafuso destes aviões)

| Parâmetro | Asa alta | Guarani | Carcará |
|---|---|---|---|
| Aviso antes do estol | 4° (POH 172: buzina 5 a 10 kt antes) | 3° | 2° (ENSAIO: buffet ~6 kt antes) |
| Aileron no estol | 40% | 10% | −30% (reverte) |
| Queda de asa (rad/s²) | 1,0 | 2,0 | 2,0 |
| Taxa de parafuso (°/s) | 130 | 150 | 180 |
| Autorrotação (1/s) | 3 | 5 | 7 |
| Profundor perdido | 60% | 85% | 90% |
| Ângulo do parafuso | 35° | 45° | 50° |
| Força do leme no parafuso | 2,0 | 1,8 | 1,0 |

Medido pelos testes **antes da proteção de estol** (3.000 m, motor em marcha lenta, manche atrás até estolar e depois leme todo por 5 s; passo de 0,02 s):

| Ação depois da entrada | Asa alta | Guarani | Carcará |
|---|---|---|---|
| **Soltar tudo** | para em 1,2 s, perde ~480 m | **continua girando** (14 voltas em 60 s, −2.800 m) | **continua girando** (21 voltas, −3.800 m) |
| **Procedimento** | para em 0,5 s, perde ~450 m | para em 0,9 s, perde ~410 m | para em 1,8 s (1/3 de volta), perde ~490 m |
| **Puxar tudo cedo** | — (perdoa) | estol secundário, perde ~2.300 m | estol secundário, perde ~3.700 m |

**Real × jogo:** o Cessna 172 real é certificado na categoria utilitária e sai de um parafuso incipiente soltando os comandos, como aqui. No ensaio da Flight o A-29 também saiu de um parafuso soltando os comandos; **no jogo o Carcará é mais severo de propósito** (pedido do dono: o mais traiçoeiro). A perda de altura (~400 a 500 m com procedimento) é maior que a do real (~150 a 300 m por volta em monomotor leve), porque o modelo de rotação usa aceleração em vez de inércia (SIMPL.) e a saída do mergulho é feita com cuidado.

**Simplificações:** sem efeito giroscópico/inércia real nem parafuso invertido ou chato; o lado da queda sem derrapagem é sempre o esquerdo; a asa alta, com o manche e o leme segurados, faz uma espiral fechada de ~130°/s com ângulo de ataque perto do estol (não um parafuso "de livro").

## 8. Flaps (2026-12-22)

O flap é a parte de trás da asa que desce. A asa sustenta mais, o avião voa mais devagar sem estolar e desce mais íngreme, porque o arrasto cresce. Código: `Core/FlapSystem.cs` e `Core/Data/FlapStage.cs`; números por avião em `AircraftCatalog.cs`; testes em `FlapTests.cs`.

### Como funciona
- O flap muda quatro números do avião: CL máximo, ângulo de estol, ângulo de manche solto e arrasto. O resto do voo (proteção de estol, parafuso, efeito solo, freio nas rodas) usa as mesmas contas com esses números.
- **Recolhido, o voo é idêntico ao de antes**: o código usa a própria ficha limpa. Conferido com um voo gravado antes da mudança.
- **Sustentação:** a curva sobe inteira e o estol chega 0,5° a 2° mais cedo em ângulo, mas em velocidade menor.
- **Ao baixar, o avião "pula"** (sobe) e depois desacelera. No Archer real também: a dica é empurrar um pouco o manche.
- **No chão:** com flap a asa ainda alivia as rodas e o freio pega menos no começo. Mesmo assim o pouso fica mais curto.

### Acima da velocidade máxima do flap (Vfe)
O vento **empurra o flap de volta**: o ângulo cai com (Vfe/V)², porque a força nele cresce com ângulo × V². Desacelerou, ele volta ao estágio pedido. **Real × jogo:** no avião real passar da Vfe pode entortar o flap; aqui não há dano (escolha de jogo). O flap também não vira um freio forte em alta velocidade.

### A personalidade de cada avião

| | Guarani | Alvorada | Carcará |
|---|---|---|---|
| Acionamento | alavanca manual | motor elétrico | motor elétrico |
| Estágios | 10° / 25° / 40° | 10° / 20° / 30° | só um: 35° |
| Tempo até o fim | 1,5 s | 7 s | 5 s |
| Vfe (km/h) | 189 em todos | 204 / 157 / 157 | 278 |
| CL máximo (limpo → estágios) | 1,60 → 1,75 / 1,90 / 2,00 | 1,54 → 1,73 / 1,80 / 1,88 | 1,43 → 1,79 |
| Arrasto extra (CD0) | 0,008 / 0,025 / 0,055 | 0,012 / 0,035 / 0,065 | 0,055 |
| Estol antecipado (graus) | 0,5 / 1,2 / 2,0 | 0,5 / 1,2 / 2,0 | 2,0 |
| Manche solto (graus) | −0,3 / −0,9 / −1,7 | −1,6 / −2,6 / −3,4 | −2,1 |
| No jogo | rápido, "pula" na hora | lento, mas o que desce mais íngreme | tudo ou nada: pula muito |

### Origem
- **Guarani (Piper Archer):** ângulos, alavanca manual, 102 KIAS e estol de 45 KIAS = **MAN**; CL e arrasto = ficha 6.2 (CALC / EST.).
- **Alvorada (Cessna 172S):** ângulos, 110 / 85 KIAS e estóis a 1.157 kg (53 limpo, 50 com 10°, 48 KCAS com 30°) = **POH**; 20° = interpolado; arrasto = EST.
- **Carcará (Super Tucano):** flap elétrico de duas posições e estol de pouso a 84 kt = **ENSAIO**. **Não achei** ângulo, Vfe nem arrasto publicados: 35°, 150 kt e 0,055 são EST.
- Tempo de movimento, antecipação do estol e manche solto = EST. nos três.

### Medido nos testes (peso do jogo, motor parado, trem baixado, manche solto)

| Avião | Flap | Estol (km/h) | Manche solto (km/h) | Planeio | Descida (m/s) | Corrida, freio do manual | Corrida, freio do jogo | Desde 15 m de altura |
|---|---|---|---|---|---|---|---|---|
| Guarani | 0° | 90,6 | 131 | 9,6:1 | 3,8 | 311 m | 211 m | 458 m |
| | 10° | 86,6 | 119 | 9,0:1 | 3,6 | 294 m | 201 m | 431 m |
| | 25° | 83,2 | 109 | 7,9:1 | 3,8 | 269 m | 188 m | 389 m |
| | 40° | 81,0 | 104 | 6,6:1 | 4,4 | 244 m | 174 m | 344 m |
| Alvorada | 0° | 93,6 | 120 | 9,2:1 | 3,6 | 185 m | 118 m | 324 m |
| | 10° | 88,3 | 115 | 8,2:1 | 3,8 | 172 m | 111 m | 298 m |
| | 20° | 86,5 | 112 | 7,0:1 | 4,4 | 165 m | 108 m | 271 m |
| | 30° | 84,7 | 108 | 5,9:1 | 5,0 | 156 m | 104 m | 246 m |
| Carcará | 0° | 173,0 | 267 | 9,6:1 | 7,7 | 414 m | 256 m | 561 m |
| | 35° | 154,6 | 211 | 6,3:1 | 9,2 | 360 m | 230 m | 456 m |

"Desde 15 m" não conta o arredondamento antes do toque; serve para comparar, não como distância exata.

### Manual × jogo

| Item | Referência | Jogo | Tolerância |
|---|---|---|---|
| Estol Alvorada, 1.157 kg, 10° / 30° | 25,7 / 24,7 m/s (POH) | 25,7 / 24,7 m/s | ±5% |
| Estol Guarani, 1.157 kg, 40° | 23,1 m/s (MAN) | 24,2 m/s | ±10% |
| Estol Carcará, 4.065 kg | 43,2 m/s (ENSAIO) | 43,3 m/s | ±5% |
| Guarani, 40° a 33 m/s | 6,2:1 (ficha) | 6,2:1 | ±10% |
| Alvorada, pouso sem flap ÷ com flap | 1,35 (POH) | ~1,3 | ±20% |
| Carcará, final com flap | 100 a 110 kt (ENSAIO) | 114 kt de manche solto | 95 a 115,5 kt |
| Corrida Guarani / Alvorada, 1.157 kg, já com flap todo | 280 / 175 m | ~267 / ~174 m | conta à parte, sem teste |

### Fases
Nenhuma fase exige flap. Simulando em linha reta, de manche solto e com vento de frente, as cinco continuam alcançando a pista sem flap, e em todas existe um pouso com flap. Baixado cedo demais, o flap faz **não chegar** à pista: na fase 3 (a mais apertada) só dá para baixar tudo a uns 55 m de altura. Na fase 5 (Carcará) só o flap não basta em linha reta: precisa também do freio aéreo ou de curvas para gastar altura.

### Cuidados
- **Carcará:** baixar o flap a ~260 km/h e soltar o manche faz subir ~70 m e a velocidade cair a ~170 km/h, perto do estol (155). Empurre o manche ao baixar, ou desacelere antes.
- **Parafuso com flap** (proibido no 172S real): recolha o flap e faça o procedimento da seção 7. O Carcará com o flap baixado **não sai** do parafuso; recolhendo, perde ~830 m.
- **Simplificações:** os dois lados descem sempre juntos; o flap funciona sem motor (bateria); sem falha elétrica; sem limite de G menor com flap (o 172S real cai de 3,8 para 3,0 g).

## Fontes
- Ficha do avião: `docs/arte/avioes/aviao-01.md` (fontes reais citadas lá: AOPA, Plane & Pilot, RotatePilot, POH do Archer).
- Modelo Dryden (MIL-F-8785C, baixa altitude): [MathWorks — Dryden Wind Turbulence Model](https://www.mathworks.com/help/aeroblks/drydenwindturbulencemodelcontinuous.html) e [Wikipedia — Dryden Wind Turbulence Model](https://en.wikipedia.org/wiki/Dryden_Wind_Turbulence_Model). A fórmula do espectro de rolagem foi reconstruída a partir do texto da MathWorks (parte do texto veio truncado).
- Freios aéreos de monomotor: [AOPA — How it works: speed brakes](https://www.aopa.org/news-and-media/all-news/2016/october/flight-training-magazine/how-it-works-speed-brakes) e [AOPA — Lowdown on Go Down](https://www.aopa.org/news-and-media/all-news/2005/august/pilot/lowdown-on-go-down) (dado do fabricante: "dobra a razão de descida").
- Asa alta (Cessna 172S): [Textron Aviation — Cessna Skyhawk, especificações](https://cessna.txtav.com/en/piston/cessna-skyhawk); [POH 172S (cópia em befa.org)](https://www.befa.org/wp-content/uploads/2019/12/POH-Cessna-172S.pdf); [FlyAway Simulation — velocidade de planeio do 172](https://flyawaysimulation.com/ask/answers/cessna-172-best-glide-speed/).
- Carcará (Super Tucano): [Wikipedia — EMB 314 (dados da Jane's 2010–2011)](https://en.wikipedia.org/wiki/Embraer_EMB_314_Super_Tucano); [Flight International — ensaio em voo (2002)](https://flightglobal.com/flight-test-embraer-emb-314-super-tucano-amazon-warrior/42032.article); [SNC — A-29](https://sncorp.com/capabilities/a-29-super-tucano) (estol 83 KCAS, +7/−3,5 g, 320 KIAS); [Aerocorner](https://aerocorner.com/aircraft/embraer-super-tucano/) (distâncias, baixa confiança). Folheto oficial (não lido por bloqueio): [Embraer A-29 brochure](https://www.embraer.com/media/bwqlipfq/a-29-super-tucano-brochure-english.pdf).
- Flaps: [POH 172S NAV III (cópia da Civil Air Patrol)](https://sanfernando35.cap.gov/media/documents/c172gfc700poh_F8505EA32059C.pdf) (Vfe, tabela de estol, "35% a mais sem flap"); [Archer Systems Packet, Middle Georgia State University](https://ce.mga.edu/aviation/knight-flight/aircraft-information-procedures/docs/Archer_Systems_Packet.pdf) (posições, alavanca, 102 KIAS); [manual do simulador Just Flight Archer](https://downloads.justflight.com/support/manuals/XP/PA-28-181%20Archer%20TX%20LX/Archer%20TX-LX%20X-Plane%2012%20manual%20150dpi.pdf) (o "pulo" ao baixar o flap); ensaio da Flight International citado acima (Carcará).
- Efeito solo: fórmula de McCormick (*Aerodynamics, Aeronautics and Flight Mechanics*), já citada na ficha do Guarani.
