# Guia de estilo voxel (protótipo)

- **Tamanho do voxel:** 0,12 m (`PlaneModelFactory.VoxelSize`). Cada voxel i ocupa de i*0,12 a (i+1)*0,12 m.
- **Avião do teste:** monomotor original de asa alta, ~8 m de comprimento, ~11 m de envergadura. Gerado por código (`Assets/Scripts/Voxels/PlaneModelFactory.cs`), sem arquivos de modelo.
- **Eixos:** origem (Root) no centro de massa aproximado; +Z frente, +Y cima. As rodas tocam em y = -1,2 m (`PlaneParts.GroundOffset`). Para pousar numa pista com topo em y = 0,1, a raiz fica em y = 1,3.
- **Paleta (Texture2D criada em código, filtro Point):** branco (236,238,240), azul-escuro (24,48,110), amarelo (245,190,30), vidro escuro (28,38,52), pneu (28,28,30), metal (130,135,142), hélice (40,40,44). Material URP/Lit, suavidade 0,15.
- **Partes (um GameObject por parte, cada um com malha e BoxColliders):** Fuselage, WingLeft, WingRight, Tail, Engine, GearFront, GearLeft, GearRight. O pivô de cada parte é o centro dela, para girar bem quando se soltar.
- **Desempenho:** só as faces visíveis entram na malha; uma malha por parte.
- **Destroços:** cubos de 0,12 a 0,2 m (`DebrisSpawner`), no máximo 400 ativos, somem em ~8 s.
