using UnityEngine;
using UnityEngine.Rendering;
using Aviao.Voxels;

namespace Aviao.Cockpit
{
    /// <summary>
    /// Constroi a cabine em voxel (0,04 m) do monomotor de asa alta, como filho "Cockpit" do aviao.
    /// Tudo em metros, no espaco do aviao (+Z frente, +Y cima, +X direita). O olho do piloto fica no
    /// assento esquerdo ("Cockpit/Eye"). As janelas ficam ABERTAS (sem voxel) para enxergar fora.
    /// Os instrumentos (relogios, luzes, ponteiros) sao criados por CockpitInstruments.
    /// </summary>
    public static class CockpitBuilder
    {
        public const float VoxelSize = 0.04f;
        public const string RootName = "Cockpit";
        public const string EyeName = "Eye";

        // ---- Layout (m) ----
        // Olho do piloto (assento esquerdo). O aviao voa com o nariz ~5,5 graus acima do horizonte
        // (AeroMath.TrimAngleDeg), entao o olho olha ~8 graus para baixo: em voo nivelado o horizonte
        // fica um pouco acima do meio da tela.
        public const float EyeX = -0.14f, EyeY = 0.30f, EyeZ = 0.76f;
        public const float EyePitchDownDeg = 8f;

        public const float PanelFaceZ = 1.16f;  // frente do painel (onde ficam os relogios)
        public const float LipFaceZ = 1.12f;    // frente da borda (glare shield), onde ficam as luzes

        public const float GaugeY = 0f;
        public const float GaugeRadius = 0.05f;
        public const float AsiX = -0.35f, AiX = -0.24f, AltX = -0.13f, VsiX = -0.02f;
        public const float PowerBarX = 0.06f;
        public const float LampY = 0.10f;

        public const float ThrottleSlotX = 0.14f, GearSlotX = 0.26f; // centro das fendas das manetes
        public const float KnobBaseY = -0.02f, KnobTravel = 0.08f, KnobZ = 1.14f;

        // Pivo do manche (centro do cubo do manche)
        public static readonly Vector3 YokePivot = new Vector3(-0.14f, 0.02f, 1.02f);

        // ---- Paleta (mesmo clima do aviao: azul/amarelo/cinza) ----
        static readonly Color32 Floor = new Color32(40, 42, 46, 255);
        static readonly Color32 Wall = new Color32(66, 72, 80, 255);
        static readonly Color32 Sill = new Color32(112, 118, 126, 255);
        static readonly Color32 Frame = new Color32(30, 33, 38, 255);
        static readonly Color32 Roof = new Color32(176, 180, 188, 255);
        static readonly Color32 Blue = new Color32(214, 58, 40, 255);    // friso vermelho do Alvorada
        static readonly Color32 Yellow = new Color32(236, 238, 240, 255); // friso branco
        static readonly Color32 PanelC = new Color32(36, 38, 44, 255);
        static readonly Color32 Black = new Color32(8, 9, 11, 255);
        static readonly Color32 Lip = new Color32(20, 22, 26, 255);
        static readonly Color32 Deck = new Color32(46, 50, 56, 255);
        static readonly Color32 Seat = new Color32(88, 70, 56, 255);
        static readonly Color32 SeatDark = new Color32(60, 48, 40, 255);
        static readonly Color32 Metal = new Color32(130, 135, 142, 255);
        static readonly Color32 YokeDark = new Color32(30, 30, 34, 255);
        static readonly Color32 Grip = new Color32(214, 216, 220, 255);
        static readonly Color32 RedKnob = new Color32(210, 40, 40, 255);
        static readonly Color32 WhiteKnob = new Color32(236, 238, 240, 255);

        const string PShell = "Shell", PYoke = "Yoke", PThrottle = "Throttle", PGear = "Gear";

