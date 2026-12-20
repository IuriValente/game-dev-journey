# Especificação do Teste Rápido (protótipo descartável)

> Objetivo: provar os 3 riscos da engine antes de produzir de verdade:
> 1. Avião de voxel que **se quebra em pedaços** ao bater
> 2. Voar com o **controle de PS4 via Bluetooth**
> 3. **FPS** aceitável no Dell G15 (meta: 60 FPS)

Unity **6000.7.1f1**, URP 17.7, Input System 6.7, Test Framework 1.9. Namespace raiz: `Aviao`.
Branch: `prototipo/teste-rapido`.

## Cenário da fase de teste
- Pista "Runway": 1.200 m de comprimento e 30 m de largura, centrada na origem, ao longo do eixo +Z (cabeceira de pouso em z = -600, fim em z = +600). Chão grande ao redor (grama).
- O avião começa em **aproximação**: posição (0, 250, -2600), olhando para +Z, a 140 km/h, trem baixado, potência em 40%.
- **Falha de motor:** 10 s após o início, o motor para (potência 0) e o jogador precisa planar até a pista.
- Fim da fase: **pousou** (parado na pista ou no chão, inteiro) → mostra pontos e estrelas. **Falhou** (fuselagem destruída ou impacto muito forte) → explosão, "MISSÃO FALHOU". Tecla R / botão Options reinicia.

## Contratos entre as partes (NÃO mudar sem combinar)

### voxel-art → `Assets/Scripts/Voxels/`
- `Aviao.Voxels.VoxelModel`: dados (tamanho do voxel em metros, lista de voxels com posição inteira, cor e `partName`).
- `Aviao.Voxels.VoxelMeshBuilder.Build(IEnumerable<voxels>, float voxelSize, Texture2D palette) -> Mesh`: só faces visíveis, UVs apontando para a cor na textura de paleta (para usar o material URP/Lit, que não lê cor de vértice).
- `Aviao.Voxels.PlaneModelFactory.Build(Transform parent) -> PlaneParts`: monta um **monomotor original** (~8 m de comprimento, 11 m de envergadura, asa alta, voxel de 0,1 m a 0,15 m). Cria um GameObject filho por parte, com MeshFilter, MeshRenderer e BoxCollider (ou vários BoxColliders).
- Nomes das partes (constantes em `PlaneParts`): `Fuselage`, `WingLeft`, `WingRight`, `Tail`, `Engine`, `GearFront`, `GearLeft`, `GearRight`.
- `PlaneParts`: `Root`, `Dictionary<string, GameObject> Parts`, `Material SharedMaterial`.
- `Aviao.Voxels.DebrisSpawner.Spawn(Vector3 pos, Vector3 velocity, Color color, int count)`: cubinhos de destruição com Rigidbody que somem depois de ~8 s (com pool e limite total, por desempenho).

### backend → `Assets/Scripts/Flight/`, `Scoring/`, `Damage/`, `Gameplay/`, testes em `Assets/Tests/EditMode/`
- `Aviao.Flight.AircraftController` (MonoBehaviour, precisa de Rigidbody ~1.100 kg): sustentação ∝ v², estol abaixo de ~90 km/h, arrasto, empuxo pelo `Throttle`, superfícies de controle mais fortes com mais velocidade, freio e atrito no chão. Lê `Aviao.Input.FlightInput` do mesmo GameObject.
  - Propriedades: `AirspeedKmh`, `AltitudeM`, `VerticalSpeedMs`, `Throttle` (0..1), `EngineFailed`, `IsGrounded`, `GearDown`.
  - Métodos: `FailEngine()`, `SetInitialState(Vector3 pos, Quaternion rot, float speedKmh, float throttle)`.
