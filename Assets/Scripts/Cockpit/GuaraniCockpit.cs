using UnityEngine;
using Aviao.Voxels;
using static Aviao.Cockpit.CockpitBuilder;

namespace Aviao.Cockpit
{
    /// <summary>
    /// Cabine propria do Guarani G-180 (asa baixa, 4 lugares), inspirada no interior de um monomotor
    /// leve classico, com desenho original e sem marcas: dois assentos lado a lado, dois manches,
    /// para-brisa de peca unica, portas dos dois lados e banco traseiro. Os relogios sao os mesmos
    /// de CockpitInstruments, na frente do piloto (assento esquerdo).
    ///
    /// A geometria usa o mesmo "espaco de cabine" da CockpitBuilder; o objeto inteiro e deslocado
    /// (Offset) para o olho ficar no lugar certo do Guarani. Nesse espaco, o meio do aviao e x = Meio.
    /// </summary>
    public static class GuaraniCockpit
    {
        // Olho do piloto no aviao = CockpitBuilder.Eye + Offset = (-0,26; 0,45; 0,35).
        public static readonly Vector3 Offset = new Vector3(-0.12f, 0.15f, -0.41f);
        const float Meio = 0.12f;  // eixo do aviao
        const float Lado = 0.64f;  // meia largura da cabine (parede de fora)

        static readonly Color32 Carpete = new Color32(46, 40, 38, 255);
        static readonly Color32 Forro = new Color32(214, 204, 184, 255);
        static readonly Color32 Couro = new Color32(176, 132, 90, 255);
        static readonly Color32 CouroEscuro = new Color32(120, 84, 56, 255);
        static readonly Color32 Verde = new Color32(32, 146, 88, 255);
        static readonly Color32 Laranja = new Color32(226, 92, 38, 255);
        static readonly Color32 Grafite = new Color32(58, 64, 70, 255);
        static readonly Color32 Painel = new Color32(52, 56, 62, 255);
        static readonly Color32 Preto = new Color32(12, 13, 16, 255);
        static readonly Color32 Metal = new Color32(140, 145, 152, 255);
        static readonly Color32 Claro = new Color32(222, 224, 228, 255);
        static readonly Color32 TelaVerde = new Color32(90, 230, 140, 255);
        static readonly Color32 TelaAmbar = new Color32(255, 180, 60, 255);
        static readonly Color32 Vermelho = new Color32(205, 45, 40, 255);

        const string Shell = "Shell", Manche = "Yoke", Manche2 = "Yoke2", Manete = "Throttle";

        public static GameObject Build(Transform planeRoot)
        {
            var root = new GameObject(RootName);
            root.transform.SetParent(planeRoot, false);
            root.transform.localPosition = Offset;

            var model = new VoxelModel(VoxelSize);
            Casco(model);
            PainelFrontal(model);
            Bancos(model);
            UmManche(model, Manche, YokePivot.x, 0.30f, 0.12f);
            UmManche(model, Manche2, 0.42f, 0.24f, -0.02f); // o do copiloto fica abaixo da tela: a ponta dele se misturava com a sua
            // manete de potencia (preta): punho na frente e haste dentro da fenda
            Box(model, Manete, Preto, ThrottleSlotX - 0.02f, -0.04f, 1.08f, ThrottleSlotX + 0.02f, 0.00f, 1.12f);
            Box(model, Manete, Metal, ThrottleSlotX - 0.02f, -0.04f, 1.12f, ThrottleSlotX + 0.02f, 0.00f, 1.20f);

            Texture2D palette = model.CreatePaletteTexture();
            Material mat = CreateMaterial(palette);

            MakePart(root.transform, "Shell", model, Shell, palette, mat, Vector3.zero);
            GameObject yoke = MakePart(root.transform, "Yoke", model, Manche, palette, mat, YokePivot);
            GameObject yoke2 = MakePart(root.transform, "YokeCopiloto", model, Manche2, palette, mat,
                new Vector3(0.42f, YokePivot.y, YokePivot.z));
            GameObject thr = MakePart(root.transform, "ThrottleKnob", model, Manete, palette, mat,
                new Vector3(ThrottleSlotX, KnobBaseY, KnobZ));

            var eye = new GameObject(EyeName);
            eye.transform.SetParent(root.transform, false);
            eye.transform.localPosition = new Vector3(EyeX, EyeY, EyeZ);
            eye.transform.localRotation = Quaternion.Euler(EyePitchDownDeg, 0f, 0f);

            var ins = root.AddComponent<CockpitInstruments>();
            ins.Yoke = yoke.transform;
            ins.Yoke2 = yoke2.transform;
            ins.YokeRollDeg = 3f; // volante largo e na beira da tela: girando muito, uma ponta parecia outra peca
            ins.ThrottleKnob = thr.transform; // o trem e fixo: nao ha alavanca
            ins.Initialize();
            return root;
        }

