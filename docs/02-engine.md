# Avaliação da Engine Gráfica

> Feita em 2026-12-20, a partir de `00-ideia.md`. Licenças conferidas nos sites oficiais na mesma data. Confirmar de novo antes de vender.

## O que é uma engine?
É o "motor" do jogo: o programa que desenha o 3D na tela, calcula a física (gravidade, colisões, pedaços voando), lê o teclado e o controle e toca os sons. Nós escrevemos as **regras do jogo** em cima dela.

## Critérios (do mais ao menos importante para este jogo)
1. **Destruição em voxels com física**: o avião se quebra em pedaços, com fumaça e fogo
2. **Iluminação realista** (o "ar Teardown")
3. **Agentes de IA conseguem trabalhar nela**: o código e as cenas precisam ser arquivos de texto que a IA consegue ler e editar
4. **Facilidade para iniciante** e quantidade de tutoriais
5. **Controle de PS4 (DualShock 4) via Bluetooth** funcionando sem programa extra
6. **Licença que permita vender**, com custo baixo
7. **Roda bem no PC de teste** (RTX 3050 6 GB notebook)
8. Ferramentas de teste automatizado

## Candidatas

### 1. Unity 6 (linguagem C#)
| Prós | Contras |
|---|---|
| Código em C#, texto puro: os agentes escrevem e editam tudo | A destruição em voxels não vem pronta; vamos construir (pedaços pré-cortados + física) |
| Suporte oficial ao DualShock 4 no Input System | A iluminação de alto nível (HDRP) exige mais configuração que a da Unreal |
| Enorme quantidade de tutoriais, inclusive de voxels e aviões | Cenas ficam em arquivos mais chatos de editar fora do editor |
| Framework de testes automatizados embutido (Test Framework) | |
| Leve no PC de teste | |
| **Licença:** grátis (Unity Personal) até US$ 200 mil de receita/investimento nos últimos 12 meses | |

### 2. Unreal Engine 5 (Blueprints visuais ou C++)
| Prós | Contras |
|---|---|
| **Melhor visual pronto**: iluminação Lumen, muito próxima das referências | **Blueprints são arquivos binários: os agentes de IA não conseguem editar.** Daria para usar só C++, que é difícil para iniciante e lento para compilar |
| **Destruição pronta** (Chaos Destruction): corta modelos em pedaços que se soltam com física | Pesada: o editor e o Lumen exigem bastante do notebook com RTX 3050 6 GB |
| Muito usada em simuladores de voo | O controle de PS4 não funciona nativamente no Windows; precisa de plugin ou Steam Input |
| **Licença:** grátis; 5% de royalty só acima de US$ 1 milhão de receita por jogo | Curva de aprendizado alta |

### 3. Godot 4.6 (GDScript, parecido com Python)
| Prós | Contras |
|---|---|
| **100% grátis e livre** (licença MIT), sem royalty nunca | Iluminação realista mais fraca que Unity HDRP e Unreal |
| Tudo em texto (código **e cenas**): o melhor caso para os agentes | Menos tutoriais de 3D avançado, voxels e destruição |
| Física Jolt (rápida e estável) padrão no 3D desde a 4.6 | Plugins de voxel exigem compilar a engine |
| Leve; reconhece controles de PS4 | Menos usada em jogos 3D "realistas" grandes |

### 4. Engine própria, estilo Teardown
Teardown usa uma engine própria, feita só para voxels. **Descartada:** são anos de trabalho de especialista, inviável para um primeiro jogo.

## Notas (0 a 5)
| Critério | Peso | Unity 6 | Unreal 5 | Godot 4.6 |
|---|---|---|---|---|
| Destruição voxel | 3 | 4 | 5 | 3 |
| Iluminação realista | 2 | 4 | 5 | 3 |
| Agentes conseguem trabalhar | 3 | 4 | 2 | 5 |
| Iniciante / tutoriais | 2 | 5 | 3 | 4 |
| Controle PS4 nativo | 1 | 5 | 2 | 4 |
| Licença / custo | 1 | 4 | 4 | 5 |
| Roda bem no PC de teste | 1 | 5 | 3 | 5 |
| Testes automatizados | 1 | 5 | 4 | 3 |
| **Total ponderado (máx. 70)** | | **61** | **50** | **55** |

## Recomendação: **Unity 6**
É o melhor equilíbrio: chega perto do visual das referências, os agentes conseguem escrever todo o código, funciona com o seu controle de PS4, tem muito material para aprender e é grátis até você faturar bastante.

**Segunda opção:** Godot, se você preferir algo 100% grátis e livre e aceitar um visual um pouco menos realista.
**Unreal** seria a escolha se o visual fosse a única prioridade, mas os agentes não conseguem editar Blueprints, e isso trava o nosso jeito de trabalhar.

## Ferramentas de apoio
- **MagicaVoxel** (grátis): programa para desenhar os modelos em voxel (aviões, prédios). Ainda falta confirmar a licença de uso comercial.

## Antes de fechar: teste rápido de 1 semana
Fazer um protótipo descartável na engine escolhida para provar os pontos de maior risco:
1. Um avião simples de voxels que **se quebra em pedaços** ao bater no chão
2. Voar com o **controle de PS4 via Bluetooth**
3. Medir o FPS no Dell G15

Se algum desses falhar, trocamos de engine antes de investir tempo.

## Escolha
✅ **Unity 6**, escolhida pelo dono em 2026-12-20. Próximo passo: teste rápido de 1 semana (avião de voxel quebrando, controle PS4, FPS no Dell G15).

## Fontes
- [Unity Personal](https://unity.com/en/products/unity-personal) · [Mudanças de planos da Unity](https://unity.com/products/pricing-updates)
- [Licença da Unreal Engine](https://www.unrealengine.com/en-US/license)
- [Lançamento do Godot 4.6](https://godotengine.org/releases/4.6/)
