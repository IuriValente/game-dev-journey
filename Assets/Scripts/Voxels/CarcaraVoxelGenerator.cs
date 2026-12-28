using UnityEngine;

namespace Aviao.Voxels
{
    /// <summary>
    /// Voxels do Carcara X-9: turboelice de ataque leve e treinamento, asa baixa, dois lugares em fila sob
    /// capota em bolha, trem retratil. Desenho ORIGINAL (4 pas, pontas de asa arredondadas, pintura propria),
    /// sem armas, emblemas ou nomes reais. Medidas em metros: +Z frente, +Y cima, +X direita.
    /// </summary>
    public static class CarcaraVoxelGenerator
    {
        public const float VoxelSize = 0.1f;
        public const float GroundOffsetM = -1.2f;
        public static readonly Vector3 HubPosition = new Vector3(0f, 0.0f, 3.75f);

        static readonly Color32 Claro = new Color32(236, 238, 240, 255);
        static readonly Color32 Escuro = new Color32(44, 92, 168, 255);
        static readonly Color32 Laranja = new Color32(240, 112, 30, 255);
        static readonly Color32 Grafite = new Color32(46, 50, 56, 255);
        static readonly Color32 Vidro = new Color32(62, 112, 150, 255);
        static readonly Color32 Metal = new Color32(128, 132, 140, 255);
        static readonly Color32 Branco = new Color32(234, 236, 238, 255);

        static readonly float[] PZ = { -4.9f, -4.0f, -2.8f, -1.6f, -0.5f, 0.8f, 1.5f, 2.4f, 3.1f, 3.6f };
        static readonly float[] PW = { 0.10f, 0.16f, 0.30f, 0.46f, 0.52f, 0.52f, 0.50f, 0.46f, 0.42f, 0.34f };
        static readonly float[] PB = { 0.00f, -0.14f, -0.34f, -0.52f, -0.60f, -0.60f, -0.58f, -0.54f, -0.46f, -0.34f };
        static readonly float[] PT = { 0.25f, 0.28f, 0.36f, 0.44f, 0.46f, 0.46f, 0.42f, 0.40f, 0.38f, 0.32f };

        static readonly float[] FinZ = { -2.9f, -3.9f, -4.6f, -4.95f, -4.9f };
        static readonly float[] FinY = { 0.30f, 1.55f, 1.65f, 0.25f, 0.10f };

        static readonly float Dihedral = Mathf.Tan(6f * Mathf.Deg2Rad);

        static float C(int i) { return (i + 0.5f) * VoxelSize; }

        static float Interp(float[] xs, float[] vs, float x)
        {
            if (x <= xs[0]) return vs[0];
            for (int i = 1; i < xs.Length; i++)
                if (x <= xs[i]) return Mathf.Lerp(vs[i - 1], vs[i], (x - xs[i - 1]) / (xs[i] - xs[i - 1]));
            return vs[vs.Length - 1];
        }

        public static VoxelModel Generate()
        {
            var m = new VoxelModel(VoxelSize);
            for (int iz = -50; iz <= 36; iz++)
                for (int iy = -12; iy <= 18; iy++)
                    for (int ix = -56; ix <= 55; ix++)
                    {
                        float x = C(ix), y = C(iy), z = C(iz), ax = Mathf.Abs(x);
                        string wing = x > 0 ? PlaneParts.WingRight : PlaneParts.WingLeft;
                        Color32 col;
                        string part;
                        if (Fuselage(x, y, z, out col)) m.Set(ix, iy, iz, col, Body(z));
                        else if (Canopy(x, y, z, out col)) m.Set(ix, iy, iz, col, PlaneParts.Fuselage);
                        else if (Wing(ax, y, z, out col)) m.Set(ix, iy, iz, col, wing);
                        else if (Stabilizer(ax, y, z, out col)) m.Set(ix, iy, iz, col, PlaneParts.Tail);
                        else if (ax < 0.1f && Fin(y, z)) m.Set(ix, iy, iz, y > 1.3f ? Laranja : Escuro, Body(z));
                        else if (Gear(x, y, z, out col, out part)) m.Set(ix, iy, iz, col, part);
                        else if (ax > 0.4f && ax < 0.62f && y > -0.1f && y < 0.1f && z > 2.0f && z < 2.45f)
                            m.Set(ix, iy, iz, Metal, PlaneParts.Engine); // escapamentos
                    }
            Spinner(m);
            Propeller(m);
            return m;
        }

        static string Body(float z)
        {
            if (z >= 1.7f) return PlaneParts.Engine;
            if (z <= -3.0f) return PlaneParts.Tail;
            return PlaneParts.Fuselage;
        }

        static bool Fuselage(float x, float y, float z, out Color32 col)
        {
            col = Claro;
            if (z < PZ[0] || z >= 3.6f) return false;
            float hw = Interp(PZ, PW, z), yb = Interp(PZ, PB, z), yt = Interp(PZ, PT, z);
            float ax = Mathf.Abs(x);
            if (ax > hw) return false;
            float u = ax / hw, mid = (yb + yt) * 0.5f, half = (yt - yb) * 0.5f, dy = y - mid;
            float p = dy > 0f ? 2.4f : 3f;
            if (Mathf.Abs(dy) > half * Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Pow(u, p)), 1f / p)) return false;

