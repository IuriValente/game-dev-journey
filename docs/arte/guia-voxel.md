# Guia de estilo voxel

O tamanho do voxel e a altura das rodas agora são **valores por avião** (cada modelo guarda os seus em `PlaneParts.VoxelSizeM` / `PlaneParts.GroundOffsetM`, e no componente `VoxelPlaneInfo` do objeto "Aviao").

## Escala por avião

| Avião | Voxel | Rodas (y, relativo à origem) | Raiz para pousar numa pista com topo em y = 0,1 | Fábrica |
|---|---|---|---|---|
| Alvorada A-160 (asa alta, protótipo) | **0,12 m** | -1,20 m (`PlaneParts.GroundOffset`) | 1,30 m | `PlaneModelFactory` (antiga, mantida) |
| **Guarani G-180** (asa baixa, 4 lugares) | **0,08 m** | **-1,12 m** (14 voxels abaixo da origem) | **1,22 m** | `GuaraniModelFactory` |

Regra: para o avião ficar no chão em y = h, ponha a raiz em `h - GroundOffsetM`. Nunca use o número 1,2 fixo; leia `VoxelPlaneInfo.GroundOffsetM`.
Cabine em primeira pessoa (`CockpitBuilder`): continua em 0,04 m.
Não ir abaixo de 0,06 m (a diferença some na tela e a malha triplica).

## Regras gerais
- **Eixos:** origem (Root) no centro de massa aproximado; +Z frente, +Y cima, +X direita. O voxel i ocupa de i*tamanho a (i+1)*tamanho. Espelho em X: x vira -1-x.
- **Partes (um GameObject por parte, cada um com malha e BoxColliders):** `Fuselage`, `WingLeft`, `WingRight`, `Tail`, `Engine`, `GearFront`, `GearLeft`, `GearRight`. O pivô de cada parte é o centro dela, para girar bem quando se soltar. Partes extras ficam como **filhas** de uma dessas (assim o `DamageSystem` as leva junto): hoje só `Engine/Propeller` (hélice).
- **Material:** Texture2D de paleta (1 linha, filtro Point) criada em código; URP/Lit, suavidade 0,15 a 0,2.
- **Destroços:** cubos de 0,12 a 0,2 m (`DebrisSpawner`), no máximo 400 ativos, somem em ~8 s. (Com o Guarani, 0,08 a 0,16 m seria mais coerente: ajuste futuro do `DebrisSpawner`.)

## Como o Guarani G-180 é feito
- **Gerado por código** em `Assets/Scripts/Voxels/GuaraniVoxelGenerator.cs`, seguindo a ficha `docs/arte/avioes/aviao-01.md`. Para cada voxel da grade pergunta-se "o centro dele está dentro da fuselagem? da asa?..." e depois "passes" de acabamento abrem janelas, desenham portas, entrada de ar e a matrícula.
- **Medidas conferidas pelo autoteste:** envergadura 10,88 m (ficha 10,8; sai 0,08 m a mais por causa da aleta e do arredondamento em voxels), comprimento 7,60 m, topo da deriva 1,20 m, rodas em -1,12 m.
- **Paleta (8 cores RGB da ficha):** Branco-nuvem (238,240,238), Verde-mata (16,86,60), Amarelo-ipê (252,196,24), Laranja-urucum (226,92,38), Grafite (58,64,70), Vidro escuro (28,38,52), Metal (130,135,142), Verde-água (0,150,150). Pintura em "onda" diagonal: faixa verde sobe do nariz até a deriva, fio amarelo embaixo, "sol" amarelo na deriva, matrícula fantasia GA-001 em verde-água nas duas asas.
- **As 10 diferenças visuais:** (1) asa afilada com bordo de ataque enflechado; (2) aleta de ponta de asa laranja; (3) diedro de 8 graus e filete verde na raiz; (4) calças laranja nas 3 rodas; (5) deriva alta arredondada com aleta dorsal longa e estabilizador fixo com profundor separado (linha grafite); (6) entrada de ar oval no queixo com aro amarelo e spinner longo; (7) hélice de 3 pás; (8) para-brisa inclinado de peça única e duas janelas laterais por lado, rebaixadas; (9) portas dos dois lados (linha verde-água e maçaneta); (10) cabine que desce em "tartaruga" até a cauda.
- **Trem fixo:** as 3 rodas existem sempre; não há animação de recolher.
- **Hélice:** `PropellerSpinner` (filha de `Engine`) gira com a potência, desacelera devagar quando o motor falha, vira "molinete" (gira só com o vento) em velocidade de planeio e para sozinha se o motor se soltar.

## Desempenho
- **Malha gulosa (greedy meshing):** `VoxelMeshBuilder.BuildGreedy` junta faces vizinhas da mesma cor em retângulos grandes. O Guarani tem ~5,3 mil triângulos (sem juntar seriam ~26 mil). Meta: menos de 40 mil. `Build` (sem juntar) continua existindo para o código antigo.
- **Colisão:** `VoxelColliderPlanner` começa com uma caixa por parte e vai cortando a caixa mais "vazia" no melhor plano ate ficar justa ou chegar no limite (fuselagem 5, cauda 5, motor 3, asa 8 cada, trem 2 a 3). Total do Guarani: 37 BoxColliders. Hélice sem collider (o motor já protege).
- Como medir de novo: `python tools/guarani_preview.py` (não precisa abrir a Unity) imprime triângulos e colliders e roda um autoteste.

## Arquivos de arte do Guarani
Pasta `Assets/Art/Voxels/Avioes/Guarani/`:
- `previa-*.png`: imagens de prévia (geral, lado, topo, frente, baixo, 3/4 e detalhes de cabine, nariz e cauda).
- `guarani-gerado.vox`: **exportação para olhar no MagicaVoxel** (Y e Z trocados, como é o padrão dele). **Editar esse arquivo NÃO muda o jogo**, e rodar `guarani_preview.py` de novo sobrescreve. O desenho "de verdade" está no código.