        // caixa simetrica em relacao ao eixo do aviao: de Meio+a ate Meio+b, e o espelho
        static void Par(VoxelModel m, Color32 c, float a, float y0, float z0, float b, float y1, float z1)
        {
            Box(m, Shell, c, Meio + a, y0, z0, Meio + b, y1, z1);
            Box(m, Shell, c, Meio - b, y0, z0, Meio - a, y1, z1);
        }

        static void Faixa(VoxelModel m, Color32 c, float y0, float z0, float y1, float z1, float meia)
        {
            Box(m, Shell, c, Meio - meia, y0, z0, Meio + meia, y1, z1);
        }

        static void Casco(VoxelModel m)
        {
            Faixa(m, Carpete, -0.76f, -0.40f, -0.68f, 1.32f, Lado);
            // laterais: forro claro, friso laranja e peitoril verde (as janelas ficam abertas acima)
            Par(m, Forro, Lado - 0.08f, -0.68f, -0.40f, Lado, -0.08f, 1.32f);
            Par(m, Laranja, Lado - 0.08f, -0.08f, -0.40f, Lado, -0.04f, 1.20f);
            Par(m, Verde, Lado - 0.12f, -0.04f, -0.40f, Lado, 0.04f, 1.12f);
            // portas: apoio de braco e macaneta
            Par(m, CouroEscuro, Lado - 0.12f, -0.24f, 0.56f, Lado - 0.08f, -0.16f, 0.96f);
            Par(m, Metal, Lado - 0.12f, -0.12f, 0.80f, Lado - 0.08f, -0.08f, 0.92f);
            // colunas do para-brisa e das portas, teto de forro claro
            Par(m, Grafite, Lado - 0.04f, 0.04f, 1.12f, Lado, 0.52f, 1.16f);
            Par(m, Grafite, Lado - 0.08f, 0.04f, 0.36f, Lado, 0.52f, 0.44f);
            Faixa(m, Grafite, 0.52f, 1.12f, 0.56f, 1.16f, Lado);
            Faixa(m, Forro, 0.56f, -0.40f, 0.60f, 1.16f, Lado);
            // luz de teto
            Faixa(m, TelaAmbar, 0.52f, 0.60f, 0.56f, 0.68f, 0.04f);
        }