        /// <summary>Cria (ou devolve, se ja existir) o filho "Cockpit" do aviao. Fica ativo; quem chama decide.</summary>
        public static GameObject Build(Transform planeRoot)
        {
            if (planeRoot == null) return null;
            Transform existing = planeRoot.Find(RootName);
            if (existing != null) return existing.gameObject;

            var info = planeRoot.GetComponent<VoxelPlaneInfo>();
            if (info != null && info.DisplayName == GuaraniModelFactory.DisplayName)
            {
                GameObject guarani = GuaraniCockpit.Build(planeRoot);
                CabinDecor.Attach(guarani.transform, TopFrameY(planeRoot));
                return guarani;
            }
            if (info != null && info.DisplayName == GuaraniModelFactory.CarcaraName)
            {
                GameObject carcara = CarcaraCockpit.Build(planeRoot);
                CabinDecor.Attach(carcara.transform, TopFrameY(planeRoot));
                return carcara;
            }

            var root = new GameObject(RootName);
            root.transform.SetParent(planeRoot, false);

            var model = new VoxelModel(VoxelSize);
            BuildShell(model);
            BuildYoke(model);
            BuildKnobs(model);

            Texture2D palette = model.CreatePaletteTexture();
            Material mat = CreateMaterial(palette);

            MakePart(root.transform, "Shell", model, PShell, palette, mat, Vector3.zero);
            GameObject yoke = MakePart(root.transform, "Yoke", model, PYoke, palette, mat, YokePivot);
            Vector3 thrPivot = new Vector3(ThrottleSlotX, KnobBaseY, KnobZ);
            Vector3 gearPivot = new Vector3(GearSlotX, KnobBaseY, KnobZ); // trem baixado = alavanca embaixo
            GameObject thr = MakePart(root.transform, "ThrottleKnob", model, PThrottle, palette, mat, thrPivot);
            GameObject gear = MakePart(root.transform, "GearKnob", model, PGear, palette, mat, gearPivot);

            var eye = new GameObject(EyeName);
            eye.transform.SetParent(root.transform, false);
            eye.transform.localPosition = new Vector3(EyeX, EyeY, EyeZ);
            eye.transform.localRotation = Quaternion.Euler(EyePitchDownDeg, 0f, 0f);

            var ins = root.AddComponent<CockpitInstruments>();
            ins.Yoke = yoke.transform;
            ins.ThrottleKnob = thr.transform;
            ins.GearKnob = gear.transform;
            ins.Initialize();
            CabinDecor.Attach(root.transform, TopFrameY(planeRoot));
            return root;
        }

        /// <summary>Altura da moldura de cima do para-brisa (no espaco da cabine).</summary>
        public static float TopFrameY(Transform planeRoot)
        {
            var info = planeRoot != null ? planeRoot.GetComponent<VoxelPlaneInfo>() : null;
            bool alta = info != null && (info.DisplayName == GuaraniModelFactory.DisplayName || info.DisplayName == GuaraniModelFactory.CarcaraName);
            return alta ? 0.50f : 0.40f;
        }

        // ---------------------------------------------------------------- geometria

        static void BuildShell(VoxelModel m)
        {
            const string S = PShell;

            // piso e paredes laterais (abaixo da linha das janelas)
            Box(m, S, Floor, -0.48f, -0.36f, -0.56f, 0.48f, -0.28f, 1.32f);
            BoxM(m, S, Wall, 0.40f, -0.28f, -0.56f, 0.48f, 0.00f, 1.32f);
            BoxM(m, S, Sill, 0.36f, 0.00f, -0.56f, 0.48f, 0.04f, 1.12f);

            // moldura do para-brisa: colunas laterais, coluna central fina e borda de cima
            BoxM(m, S, Frame, 0.40f, 0.04f, 1.12f, 0.48f, 0.44f, 1.20f);
            Box(m, S, Frame, -0.48f, 0.40f, 1.12f, 0.48f, 0.44f, 1.20f);
            Box(m, S, Frame, 0.00f, 0.12f, 1.16f, 0.04f, 0.40f, 1.20f);

            // teto com faixa azul e linhas amarelas
            Box(m, S, Roof, -0.48f, 0.44f, -0.56f, 0.48f, 0.48f, 1.20f);
            Box(m, S, Blue, -0.12f, 0.44f, -0.56f, 0.12f, 0.48f, 1.12f);
            BoxM(m, S, Yellow, 0.12f, 0.44f, -0.56f, 0.16f, 0.48f, 1.12f);

            // painel de instrumentos: camada de tras + camada da frente com fendas para as manetes
            Box(m, S, PanelC, -0.40f, -0.28f, 1.20f, 0.40f, 0.08f, 1.32f);
            Box(m, S, PanelC, -0.40f, -0.28f, 1.16f, 0.12f, 0.08f, 1.20f);
            Box(m, S, PanelC, 0.12f, -0.28f, 1.16f, 0.16f, -0.04f, 1.20f);
            Box(m, S, PanelC, 0.16f, -0.28f, 1.16f, 0.24f, 0.08f, 1.20f);
            Box(m, S, PanelC, 0.24f, -0.28f, 1.16f, 0.28f, -0.04f, 1.20f);
            Box(m, S, PanelC, 0.28f, -0.28f, 1.16f, 0.40f, 0.08f, 1.20f);
            Box(m, S, Black, 0.12f, -0.04f, 1.20f, 0.16f, 0.08f, 1.24f);
            Box(m, S, Black, 0.24f, -0.04f, 1.20f, 0.28f, 0.08f, 1.24f);

            // borda escura do painel (glare shield) e capo com faixas
            Box(m, S, Lip, -0.40f, 0.08f, 1.12f, 0.40f, 0.12f, 1.16f);
            Box(m, S, Deck, -0.40f, 0.08f, 1.16f, 0.40f, 0.12f, 1.32f);
            Box(m, S, Blue, -0.40f, 0.08f, 1.24f, 0.40f, 0.12f, 1.28f);
            Box(m, S, Yellow, -0.40f, 0.08f, 1.28f, 0.40f, 0.12f, 1.32f);

            // assentos (atras do olho; o piloto nao os ve, mas completam a cabine)
            Box(m, S, Seat, -0.32f, -0.28f, 0.40f, -0.04f, -0.20f, 0.72f);
            Box(m, S, Seat, -0.32f, -0.20f, 0.36f, -0.04f, 0.12f, 0.44f);
            Box(m, S, SeatDark, -0.24f, 0.12f, 0.36f, -0.12f, 0.28f, 0.44f);
            Box(m, S, Seat, 0.04f, -0.28f, 0.40f, 0.32f, -0.20f, 0.72f);
            Box(m, S, Seat, 0.04f, -0.20f, 0.36f, 0.32f, 0.12f, 0.44f);
            Box(m, S, SeatDark, 0.12f, 0.12f, 0.36f, 0.24f, 0.28f, 0.44f);
        }

