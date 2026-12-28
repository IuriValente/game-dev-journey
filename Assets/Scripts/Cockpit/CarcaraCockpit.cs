using UnityEngine;
using Aviao.Voxels;
using static Aviao.Cockpit.CockpitBuilder;

namespace Aviao.Cockpit
{
    /// <summary>
    /// Cabine do Carcara X-9, no estilo de um turboelice militar de treinamento, com desenho proprio:
    /// um piloto a frente (outro assento atras), manche central, manete no console esquerdo, telas, visor
    /// no alto do painel e arco da capota. Os relogios e luzes sao os de CockpitInstruments.
    /// </summary>
    public static class CarcaraCockpit
    {
        // olho no aviao = CockpitBuilder.Eye + Offset = (0; 0,45; 0,35)
        public static readonly Vector3 Offset = new Vector3(0.14f, 0.15f, -0.41f);
        const float Meio = -0.14f, Lado = 0.58f;

        static readonly Color32 Casco = new Color32(92, 100, 112, 255);
        static readonly Color32 Piso = new Color32(40, 44, 50, 255);
        static readonly Color32 Painel = new Color32(30, 33, 38, 255);
        static readonly Color32 Preto = new Color32(10, 11, 13, 255);
        static readonly Color32 Metal = new Color32(140, 146, 154, 255);
        static readonly Color32 Claro = new Color32(222, 224, 228, 255);
        static readonly Color32 Verde = new Color32(80, 240, 130, 255);
        static readonly Color32 Azul = new Color32(60, 130, 200, 255);
        static readonly Color32 Ambar = new Color32(255, 180, 60, 255);
        static readonly Color32 Vermelho = new Color32(210, 44, 40, 255);
        static readonly Color32 Amarelo = new Color32(248, 198, 30, 255);
        static readonly Color32 Lona = new Color32(86, 96, 74, 255);

        const string Shell = "Shell", Manche = "Stick", Manete = "Throttle";

        public static GameObject Build(Transform planeRoot)
        {
            var root = new GameObject(RootName);
            root.transform.SetParent(planeRoot, false);
            root.transform.localPosition = Offset;

            var m = new VoxelModel(VoxelSize);
            Estrutura(m);
            PainelFrontal(m);
            Consoles(m);

            // manche central, com punho e botao
            var pivot = new Vector3(Meio, -0.40f, 0.98f);
            Box(m, Manche, Metal, Meio - 0.02f, -0.40f, 0.96f, Meio + 0.02f, -0.08f, 1.00f);
            Box(m, Manche, Preto, Meio - 0.04f, -0.08f, 0.94f, Meio + 0.04f, 0.04f, 1.00f);
            Box(m, Manche, Vermelho, Meio - 0.04f, 0.04f, 0.94f, Meio, 0.08f, 0.98f);
            // manete de potencia no console esquerdo
            var thrPivot = new Vector3(Meio - 0.44f, -0.06f, 0.96f);
            Box(m, Manete, Metal, Meio - 0.46f, -0.14f, 0.96f, Meio - 0.42f, -0.02f, 1.00f);
            Box(m, Manete, Preto, Meio - 0.50f, -0.02f, 0.92f, Meio - 0.40f, 0.04f, 1.00f);

            Texture2D palette = m.CreatePaletteTexture();
            Material mat = CreateMaterial(palette);
            MakePart(root.transform, "Shell", m, Shell, palette, mat, Vector3.zero);
            GameObject stick = MakePart(root.transform, "Stick", m, Manche, palette, mat, pivot);
            GameObject thr = MakePart(root.transform, "ThrottleKnob", m, Manete, palette, mat, thrPivot);

            Finos(root.transform);

            var eye = new GameObject(EyeName);
            eye.transform.SetParent(root.transform, false);
            eye.transform.localPosition = new Vector3(EyeX, EyeY, EyeZ);
            eye.transform.localRotation = Quaternion.Euler(EyePitchDownDeg, 0f, 0f);

            var ins = root.AddComponent<CockpitInstruments>();
            ins.Yoke = stick.transform;
            ins.YokeRollDeg = 20f; // manche central fino: pode inclinar mais
            ins.ThrottleKnob = thr.transform;
            ins.Initialize();
            return root;
        }

        // caixa de Meio+a ate Meio+b
        static void F(VoxelModel m, Color32 c, float a, float y0, float z0, float b, float y1, float z1)
        {
            Box(m, Shell, c, Meio + a, y0, z0, Meio + b, y1, z1);
        }

        static void Par(VoxelModel m, Color32 c, float a, float y0, float z0, float b, float y1, float z1)
        {
            F(m, c, a, y0, z0, b, y1, z1);
            F(m, c, -b, y0, z0, -a, y1, z1);
        }