        static void PainelFrontal(VoxelModel m)
        {
            float esq = Meio - Lado + 0.08f, dir = Meio + Lado - 0.08f;
            Box(m, Shell, Painel, esq, -0.28f, 1.20f, dir, 0.08f, 1.32f);
            // frente do painel, com a fenda da manete
            Box(m, Shell, Painel, esq, -0.28f, 1.16f, 0.12f, 0.08f, 1.20f);
            Box(m, Shell, Painel, 0.12f, -0.28f, 1.16f, 0.16f, -0.04f, 1.20f);
            Box(m, Shell, Painel, 0.16f, -0.28f, 1.16f, dir, 0.08f, 1.20f);
            Box(m, Shell, Preto, 0.12f, -0.04f, 1.20f, 0.16f, 0.08f, 1.24f);
            // mistura (vermelha) e compensador, fixos
            Box(m, Shell, Metal, 0.20f, -0.20f, 1.12f, 0.24f, -0.16f, 1.16f);
            Box(m, Shell, Vermelho, 0.20f, -0.20f, 1.08f, 0.24f, -0.16f, 1.12f);
            Box(m, Shell, Claro, 0.12f, -0.24f, 1.12f, 0.16f, -0.16f, 1.16f);
            // pilha de radios no meio do painel
            for (int i = 0; i < 3; i++)
            {
                float y = 0.04f - i * 0.08f;
                Box(m, Shell, Preto, 0.20f, y - 0.04f, 1.12f, 0.36f, y + 0.02f, 1.16f);
                Box(m, Shell, i == 1 ? TelaAmbar : TelaVerde, 0.24f, y - 0.02f, 1.10f, 0.30f, y, 1.12f);
                Box(m, Shell, Claro, 0.32f, y - 0.02f, 1.10f, 0.34f, y, 1.12f);
            }
            // lado do copiloto: dois mostradores simples e o porta-luvas
            foreach (float x in new[] { 0.44f, 0.56f })
            {
                Box(m, Shell, Metal, x - 0.04f, -0.04f, 1.12f, x + 0.04f, 0.04f, 1.16f);
                Box(m, Shell, Preto, x - 0.02f, -0.02f, 1.08f, x + 0.02f, 0.02f, 1.12f);
            }
            Box(m, Shell, Grafite, 0.40f, -0.20f, 1.12f, 0.60f, -0.12f, 1.16f);
            // quebra-sol do painel e capo grafite baixo a frente
            Box(m, Shell, Preto, esq, 0.08f, 1.12f, dir, 0.12f, 1.16f);
            Box(m, Shell, Grafite, esq, 0.08f, 1.16f, dir, 0.12f, 1.32f);
            Faixa(m, Grafite, 0.04f, 1.32f, 0.08f, 1.56f, 0.40f);
            Faixa(m, Verde, 0.00f, 1.56f, 0.04f, 1.80f, 0.28f);
        }

        static void Bancos(VoxelModel m)
        {
            // dois da frente (piloto a esquerda), a 0,56 m um do outro
            foreach (float x in new[] { -0.16f, 0.40f })
            {
                Box(m, Shell, Couro, x - 0.20f, -0.52f, 0.36f, x + 0.20f, -0.44f, 0.76f);
                Box(m, Shell, Couro, x - 0.20f, -0.44f, 0.32f, x + 0.20f, -0.04f, 0.40f);
                Box(m, Shell, CouroEscuro, x - 0.08f, -0.44f, 0.40f, x + 0.08f, -0.08f, 0.44f);
                Box(m, Shell, CouroEscuro, x - 0.10f, -0.04f, 0.32f, x + 0.10f, 0.12f, 0.40f);
                Box(m, Shell, Metal, x - 0.16f, -0.68f, 0.44f, x + 0.16f, -0.52f, 0.68f);
            }
            // console entre os bancos e banco traseiro para dois
            Faixa(m, Grafite, -0.68f, 0.44f, -0.52f, 1.12f, 0.08f);
            Faixa(m, Couro, -0.52f, -0.32f, -0.40f, 0.00f, 0.48f);
            Faixa(m, Couro, -0.40f, -0.40f, -0.02f, -0.32f, 0.48f);
            Faixa(m, CouroEscuro, -0.40f, -0.32f, -0.04f, -0.28f, 0.04f);
        }

        // manche tipo "chifre de boi" (volante em U). meia = metade da largura; topo = altura das pontas.
        // No do piloto as duas pontas ficam altas e abertas: assim aparecem sempre as duas, nos cantos,
        // sem tapar os relogios (com pontas baixas, na beira da tela, so uma aparecia ao virar).
        static void UmManche(VoxelModel m, string part, float x, float meia, float topo)
        {
            float punho = topo - 0.04f, braco = meia - 0.04f;
            Box(m, part, Metal, x - 0.02f, -0.24f, 1.00f, x + 0.02f, -0.08f, 1.04f);
            Box(m, part, Preto, x - meia, -0.08f, 1.00f, x + meia, -0.04f, 1.04f);
            Box(m, part, Preto, x - meia, -0.04f, 1.00f, x - braco, topo, 1.04f);
            Box(m, part, Preto, x + braco, -0.04f, 1.00f, x + meia, topo, 1.04f);
            Box(m, part, Claro, x - meia, punho, 1.00f, x - braco, topo, 1.04f);
            Box(m, part, Claro, x + braco, punho, 1.00f, x + meia, topo, 1.04f);
        }
    }
}