            if (y > mid + 0.05f) col = Escuro;
            if (z > 1.4f && y > yt - 0.12f && ax < 0.25f) col = Grafite;            // antirreflexo
            if (z > 3.1f && y < mid - 0.12f && ax < 0.22f) col = Grafite;           // entrada de ar
            if (z > 3.4f) col = Laranja;                                            // aro do capo
            if (z < -2.2f && z > -2.6f) col = Laranja;                              // cinta da cauda
            return true;
        }

        // capota em bolha, comprida, com arco entre os dois assentos
        static bool Canopy(float x, float y, float z, out Color32 col)
        {
            col = Vidro;
            const float z0 = -1.8f, z1 = 1.5f;
            if (z < z0 || z > z1) return false;
            float t = (z - z0) / (z1 - z0);
            float h = 0.50f * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Clamp(t, 0.05f, 0.97f)), 0.6f);
            float baseY = Interp(PZ, PT, z) - 0.08f, hw = 0.38f, ax = Mathf.Abs(x);
            if (y < baseY || ax > hw) return false;
            float top = baseY + h * Mathf.Sqrt(Mathf.Max(0f, 1f - (ax / hw) * (ax / hw) * 0.75f));
            if (y > top) return false;
            if (Mathf.Abs(z + 0.3f) < 0.06f || y < baseY + 0.1f) col = Grafite;
            return true;
        }

        static bool Wing(float ax, float y, float z, out Color32 col)
        {
            col = Claro;
            const float half = 5.2f;
            float k = Mathf.Min(1f, ax / half);
            float le = 0.75f - 0.55f * k, te = -1.15f + 0.20f * k, yc = -0.38f + ax * Dihedral;
            if (ax < half)
            {
                if (z > le || z < te) return false;
                float th = Mathf.Lerp(0.26f, 0.12f, k);
                if (Mathf.Abs(y - yc) > th * 0.5f) return false;
                if (ax > 4.3f) col = Laranja;
                else if (ax > 4.1f) col = Branco;
                else if (ax > 0.9f && z < te + 0.35f && z > te + 0.25f) col = Grafite; // flaps e ailerons
                return true;
            }
            // ponta arredondada
            float dz = (z - (le + te) * 0.5f) / ((le - te) * 0.5f), dy = (y - yc) / 0.14f, dx = (ax - half) / 0.35f;
            col = Laranja;
            return dz * dz + dy * dy + dx * dx <= 1f;
        }

        static bool Stabilizer(float ax, float y, float z, out Color32 col)
        {
            col = Claro;
            if (ax >= 2.0f) return false;
            float le = -3.7f - 0.35f * ax / 2f, te = -4.65f;
            if (z > le || z < te || Mathf.Abs(y - 0.15f) > 0.06f) return false;
            if (ax > 1.6f) col = Laranja;
            else if (Mathf.Abs(z - (te + 0.35f)) <= 0.05f) col = Grafite;
            return true;
        }

        static bool Fin(float y, float z)
        {
            bool inside = false;
            for (int i = 0, j = FinZ.Length - 1; i < FinZ.Length; j = i++)
                if ((FinY[i] > y) != (FinY[j] > y) && z < (FinZ[j] - FinZ[i]) * (y - FinY[i]) / (FinY[j] - FinY[i]) + FinZ[i])
                    inside = !inside;
            return inside;
        }

        // trem triciclo retratil (o botao do trem esconde estas pecas)
        static bool Gear(float x, float y, float z, out Color32 col, out string part)
        {
            col = Metal;
            part = null;
            float ax = Mathf.Abs(x);
            if (y > -0.45f) return false;
            if (ax > 1.1f && ax < 1.5f)
            {
                part = x > 0 ? PlaneParts.GearRight : PlaneParts.GearLeft;
                float dy = y + 0.97f, dz = z + 0.3f;
                if (ax > 1.2f && ax < 1.4f && dy * dy + dz * dz <= 0.23f * 0.23f) { col = Grafite; return true; }
                return ax > 1.2f && ax < 1.3f && Mathf.Abs(z + 0.3f) < 0.1f && y > -0.97f;
            }
            if (ax < 0.1f)
            {
                part = PlaneParts.GearFront;
                float dy = y + 0.99f, dz = z - 2.35f;
                if (dy * dy + dz * dz <= 0.21f * 0.21f) { col = Grafite; return true; }
                return Mathf.Abs(z - 2.35f) < 0.1f && y > -0.99f;
            }
            return false;
        }

        static void Spinner(VoxelModel m)
        {
            float[] r = { 0.30f, 0.26f, 0.20f, 0.14f, 0.08f };
            for (int k = 0; k < r.Length; k++)
                for (int iy = -4; iy <= 3; iy++)
                    for (int ix = -4; ix <= 3; ix++)
                        if (C(ix) * C(ix) + C(iy) * C(iy) <= r[k] * r[k])
                            m.Set(ix, iy, 36 + k, k >= 3 ? Branco : Laranja, PlaneParts.Engine);
        }

        // 4 pas. Desenhadas retas (em "+") para sairem lisas; a helice gira 45 graus e descansa em "X".
        static void Propeller(VoxelModel m)
        {
            for (int iy = -13; iy <= 12; iy++)
                for (int ix = -13; ix <= 12; ix++)
                {
                    float x = C(ix), y = C(iy);
                    float along = Mathf.Max(Mathf.Abs(x), Mathf.Abs(y)), across = Mathf.Min(Mathf.Abs(x), Mathf.Abs(y));
                    if (along < 0.2f || along > 1.2f || across > 0.11f || m.Has(ix, iy, 37)) continue;
                    m.Set(ix, iy, 37, along > 1.02f ? Laranja : Grafite, GuaraniVoxelGenerator.PropellerPart);
                }
        }
    }
}
