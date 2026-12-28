using System.Collections.Generic;
using UnityEngine;

namespace Aviao.Voxels
{
    /// <summary>
    /// Gera os voxels do Guarani G-180 (monomotor de asa baixa, 4 lugares) a partir das medidas da ficha
    /// docs/arte/avioes/aviao-01.md. Nao usa a Unity (so structs simples), entao da para rodar fora dela
    /// (veja tools/guarani_preview.py, que gera as imagens de previa e o arquivo .vox).
    ///
    /// Como funciona: para cada cubinho (voxel) da grade, olhamos o centro dele (em metros) e perguntamos
    /// "esse ponto esta dentro da fuselagem? da asa? da cauda?". Se sim, o voxel recebe cor e parte.
    /// Depois, "passes" de acabamento abrem janelas, desenham portas, entrada de ar, registro GA-001 etc.
    ///
    /// Medidas (metros, origem = centro de massa, +Z frente, +Y cima, +X direita):
    ///  - voxel 0,08 m; o voxel i ocupa de i*0,08 a (i+1)*0,08; espelho em X: x -> -1-x.
    ///  - spinner em z = +3,0; cauda em z = -4,6; envergadura 10,8; topo da deriva y = +1,2; rodas em y = -1,12.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public static class GuaraniVoxelGenerator
    {
        public const float VoxelSize = 0.08f;
        /// <summary>Parte de baixo das rodas (m). 14 voxels abaixo da origem (ficha: -1,1 m).</summary>
        public const float GroundOffsetM = -1.12f;
        public const string PropellerPart = "Propeller";
        /// <summary>Centro do cubo da helice (m, no espaco do aviao).</summary>
        public static readonly Vector3 HubPosition = new Vector3(0f, 0.08f, 2.64f);

        // ---- Paleta da ficha (secao 4) ----
        static readonly Color32 Branco = new Color32(238, 240, 238, 255);
        static readonly Color32 Verde = new Color32(32, 146, 88, 255);
        static readonly Color32 Amarelo = new Color32(252, 196, 24, 255);
        static readonly Color32 Laranja = new Color32(226, 92, 38, 255);
        static readonly Color32 Grafite = new Color32(58, 64, 70, 255);
        static readonly Color32 Vidro = new Color32(62, 112, 150, 255);
        static readonly Color32 Metal = new Color32(130, 135, 142, 255);
        static readonly Color32 Agua = new Color32(0, 150, 150, 255);

        // ---- Perfil da fuselagem ao longo de Z (da cauda ao nariz) ----
        //                                      cauda                                       parabrisa      capo
        static readonly float[] PZ = { -4.60f, -4.00f, -3.00f, -2.00f, -1.40f, -0.80f, 0.30f, 1.10f, 1.28f, 1.90f, 2.56f };
        static readonly float[] PW = { 0.08f, 0.14f, 0.24f, 0.40f, 0.52f, 0.56f, 0.56f, 0.56f, 0.54f, 0.48f, 0.42f }; // meia-largura
        static readonly float[] PB = { -0.02f, -0.12f, -0.28f, -0.46f, -0.56f, -0.60f, -0.60f, -0.60f, -0.56f, -0.52f, -0.46f }; // barriga
        static readonly float[] PT = { 0.14f, 0.20f, 0.30f, 0.46f, 0.60f, 0.70f, 0.70f, 0.40f, 0.40f, 0.35f, 0.30f }; // topo

        const float NoseZ = 2.56f;     // frente do capo (depois vem o spinner)
        const float WingHalfSpan = 5.28f;
        const float WingTipEnd = 5.44f; // fim da aleta
        static readonly float Dihedral = Mathf.Tan(8f * Mathf.Deg2Rad);

        // Deriva (z, y) no plano central; espessura de 2 voxels
        static readonly float[] FinZ = { -2.10f, -2.60f, -3.10f, -3.50f, -3.80f, -4.05f, -4.30f, -4.42f, -4.55f, -4.55f, -2.10f };
        static readonly float[] FinY = { 0.40f, 0.52f, 0.74f, 0.95f, 1.12f, 1.19f, 1.12f, 0.95f, 0.30f, 0.00f, 0.00f };

        // Letras 3x5 do registro "GA-001" (linha de cima primeiro)
        static readonly Dictionary<char, string[]> Font = new Dictionary<char, string[]>
        {
            { 'G', new[] { "111", "100", "101", "101", "111" } },
            { 'A', new[] { "111", "101", "111", "101", "101" } },
            { '-', new[] { "000", "000", "111", "000", "000" } },
            { '0', new[] { "111", "101", "101", "101", "111" } },
            { '1', new[] { "010", "110", "010", "010", "111" } },
        };

        static float C(int i) { return (i + 0.5f) * VoxelSize; }

        static float Interp(float[] xs, float[] vs, float x)
        {
            if (x <= xs[0]) return vs[0];
            for (int i = 1; i < xs.Length; i++)
                if (x <= xs[i]) return Mathf.Lerp(vs[i - 1], vs[i], (x - xs[i - 1]) / (xs[i] - xs[i - 1]));
            return vs[vs.Length - 1];
        }

        static bool InPoly(float[] pz, float[] py, float z, float y)
        {
            bool inside = false;
            for (int i = 0, j = pz.Length - 1; i < pz.Length; j = i++)
                if ((py[i] > y) != (py[j] > y) && z < (pz[j] - pz[i]) * (y - py[i]) / (py[j] - py[i]) + pz[i]) inside = !inside;
            return inside;
        }

        /// <summary>Parte da fuselagem a que um voxel pertence, pelo indice Z (separa cauda, cabine e motor).</summary>
        static string BodyPart(int iz)
        {
            if (iz >= 16) return PlaneParts.Engine;      // z >= 1,28 m (parede de fogo)
            if (iz <= -33) return PlaneParts.Tail;       // z < -2,56 m
            return PlaneParts.Fuselage;
        }

        // ------------------------------------------------------------------
        public static VoxelModel Generate()
        {
            var m = new VoxelModel(VoxelSize);

            for (int iz = -60; iz <= 40; iz++)
                for (int iy = -16; iy <= 18; iy++)
                    for (int ix = -72; ix <= 71; ix++)
                    {
                        float x = C(ix), y = C(iy), z = C(iz);
                        Color32 col; string part;

                        if (InFuselage(x, y, z))
                            m.Set(ix, iy, iz, BodyColor(x, y, z), BodyPart(iz));
                        else if (WingShape(x, y, z, out col))
                            m.Set(ix, iy, iz, col, x > 0 ? PlaneParts.WingRight : PlaneParts.WingLeft);
                        else if (WingletShape(x, y, z))
                            m.Set(ix, iy, iz, Laranja, x > 0 ? PlaneParts.WingRight : PlaneParts.WingLeft);
                        else if (StabShape(x, y, z, out col))
                            m.Set(ix, iy, iz, col, PlaneParts.Tail);
                        else if (FinShape(x, y, z, out col))
                            m.Set(ix, iy, iz, col, BodyPart(iz));
                        else if (GearShape(x, y, z, out col, out part))
                            m.Set(ix, iy, iz, col, part);
                    }

            Windshield(m);
            SideWindows(m);
            RearGlass(m);
            Doors(m);
            AirIntake(m);
            Spinner(m);
            Exhaust(m);
            Registration(m);
            Propeller(m);
            return m;
        }

        // ---------------- formas ----------------

        static bool InFuselage(float x, float y, float z)
        {
            if (z < PZ[0] || z >= NoseZ) return false;
            float hw = Interp(PZ, PW, z), yb = Interp(PZ, PB, z), yt = Interp(PZ, PT, z);
            float ax = Mathf.Abs(x);
            if (ax > hw) return false;
            float u = ax / hw;
            float mid = (yb + yt) * 0.5f, half = (yt - yb) * 0.5f;
            float dy = y - mid;
            // em cima mais arredondada (expoente 2,6), embaixo mais reta (expoente 6)
            float p = dy > 0f ? 2.6f : 6f;
            float lim = half * Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Pow(u, p)), 1f / p);
            return Mathf.Abs(dy) <= lim;
        }

        // Pintura: faixa verde em "onda" diagonal, fio amarelo embaixo, capo antirreflexo e barriga do capo em grafite.
        static Color32 BodyColor(float x, float y, float z)
        {
            float ax = Mathf.Abs(x);
            if (z >= 1.10f && y > Interp(PZ, PT, z) - 0.10f && ax < 0.36f) return Grafite;
            if (z >= 1.28f && y < Interp(PZ, PB, z) + 0.10f && ax < 0.32f) return Grafite;

            float t = 2.5f - z;
            float c = -0.30f + 0.085f * t + 0.03f * Mathf.Sin(t * 1.2f);
            float half = z > -1.5f ? 0.17f : 0.17f + 0.08f * Mathf.Min(1f, (-1.5f - z) / 3f);
            float d = y - c;
            if (Mathf.Abs(d) <= half) return Verde;
            if (d < -half && d >= -half - 0.08f) return Amarelo;
            return Branco;
        }

        // Asa semi-afilada: bordo de ataque enflechado, bordo de fuga reto, diedro de 8 graus, filete verde na raiz.
        static bool WingShape(float x, float y, float z, out Color32 col)
        {
            col = Branco;
            float ax = Mathf.Abs(x);
            if (ax >= WingHalfSpan) return false;
            float le = 0.5f - 0.7f * ax / 5.4f;
            const float te = -1.3f;
            if (z > le || z < te) return false;
            float c = (le - z) / (le - te);
            float yc = -0.35f + ax * Dihedral;
            float t = Mathf.Lerp(0.22f, 0.14f, ax / 5.4f) + 0.14f * Mathf.Clamp01(1f - (ax - 0.5f) / 0.6f); // carenagem na raiz
            float f = c < 0.3f ? 0.55f + 0.45f * (c / 0.3f) : 1f - 0.5f * ((c - 0.3f) / 0.7f);
            float th = Mathf.Max(0.09f, t * f);
            if (Mathf.Abs(y - yc) > th * 0.5f) return false;
            if (ax < 0.95f && y > yc + 0.02f) col = Verde;
            // linhas de flap (ax 0,95 a 2,92) e de aileron (3,0 a 5,1): uma fileira de voxels grafite perto do bordo de fuga
            else if (ax > 0.95f && ax < 5.1f && Mathf.Abs(z - (le - 0.72f * (le - te))) <= 0.04f) col = Grafite;
            else if (ax >= 2.92f && ax < 3.0f && c > 0.72f) col = Grafite;
            return true;
        }

        // Aleta de ponta de asa (0,3 m para cima), laranja
        static bool WingletShape(float x, float y, float z)
        {
            float ax = Mathf.Abs(x);
            if (ax < WingHalfSpan || ax >= WingTipEnd) return false;
            float yTip = -0.35f + 5.35f * Dihedral;
            float h = y - (yTip - 0.07f);
            if (h < 0f || h > 0.43f) return false;
            float k = Mathf.Clamp01((h - 0.07f) / 0.36f);
            float zLe = -0.19f - 0.45f * k;
            float zTe = -1.3f + 0.15f * k;
            return z <= zLe && z >= zTe;
        }

        // Estabilizador horizontal fixo, pontas arredondadas, profundor separado por uma linha grafite
        static bool StabShape(float x, float y, float z, out Color32 col)
        {
            col = Branco;
            float ax = Mathf.Abs(x);
            if (ax >= 1.5f) return false;
            float le = -3.45f - 0.15f * ax, te = -4.45f;
            float lo = te, hi = le;
            if (ax > 1.0f)
            {
                float q = (ax - 1.0f) / 0.5f;
                float k = Mathf.Sqrt(Mathf.Max(0f, 1f - q * q));
                if (k <= 0f) return false;
                float mid = (le + te) * 0.5f, half = (le - te) * 0.5f * k;
                lo = mid - half; hi = mid + half;
            }
            if (z < lo || z > hi) return false;
            float th = Mathf.Lerp(0.12f, 0.09f, ax / 1.5f);
            if (Mathf.Abs(y - 0.06f) > th * 0.5f) return false;
            float hinge = -4.45f + 0.33f * 1.0f;
            if (Mathf.Abs(z - hinge) <= 0.04f) col = Grafite;
            return true;
        }

        // Deriva alta, arredondada no topo, com aleta dorsal longa; "sol" amarelo
        static bool FinShape(float x, float y, float z, out Color32 col)
        {
            col = Verde;
            if (Mathf.Abs(x) >= 0.08f) return false;
            if (!InPoly(FinZ, FinY, z, y)) return false;
            float dz = z + 3.98f, dy = y - 0.84f;
            if (dz * dz + dy * dy <= 0.20f * 0.20f) col = Amarelo;
            return true;
        }

        // Trem triciclo FIXO: haste de metal, pneu grafite e "calca" laranja em forma de gota
        static bool GearShape(float x, float y, float z, out Color32 col, out string part)
        {
            col = Metal; part = null;
            if (y > -0.45f) return false;
            float ax = Mathf.Abs(x);

            // rodas principais (x = +-1,55; z = -0,30)
            if (ax > 0.4f && ax < 1.8f && z < 0.4f && z > -1.0f)
            {
                part = x > 0f ? PlaneParts.GearRight : PlaneParts.GearLeft;
                float u = (z + 0.80f) / 1.0f;
                float dxp = Mathf.Abs(ax - 1.55f);
                if (u >= 0f && u <= 1f && dxp <= 0.12f)
                {
                    float h = u < 0.35f ? 0.19f * Mathf.Sqrt(Mathf.Max(0f, 1f - ((0.35f - u) / 0.35f) * ((0.35f - u) / 0.35f)))
                                        : 0.19f * (1f - (u - 0.35f) / 0.65f * 0.85f);
                    float r = dxp / 0.15f;
                    h *= Mathf.Sqrt(Mathf.Max(0f, 1f - r * r));
                    if (Mathf.Abs(y + 0.79f) <= h) { col = Laranja; return true; }
                }
                if (Mathf.Abs(ax - 1.55f) <= 0.075f)
                {
                    float dyw = y + 0.90f, dzw = z + 0.30f;
                    if (dyw * dyw + dzw * dzw <= 0.22f * 0.22f) { col = Grafite; return true; }
                }
                if (ax >= 0.5f && ax <= 1.5f && Mathf.Abs(z + 0.32f) <= 0.08f)
                {
                    float ys = -0.58f - 0.24f * (ax - 0.5f);
                    if (Mathf.Abs(y - ys) <= 0.07f) { col = Metal; return true; }
                }
                return false;
            }

            // roda do nariz (z = 1,70)
            if (ax < 0.3f && z > 1.25f && z < 2.15f)
            {
                part = PlaneParts.GearFront;
                float u = (z - 1.35f) / 0.7f;
                if (u >= 0f && u <= 1f && ax <= 0.14f)
                {
                    float h = u < 0.35f ? 0.15f * Mathf.Sqrt(Mathf.Max(0f, 1f - ((0.35f - u) / 0.35f) * ((0.35f - u) / 0.35f)))
                                        : 0.15f * (1f - (u - 0.35f) / 0.65f * 0.85f);
                    float r = ax / 0.17f;
                    h *= Mathf.Sqrt(Mathf.Max(0f, 1f - r * r));
                    if (Mathf.Abs(y + 0.84f) <= h) { col = Laranja; return true; }
                }
                if (ax <= 0.075f)
                {
                    float dyw = y + 0.95f, dzw = z - 1.70f;
                    if (dyw * dyw + dzw * dzw <= 0.17f * 0.17f) { col = Grafite; return true; }
                    if (Mathf.Abs(z - 1.68f) <= 0.08f && y >= -0.74f) { col = Metal; return true; }
                }
                return false;
            }
            return false;
        }

        // ---------------- acabamento ----------------

        /// <summary>Acha o voxel mais alto de uma coluna (x, z) que pertence a uma das partes; false se nao houver.</summary>
        static bool TopOf(VoxelModel m, int ix, int iz, string partA, string partB, out int iy)
        {
            for (iy = 20; iy >= -16; iy--)
                if (m.TryGet(ix, iy, iz, out VoxelModel.Voxel v) && (v.PartName == partA || v.PartName == partB)) return true;
            return false;
        }

        // Para-brisa inclinado de peca unica, sem pilar central
        static void Windshield(VoxelModel m)
        {
            for (int iz = 4; iz <= 13; iz++)          // z de 0,32 a 1,12
                for (int ix = -6; ix <= 5; ix++)      // 12 voxels = 0,96 m de largura
                    if (TopOf(m, ix, iz, PlaneParts.Fuselage, PlaneParts.Fuselage, out int iy))
                    {
                        m.TryGet(ix, iy, iz, out VoxelModel.Voxel v);
                        m.Set(ix, iy, iz, Vidro, v.PartName);
                    }
        }

        static bool InSideWindow(float y, float z)
        {
            bool front = z >= 0.08f && z <= 0.80f;      // janela da porta
            bool rear = z >= -1.45f && z <= -0.08f;     // janela comprida de tras
            if (!front && !rear) return false;
            return y >= 0.22f && y <= Interp(PZ, PT, z) - 0.12f;
        }

        /// <summary>Acha o voxel de fuselagem mais externo de uma linha (y, z) de um lado. 0 = direita, 1 = esquerda.</summary>
        static bool OuterX(VoxelModel m, int side, int iy, int iz, out int ix)
        {
            if (side == 0)
            {
                for (ix = 10; ix >= 0; ix--)
                    if (m.TryGet(ix, iy, iz, out VoxelModel.Voxel v) && v.PartName == PlaneParts.Fuselage) return true;
            }
            else
            {
                for (ix = -11; ix <= -1; ix++)
                    if (m.TryGet(ix, iy, iz, out VoxelModel.Voxel v) && v.PartName == PlaneParts.Fuselage) return true;
            }
            ix = 0;
            return false;
        }

        // Duas janelas por lado, rebaixadas 1 voxel (a moldura branca aparece com a luz)
        static void SideWindows(VoxelModel m)
        {
            for (int side = 0; side < 2; side++)
                for (int iz = -19; iz <= 9; iz++)
                    for (int iy = 0; iy <= 12; iy++)
                    {
                        if (!InSideWindow(C(iy), C(iz))) continue;
                        if (!OuterX(m, side, iy, iz, out int ix)) continue;
                        int inward = side == 0 ? ix - 1 : ix + 1;
                        if (!m.Has(inward, iy, iz)) continue;
                        m.Remove(ix, iy, iz);
                        m.TryGet(inward, iy, iz, out VoxelModel.Voxel v);
                        m.Set(inward, iy, iz, Vidro, v.PartName);
                    }
        }

        // Vidro traseiro envolvente em "gota": cobre os lados e o topo no fim da cabine
        static void RearGlass(VoxelModel m)
        {
            for (int iz = -24; iz <= -17; iz++)   // z de -1,9 a -1,35
                for (int iy = 3; iy <= 12; iy++)
                    for (int ix = -9; ix <= 8; ix++)
                    {
                        if (!m.TryGet(ix, iy, iz, out VoxelModel.Voxel v) || v.PartName != PlaneParts.Fuselage) continue;
                        bool exposed = !m.Has(ix + 1, iy, iz) || !m.Has(ix - 1, iy, iz) || !m.Has(ix, iy + 1, iz);
                        if (exposed) m.Set(ix, iy, iz, Vidro, v.PartName);
                    }
        }

        // Linha de porta em verde-agua (nos DOIS lados) e macanetas de metal
        static void Doors(VoxelModel m)
        {
            for (int side = 0; side < 2; side++)
                for (int iz = 0; iz <= 11; iz++)
                    for (int iy = -5; iy <= 12; iy++)
                    {
                        if (!OuterX(m, side, iy, iz, out int ix)) continue;
                        if (InSideWindow(C(iy), C(iz))) continue;
                        bool line = (iz == 0 || iz == 11) && iy >= -5 && C(iy) <= Interp(PZ, PT, C(iz)) - 0.12f
                                    || (iy == -5 && iz >= 0 && iz <= 11);
                        if (line) m.Set(ix, iy, iz, Agua, PlaneParts.Fuselage);
                        if (iy == 1 && iz >= 2 && iz <= 4)
                        {
                            m.Set(ix, iy, iz, Metal, PlaneParts.Fuselage);
                            m.Set(side == 0 ? ix + 1 : ix - 1, iy, iz, Metal, PlaneParts.Fuselage); // macaneta saliente
                        }
                    }
        }

        // Entrada de ar grande e oval no queixo, com aro amarelo
        static void AirIntake(VoxelModel m)
        {
            const float cy = -0.27f;
            for (int iz = 28; iz <= 31; iz++)
                for (int iy = -10; iy <= 0; iy++)
                    for (int ix = -5; ix <= 4; ix++)
                    {
                        if (!m.TryGet(ix, iy, iz, out VoxelModel.Voxel v)) continue;
                        float dx = C(ix), dy = C(iy) - cy;
                        float qIn = dx * dx / (0.22f * 0.22f) + dy * dy / (0.09f * 0.09f);
                        float qOut = dx * dx / (0.30f * 0.30f) + dy * dy / (0.17f * 0.17f);
                        if (qIn <= 1f)
                        {
                            if (iz >= 29) m.Remove(ix, iy, iz);
                            else m.Set(ix, iy, iz, Grafite, v.PartName);
                        }
                        else if (qOut <= 1f)
                            m.Set(ix, iy, iz, iz == 31 ? Amarelo : Grafite, v.PartName);
                    }
        }

        // Spinner longo: verde com a ponta amarela
        static void Spinner(VoxelModel m)
        {
            float[] r = { 0.21f, 0.19f, 0.16f, 0.12f, 0.07f };
            for (int k = 0; k < r.Length; k++)
            {
                int iz = 32 + k;
                for (int iy = -8; iy <= 10; iy++)
                    for (int ix = -4; ix <= 3; ix++)
                    {
                        float dx = C(ix), dy = C(iy) - HubPosition.y;
                        if (dx * dx + dy * dy <= r[k] * r[k]) m.Set(ix, iy, iz, k >= 3 ? Amarelo : Verde, PlaneParts.Engine);
                    }
            }
        }

        // Escapamento de metal embaixo da cabine (lado direito)
        static void Exhaust(VoxelModel m)
        {
            for (int iz = 4; iz <= 13; iz++)
                for (int iy = -9; iy <= -8; iy++)
                    for (int ix = 2; ix <= 3; ix++) m.Set(ix, iy, iz, Metal, PlaneParts.Fuselage);
        }

        // Matricula fantasia GA-001 em verde-agua, em cima das duas asas (le-se de cima, com o nariz para cima)
        static void Registration(VoxelModel m)
        {
            const string text = "GA-001";
            for (int side = 0; side < 2; side++)
            {
                string wing = side == 0 ? PlaneParts.WingRight : PlaneParts.WingLeft;
                int x0 = side == 0 ? 20 : -43;
                for (int ci = 0; ci < text.Length; ci++)
                {
                    string[] g = Font[text[ci]];
                    for (int row = 0; row < 5; row++)
                        for (int col = 0; col < 3; col++)
                        {
                            if (g[row][col] != '1') continue;
                            int ix = x0 + ci * 4 + col;
                            int iz = -5 - row;               // linha de cima = mais perto do nariz
                            if (TopOf(m, ix, iz, wing, wing, out int iy)) m.Set(ix, iy, iz, Agua, wing);
                        }
                }
            }
        }

        // Helice de 3 pas (parte propria, gira em volta do eixo Z). Ponta laranja para enxergar bem.
        static void Propeller(VoxelModel m)
        {
            float[] ang = { 90f, 210f, 330f };
            for (int iz = 32; iz <= 33; iz++)
                for (int iy = -12; iy <= 13; iy++)
                    for (int ix = -13; ix <= 12; ix++)
                    {
                        float dx = C(ix), dy = C(iy) - HubPosition.y;
                        for (int b = 0; b < 3; b++)
                        {
                            float a = ang[b] * Mathf.Deg2Rad;
                            float along = dx * Mathf.Cos(a) + dy * Mathf.Sin(a);
                            float across = -dx * Mathf.Sin(a) + dy * Mathf.Cos(a);
                            if (along < 0.12f || along > 0.925f) continue;
                            float hw = 0.135f - 0.07f * (along - 0.12f) / 0.8f;
                            if (Mathf.Abs(across) > hw) continue;
                            // onde ja existe spinner (parte do motor, que nao gira) a helice nao entra:
                            // assim o spinner fica inteiro e as pas nascem na borda dele
                            if (m.Has(ix, iy, iz)) break;
                            m.Set(ix, iy, iz, along > 0.78f ? Laranja : Grafite, PropellerPart);
                            break;
                        }
                    }
        }
    }
}
