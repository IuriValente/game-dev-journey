# Cabine do Alvorada A-160 (asa alta, protótipo)

Gerada por código: `Assets/Scripts/Cockpit/CockpitBuilder.cs` (voxels) e `CockpitInstruments.cs` (relógios que funcionam). Criada na 1ª vez que o jogador aperta C / R3, como filho `Cockpit` do avião (sem colisores, sem Rigidbody). Layout inspirado em cabines desenhadas em estilo vetor (para-brisa largo, coluna central fina, painel embaixo); nada copiado de painéis reais.

## Escala e eixos
- Voxel de **0,04 m** (o avião usa 0,12 m). Medidas em metros, no espaço do avião (+Z frente, +Y cima, +X direita). A fuselagem tem 0,96 m de largura, então a cabine é pequena: tudo foi desenhado para esse tamanho.
- Material URP/Lit com paleta, com 22% de luz própria (a fuselagem invisível ainda faz sombra por dentro). Os relógios são planos Unlit (não dependem da luz, legíveis de dia e à noite).

## Olho do piloto (`Cockpit/Eye`)
- Posição: x = -0,14 (assento esquerdo), y = 0,30, z = 0,76. Inclinado **8 graus para baixo**: o avião voa com o nariz ~5,5 graus acima do horizonte (ângulo de compensação 5,5 graus), então em voo nivelado o horizonte fica ~2,5 graus acima do meio da tela.
- Câmera: FOV 70, near clip 0,05, presa ao avião.
- Resultado esperado em 16:9: painel + capô ~35% da tela embaixo, abertura do para-brisa ~50% no meio, moldura e teto ~15% no alto. A asa fica escondida atrás da borda de cima (a reta de visão da borda passa por baixo da quina da asa).

## Peças de voxel
| Peça | Onde | Cor |
|---|---|---|
| Painel (camadas z 1,16 a 1,32) | x ±0,40, y -0,28 a 0,08 | cinza-escuro (36,38,44) |
| Borda do painel (glare shield) | y 0,08 a 0,12, frente em z 1,12; capô até z 1,32 | quase preto (20,22,26) e capô (46,50,56), faixa azul e faixa amarela na ponta |
| Moldura do para-brisa | colunas laterais x ±(0,40 a 0,48), coluna central fina de 0,04 m em x 0 a 0,04, borda de cima y 0,40 a 0,44 | cinza-escuro (30,33,38) |
| Teto | y 0,44 a 0,48, faixa azul central e 2 linhas amarelas | cinza-claro (176,180,188), azul (24,48,110), amarelo (245,190,30) |
| Paredes laterais | abaixo de y 0,00 (janelas ABERTAS acima), peitoril claro | (66,72,80) e (112,118,126) |
| Piso e 2 assentos | atrás do olho | piso (40,42,46), assentos (88,70,56) |
| Manche | pivô em (-0,14; 0,02; 1,02); só as 2 pontas aparecem no pé da tela | escuro com pontas claras |
| Manete de potência | fenda em x 0,14, cubo vermelho | (210,40,40) |
| Alavanca do trem | fenda em x 0,26, cubo branco | (236,238,240) |

## Instrumentos (todos em z = 1,16, frente do painel; relógio de 0,10 m de diâmetro)
Da esquerda para a direita (x = -0,35, -0,24, -0,13, -0,02), mais a barra e as manetes:
1. **Velocímetro 0-300 km/h:** ponteiro + número digital (7 segmentos, âmbar) de 3 dígitos. Marcas verdes entre 80 e 200 km/h, vermelhas a partir de 260.
2. **Horizonte artificial:** disco céu azul / terra marrom que gira com a rolagem e sobe/desce com a arfagem (32 graus chegam na borda), linha branca do horizonte, marcas de ±10 e ±20 graus, símbolo fixo amarelo do avião.
3. **Altímetro 0-1000 m:** ponteiro (uma volta de 270 graus) + número digital de 4 dígitos.
4. **Variômetro ±10 m/s:** zero às 9 horas; sobe = ponteiro vai para cima (marcas verdes), desce = para baixo (marcas laranja).
5. **Barra de potência** (x 0,06): enche conforme a manete; fica vermelha com o motor falhando.
6. **Luzes de alerta** na frente da borda, em cima de cada relógio, da esquerda para a direita:
   - verde: **trem baixado**;
   - vermelha piscando: **FALHA DE MOTOR**;
   - âmbar: **estol** (só no ar);
   - laranja: **dano** (acende com 25% de dano, pisca com 60%).
7. **Manche** mexe com Pitch (para o piloto ao puxar) e Roll (gira até 20 graus); **manete** sobe/desce com a potência; **alavanca do trem** fica embaixo com o trem baixado e sobe quando recolhido.

## Pendências
- Cabine danificada (vidro trincado, fumaça, luzes piscando), vidro do para-brisa e luz de painel à noite (combinar com `iluminacao`).
- Números impressos nos relógios (hoje só marcas e os números digitais).
- Combustível (o avião ainda não simula).
- Testar em outras proporções de tela (16:10): a alavanca do trem fica perto da borda direita.