        static void Estrutura(VoxelModel m)
        {
            F(m, Piso, -Lado, -0.64f, -0.40f, Lado, -0.56f, 1.32f);
            Par(m, Casco, Lado - 0.04f, -0.56f, -0.40f, Lado, -0.04f, 1.32f);
            // trilho da capota, com a alavanca vermelha e amarela
            Par(m, Metal, Lado - 0.06f, -0.04f, -0.10f, Lado, 0.02f, 1.16f);
            F(m, Amarelo, -Lado + 0.06f, -0.02f, 1.00f, -Lado + 0.09f, 0.04f, 1.08f);
            // arco da capota, em degraus
            Par(m, Painel, Lado - 0.04f, 0.02f, 1.12f, Lado, 0.30f, 1.16f);
            Par(m, Painel, Lado - 0.12f, 0.30f, 1.12f, Lado - 0.04f, 0.42f, 1.16f);
            Par(m, Painel, Lado - 0.24f, 0.42f, 1.12f, Lado - 0.12f, 0.48f, 1.16f);
            F(m, Painel, -Lado + 0.24f, 0.48f, 1.12f, Lado - 0.24f, 0.52f, 1.16f);
            // assento do piloto, apoio de cabeca amarelo e preto, assento de tras
            foreach (float z in new[] { 0.36f, -0.36f })
            {
                F(m, Lona, -0.18f, -0.48f, z, 0.18f, -0.40f, z + 0.36f);
                F(m, Painel, -0.20f, -0.40f, z - 0.08f, 0.20f, 0.06f, z);
                F(m, Amarelo, -0.10f, 0.06f, z - 0.08f, 0.10f, 0.16f, z);
                F(m, Preto, -0.04f, 0.06f, z - 0.08f, 0.00f, 0.16f, z);
            }
        }

        static void PainelFrontal(VoxelModel m)
        {
            F(m, Painel, -Lado, -0.28f, 1.16f, Lado, 0.08f, 1.32f);
            // quebra-sol e capo que desce a frente
            F(m, Preto, -Lado, 0.08f, 1.12f, Lado, 0.12f, 1.20f);
            F(m, Casco, -Lado, 0.08f, 1.20f, Lado, 0.12f, 1.32f);
            F(m, Preto, -0.32f, 0.04f, 1.32f, 0.32f, 0.08f, 1.56f);
            F(m, Casco, -0.24f, 0.00f, 1.56f, 0.24f, 0.04f, 1.84f);

        }

        // telas e visor em voxel fino (5 mm); medidas em centimetros
        static void Finos(Transform root)
        {
            foreach (float x in new[] { -0.50f, 0.20f })
                CabinDecor.Piece(root, "Tela", new Vector3(x, -0.03f, 1.145f), m =>
                {
                    CabinDecor.B(m, Preto, -7f, -7f, 0f, 7f, 8f, 1.5f);
                    CabinDecor.B(m, Azul, -5f, 0f, -0.5f, 5f, 6f, 0f);
                    CabinDecor.B(m, Lona, -5f, -5f, -0.5f, 5f, 0f, 0f);
                    CabinDecor.B(m, Claro, -3f, -0.5f, -1f, 3f, 0f, -0.5f);
                    CabinDecor.B(m, Verde, -0.5f, -3f, -1f, 0.5f, 4f, -0.5f);
                    for (int i = 0; i < 5; i++) CabinDecor.B(m, Claro, -6f + i * 2.7f, -6.5f, -0.5f, -5f + i * 2.7f, -5.5f, 0f);
                });
            // visor no alto do painel: moldura fina e reticulo pequeno; o meio fica aberto para ver a pista
            CabinDecor.Piece(root, "Visor", new Vector3(Meio, 0.12f, 1.14f), m =>
            {
                CabinDecor.B(m, Preto, -7f, 0f, 0f, -6f, 13f, 0.5f);
                CabinDecor.B(m, Preto, 6f, 0f, 0f, 7f, 13f, 0.5f);
                CabinDecor.B(m, Preto, -7f, 13f, 0f, 7f, 14f, 0.5f);
                CabinDecor.B(m, Verde, -2f, 9f, 0f, -0.5f, 9.5f, 0.5f);
                CabinDecor.B(m, Verde, 0.5f, 9f, 0f, 2f, 9.5f, 0.5f);
                CabinDecor.B(m, Verde, 0f, 10f, 0f, 0.5f, 11.5f, 0.5f);
                CabinDecor.B(m, Preto, -8f, 0f, -0.5f, 8f, 2f, 1f);
                for (int i = 0; i < 5; i++) CabinDecor.B(m, Ambar, -6f + i * 2.7f, 0.5f, -1f, -5f + i * 2.7f, 1.5f, -0.5f);
            });
        }

        static void Consoles(VoxelModel m)
        {
            foreach (float s in new[] { -1f, 1f })
            {
                float a = s < 0 ? -Lado + 0.04f : 0.36f, b = s < 0 ? -0.36f : Lado - 0.04f;
                F(m, Painel, a, -0.28f, 0.40f, b, -0.16f, 1.12f);
                for (int i = 0; i < 8; i++)
                {
                    float z = 0.48f + i * 0.08f;
                    F(m, i % 3 == 0 ? Vermelho : Claro, a + 0.04f, -0.16f, z, a + 0.08f, -0.12f, z + 0.04f);
                    F(m, Metal, a + 0.12f, -0.16f, z, a + 0.16f, -0.12f, z + 0.04f);
                }
            }
        }
    }
}