- Matemática pura em `Aviao.Flight.AeroMath` (classe estática testável).
- `Aviao.Scoring.ScoreSystem` (C# puro): começa em 10.000; `ApplyPenalty(PenaltyType tipo, float valor = 0)`; `Score`; `Stars` (3 ≥ 9.000, 2 ≥ 7.000, 1 ≥ 5.000); `MissionFailed`; `List<PenaltyRecord> History`.
  - `PenaltyType`: `Damage` (proporcional, até −5.000), `HarshManeuver` (−100, com intervalo mínimo de 2 s entre penalidades), `HardLanding` (−500), `VeryHardLanding` (−1.500), `LittleRunwayLeft` (−500), `RunwayOverrun` (−2.000), `LeftRunwaySide` (−1.000).
- `Aviao.Damage.DamageSystem` (MonoBehaviour): ao colidir, calcula o impacto por parte; acima de um limite, a parte **se solta** (perde o pai, ganha Rigidbody com a velocidade do avião e solta detritos pelo `DebrisSpawner`). `DamagePercent` (0..100), eventos `PartDetached(string)` e `Destroyed`. Se a `Fuselage` sofrer impacto acima do limite de queda, o avião é destruído (explosão com partículas e detritos).
- `Aviao.Gameplay.MissionManager` (MonoBehaviour): agenda a falha do motor, detecta o toque na pista (velocidade vertical → pouso forte), a pista restante ao parar, a saída pela lateral e pelo fim da pista, manobras bruscas (inclinação > 60° ou taxa de giro alta) e liga tudo ao `ScoreSystem`. Estado `Flying / Landed / Failed`; `Restart()` recarrega a cena.
- Testes EditMode: `ScoreSystem` (penalidades, estrelas, limites) e `AeroMath` (sustentação cresce com v², estol).

### frontend → `Assets/Scripts/Input/`, `Camera/`, `UI/`, `Editor/`
- `Aviao.Input.FlightInput` (MonoBehaviour): ações do Input System **criadas em código** (sem arquivo .inputactions), com teclado e mouse e **gamepad** (o DualShock 4 aparece como Gamepad no Input System).
  - Saídas: `Pitch`, `Roll`, `Yaw` (−1..1, zona morta de 0,15 no analógico), `ThrottleDelta` (−1..1), `BrakeHeld`, e eventos `GearToggled`, `RestartPressed`, `CameraTogglePressed`. Também `ActiveDevice` ("Teclado" ou o nome do controle).
  - Teclado: W/S nariz, A/D asas, Q/E leme, Shift/Ctrl potência, B freio, G trem, C câmera, R reinicia. Gamepad: analógico esquerdo nariz e asas, gatilhos L2/R2 leme, analógico direito ↑/↓ potência, Quadrado freio, Triângulo trem, R3 câmera, Options reinicia.
- `Aviao.Camera.ChaseCamera`: câmera atrás do avião, suave, sem atravessar o chão. Continua seguindo os destroços quando o avião é destruído.
- `Aviao.UI.Hud` (OnGUI é suficiente no protótipo): velocidade, altitude, velocidade vertical, potência, trem, alerta "FALHA DE MOTOR", pontos ao vivo, **FPS (média e mínimo de 1 s)**, dispositivo ativo. Tela final com pontos, estrelas e lista de penalidades.
- `Aviao.Editor.PrototypeSceneBuilder`: menu `Aviao/Montar cena do protótipo` **e** método estático `BuildFromCommandLine()` (para `-executeMethod`). Ele:
  1. Cria e atribui um URP Asset + Renderer (`GraphicsSettings.defaultRenderPipeline` e `QualitySettings.renderPipeline`) se ainda não houver, em `Assets/Settings/`.
  2. Monta `Assets/Scenes/Prototipo.unity`: sol direcional com sombras, céu, Volume global (tonemapping ACES, bloom leve, cor), chão, pista com faixas, avião (via `PlaneModelFactory`) com Rigidbody + `FlightInput` + `AircraftController` + `DamageSystem` + `MissionManager`, câmera com `ChaseCamera`, objeto com `Hud`.
  3. Salva a cena e a coloca em Build Settings.

## Regras para todos
- Cada agente só cria e edita os arquivos da sua área.
- O código precisa compilar sem erros na Unity 6000.7 (APIs atuais: `Rigidbody.linearVelocity`, `FindFirstObjectByType`, etc.).
- Cada pasta de scripts tem um `.asmdef`? **Não**: no protótipo, tudo no assembly padrão, exceto `Assets/Scripts/Editor/` (pasta Editor) e `Assets/Tests/EditMode/` (asmdef de testes que referencia `Assembly-CSharp`? Não é possível). **Decisão:** a lógica testável (`AeroMath`, `ScoreSystem`, `PenaltyType`) fica em `Assets/Scripts/Core/` com o asmdef `Aviao.Core` (sem dependência da Unity além de `UnityEngine` se precisar). Os testes ficam em `Assets/Tests/EditMode/` com o asmdef `Aviao.Tests.EditMode`, que referencia `Aviao.Core` e é só para o Editor.
- Nunca faça git add, commit ou push.