        // Manche: coluna (escondida embaixo), barra e duas pontas que aparecem no pe da tela.
        // As pontas ficam longe dos relogios: uma no canto esquerdo, outra no vao entre as manetes.
        static void BuildYoke(VoxelModel m)
        {
            const string P = PYoke;
            Box(m, P, Metal, -0.16f, -0.20f, 1.00f, -0.12f, 0.00f, 1.04f);
            Box(m, P, YokeDark, -0.36f, 0.00f, 1.00f, 0.08f, 0.04f, 1.04f);
            Box(m, P, YokeDark, -0.36f, 0.04f, 1.00f, -0.32f, 0.08f, 1.04f);
            Box(m, P, YokeDark, 0.04f, 0.04f, 1.00f, 0.08f, 0.08f, 1.04f);
            Box(m, P, Grip, -0.36f, 0.04f, 1.00f, -0.32f, 0.08f, 1.04f);
            Box(m, P, Grip, 0.04f, 0.04f, 1.00f, 0.08f, 0.08f, 1.04f);
        }

        // Manete de potencia (vermelha) e alavanca do trem (branca): um cubo na frente + haste dentro da fenda.
        static void BuildKnobs(VoxelModel m)
        {
            Box(m, PThrottle, RedKnob, ThrottleSlotX - 0.02f, -0.04f, 1.08f, ThrottleSlotX + 0.02f, 0.00f, 1.12f);
            Box(m, PThrottle, Metal, ThrottleSlotX - 0.02f, -0.04f, 1.12f, ThrottleSlotX + 0.02f, 0.00f, 1.20f);
            Box(m, PGear, WhiteKnob, GearSlotX - 0.02f, -0.04f, 1.08f, GearSlotX + 0.02f, 0.00f, 1.12f);
            Box(m, PGear, Metal, GearSlotX - 0.02f, -0.04f, 1.12f, GearSlotX + 0.02f, 0.00f, 1.20f);
        }

        // ---------------------------------------------------------------- utilitarios

        static int I(float v) { return Mathf.RoundToInt(v / VoxelSize); }

        internal static void Box(VoxelModel m, string part, Color32 c, float x0, float y0, float z0, float x1, float y1, float z1)
        {
            int ax = I(x0), ay = I(y0), az = I(z0);
            int bx = Mathf.Max(ax + 1, I(x1)), by = Mathf.Max(ay + 1, I(y1)), bz = Mathf.Max(az + 1, I(z1));
            for (int x = ax; x < bx; x++)
                for (int y = ay; y < by; y++)
                    for (int z = az; z < bz; z++)
                        m.Set(x, y, z, c, part);
        }

        // Caixa espelhada em X (x0..x1 positivos e -x1..-x0).
        static void BoxM(VoxelModel m, string part, Color32 c, float x0, float y0, float z0, float x1, float y1, float z1)
        {
            Box(m, part, c, x0, y0, z0, x1, y1, z1);
            Box(m, part, c, -x1, y0, z0, -x0, y1, z1);
        }

        internal static GameObject MakePart(Transform parent, string goName, VoxelModel model, string part, Texture2D palette, Material mat, Vector3 pivot)
        {
            var go = new GameObject(goName);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pivot;
            var vox = model.GetPart(part);
            if (vox.Count == 0) return go;
            var mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = VoxelMeshBuilder.Build(vox, VoxelSize, palette, pivot);
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
            return go;
        }

        internal static Material CreateMaterial(Texture2D palette)
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            var m = new Material(sh) { name = "CockpitVoxelMaterial" };
            if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", palette);
            if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", palette);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", Color.white);
            if (m.HasProperty("_Color")) m.SetColor("_Color", Color.white);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.1f);
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", 0.1f);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0f);
            // Um pouco de luz propria (22% da cor): a fuselagem invisivel ainda faz sombra por dentro,
            // e sem isso o painel ficaria preto no sol.
            if (m.HasProperty("_EmissionColor"))
            {
                m.EnableKeyword("_EMISSION");
                if (m.HasProperty("_EmissionMap")) m.SetTexture("_EmissionMap", palette);
                m.SetColor("_EmissionColor", new Color(0.22f, 0.22f, 0.22f, 1f));
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            }
            return m;
        }
    }
}
