# Alvorada A-160 (monomotor a pistão, asa alta, 4 lugares) — RASCUNHO

> Rascunho criado em 2026-12-22 pelo agente `referencias-avioes`. Nome **Alvorada A-160** confirmado pelo dono em 2026-12-22. O resto da ficha (incluindo as mudanças visuais) ainda falta aprovar.
> O avião real (Cessna 172S) aparece **só nesta ficha e na documentação de estudo**. No jogo, nos menus e nas texturas, nunca.
> Isto não é consultoria jurídica. Se o jogo for vendido, peça a revisão de um profissional (marcas, desenho industrial).

---

## 1. Nome e categoria

| Item | Valor |
|---|---|
| Nome | **Alvorada A-160** |
| Fabricante fictício (proposta) | Aeronáutica Ipê (o mesmo do Guarani) |
| Categoria | Monomotor leve a pistão, asa alta, 4 lugares, trem triciclo fixo |
| Papel no jogo | O avião que mais perdoa (escola) |

### Checagem de nome: risco **MÉDIO**

| Achado | O que é | Fonte |
|---|---|---|
| **Avibras A-90 Alvorada** | Projeto brasileiro de avião de treinamento básico (anos 1960). É o achado mais relevante: mesmo nome, mesmo país, categoria próxima e código no formato "A-número". As fontes divergem sobre até onde o projeto chegou; não achei produção em série | [Ninho de Águias](https://ninhodeaguias.blogspot.com/2012/11/a-avioes-brasileiros-ou-avibras-foi-uma.html) (diz que "nunca saiu do papel"); [Construção Aeronáutica no Brasil (INCAER), cópia no SlideShare](https://www.slideshare.net/slideshow/construcao-aeronautica-no-brasil-embraer-pdf/270307844) (diz que disputou e não venceu a concorrência do CTA) |
| **Boeing A160 Hummingbird** | Helicóptero não tripulado militar, programa abandonado em 2012. Só o número coincide | [Wikipedia](https://en.wikipedia.org/wiki/Boeing_A160_Hummingbird) |
| **Cameron A-160** | Balão de ar quente. Só o número coincide | [airport-data](https://airport-data.com/search/search2.html?field=model&search=Search&code=Cameron+A-160) |
| **"Alvorada Azul"** | Nome de batismo de um avião de linha aérea (não é modelo) | [Frota da Azul](https://pt.wikipedia.org/wiki/Frota_de_aeronaves_da_Azul_Linhas_A%C3%A9reas_Brasileiras) |

Não achei avião certificado ou em produção, fabricante, aeromodelo ou jogo chamado "Alvorada A-160".

**Não verificado:** bases de marcas (INPI, classes 9, 12, 28 e 41; bases estrangeiras) e o registro da ANAC (RAB). Uma busca na web não substitui essas consultas.

**Sobre "Planalto" (não usar):** existiu o [CAP-1 Planalto](https://en.wikipedia.org/wiki/CAP-1), treinador brasileiro real, primeiro voo em 1942, 20 construídos. Risco alto para "Planalto".

### Alternativas, caso o dono prefira risco baixo

| Nome | Código | Checagem rápida na web |
|---|---|---|
| Saíra | S-160 | Nenhuma aeronave achada |
| Manacá | MN-160 | Nenhuma aeronave achada |
| Mandacaru | MD-160 | Nenhuma aeronave achada; há uma equipe universitária de aerodesign com o nome (UFPE) |

---

## 2. Diferenças visuais em relação ao Cessna 172

Referência do real: [Wikipedia, Cessna 172](https://en.wikipedia.org/wiki/Cessna_172) (deriva enflechada, vidro traseiro envolvente, hélice bipá, carenagens de roda em várias versões) e [Textron Aviation](https://cessna.txtav.com/en/piston/cessna-skyhawk). A página consultada não descreve os montantes da asa em texto; conferir em foto.

### 2.1 Já existem no modelo atual (conferido em `PlaneModelFactory.cs`)

1. **Asa sem montantes** (sem as hastes entre a asa e a fuselagem). É a diferença mais visível.
2. **Forma da asa:** afina aos poucos da raiz à ponta, com a frente reta e a traseira inclinada; ponta quadrada pintada de azul-marinho.
3. **Janelas:** duas janelas laterais por lado e **nenhum vidro traseiro** (o real tem vidro traseiro envolvente).
4. **Cor:** branco, faixa azul-marinho com fio amarelo, filete amarelo no bordo da asa, topo da deriva amarelo.

### 2.2 Onde ainda está parecido com o real

- Asa alta, trem triciclo fixo sem carenagens (são traços da categoria).
- **Deriva enflechada** e **hélice de 2 pás**.
- Branco com faixa horizontal azul é uma pintura muito comum em aviões leves.

### 2.3 Mudanças propostas (ainda não aplicadas; decisão do dono e do `voxel-art`)

| Parte | Proposta |
|---|---|
| Cauda | Deriva de **topo cortado em diagonal**, mais larga na base, com uma **quilha pequena** embaixo da cauda; estabilizador com pequenas placas verticais nas pontas |
| Asa | **Pontas levantadas** curtas (várias versões do 172 têm a ponta cônica voltada para baixo, então a nossa vai para cima) |
| Janelas | Uma **janela lateral longa** por lado, em forma de gota, e um **vidro no teto** |
| Pintura "amanhecer" | Base branco-nuvem, barriga índigo, faixa **diagonal** em coral que passa a dourado e sobe até a deriva |

Companhia fictícia (proposta, nome não pesquisado): **Escola de Voo Horizonte**. Matrícula fictícia: **AL-001**.

---

## 3. Dados de voo: fabricante x estimativa

Cópia resumida de `docs/fisica-voo.md`, seção 6.1 (referência: Cessna 172S). Nenhum número novo.

### 3.1 Dados do fabricante (site Textron ou manual/POH)

| Dado | Valor | Origem |
|---|---|---|
| Envergadura / área da asa | 11,00 m / 16,17 m² | site do fabricante |
| Peso vazio / máximo | 762 / 1.157 kg | site do fabricante |
| Motor / hélice | 180 hp; bipá de passo fixo | site do fabricante |
| Estol flaps em cima / baixados (1.157 kg) | 53 / 48 KCAS | POH |
| Vne | 163 KIAS (302 km/h) | site do fabricante |
| Subida (nível do mar, peso máximo) | 730 ft/min (3,71 m/s) | site do fabricante |
| Cruzeiro máximo | 124 KTAS | site do fabricante |
| Corrida de pouso | 575 ft (175 m) | site do fabricante |

### 3.2 Fontes secundárias (confiança média)

| Dado | Valor | Origem |
|---|---|---|
| Melhor planeio | 68 KIAS; ≈ 9,1:1 | POH via FlyAway Simulation e regra das escolas |
| Vx / Vy / Va / Vno / Vfe | 62 / 74 / 105 / 129 / 110 (85 flaps cheios) KIAS | reprodução da tabela do POH |
| Inércias (Ixx / Iyy / Izz) | 1.285 / 1.825 / 2.667 kg·m² | literatura (Roskam) |

### 3.3 Calculados a partir das fontes

AR 7,48; CLmax 1,54; k 0,0586 (e = 0,73); CD0 0,051 com molinete e 0,039 para o cruzeiro; μ do freio 0,15.

### 3.4 Estimativas e escolhas de jogo

| Dado | Valor no jogo |
|---|---|
| Peso do jogo | 1.050 kg |
| Potência / empuxo estático | 134 kW (conversão dos 180 hp) / 2.800 N (estimativa) |
| Eficiência da hélice | 0,60 em baixa (calibrada) / 0,80 em alta |
| Rolagem | 25°/s a 100 kt; mais efeito diedro; estol manso |
| Freio aéreo | o real não tem; +0,10 de CD0 |

---

## 4. Pendências

- Nome decidido: **Alvorada A-160** mantido (risco médio aceito).
- Consultar o INPI e o RAB antes de vender.
- Dono decide as mudanças visuais da seção 2.3.
