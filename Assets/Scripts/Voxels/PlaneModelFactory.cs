using System.Collections.Generic;
using UnityEngine;

namespace Aviao.Voxels
{
    /// <summary>
    /// Gera proceduralmente um monomotor original de asa alta (~8 m de comprimento, ~11 m de envergadura).
    /// Voxel de 0,12 m. Origem no centro de massa aproximado, +Z frente, +Y cima. Rodas em y = -1,2 m.
    /// Sistema de coordenadas dos voxels: o voxel i ocupa [i*s, (i+1)*s]; espelho em X: x -> -1-x.
    /// </summary>
    public static class PlaneModelFactory
    {
        public const float VoxelSize = 0.12f;

        static readonly Color32 White = new Color32(236, 238, 240, 255);
        static readonly Color32 Blue = new Color32(24, 48, 110, 255);
        static readonly Color32 Yellow = new Color32(245, 190, 30, 255);
        static readonly Color32 Glass = new Color32(28, 38, 52, 255);
        static readonly Color32 Tire = new Color32(28, 28, 30, 255);
        static readonly Color32 Metal = new Color32(130, 135, 142, 255);
        static readonly Color32 Prop = new Color32(40, 40, 44, 255);

        public static PlaneParts Build(Transform parent)
        {
            if (parent == null) parent = new GameObject("Aviao").transform;
            VoxelModel model = CreateModel();
            Texture2D palette = model.CreatePaletteTexture();
            Material mat = CreateMaterial(palette);

            var result = new PlaneParts { Root = parent.gameObject, SharedMaterial = mat };
            foreach (string name in PlaneParts.AllNames)
            {
                List<VoxelModel.Voxel> vox = model.GetPart(name);
                if (vox.Count == 0) continue;

                Vector3Int min = vox[0].Position, max = vox[0].Position;
                foreach (var v in vox) { min = Vector3Int.Min(min, v.Position); max = Vector3Int.Max(max, v.Position); }
                Vector3 center = ((Vector3)(min + max + Vector3Int.one)) * 0.5f * VoxelSize;

                var go = new GameObject(name);
                go.transform.SetParent(parent, false);
                go.transform.localPosition = center;

                var mf = go.AddComponent<MeshFilter>();
                mf.sharedMesh = VoxelMeshBuilder.Build(vox, VoxelSize, palette, center);
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = mat;

                AddColliders(go, vox, min, max, center);
                result.Parts[name] = go;
            }
            return result;
        }

        static void AddColliders(GameObject go, List<VoxelModel.Voxel> vox, Vector3Int min, Vector3Int max, Vector3 center)
        {
            const int chunk = 12;
            Vector3Int ext = max - min + Vector3Int.one;
            int axis = 0;
            if (ext.y > ext[axis]) axis = 1;
            if (ext.z > ext[axis]) axis = 2;

            var boxes = new Dictionary<int, (Vector3Int a, Vector3Int b)>();
            foreach (var v in vox)
            {
                int c = (v.Position[axis] - min[axis]) / chunk;
                if (boxes.TryGetValue(c, out var bb)) boxes[c] = (Vector3Int.Min(bb.a, v.Position), Vector3Int.Max(bb.b, v.Position));
                else boxes[c] = (v.Position, v.Position);
            }
            foreach (var kv in boxes)
            {
                Vector3 lo = ((Vector3)kv.Value.a) * VoxelSize;
                Vector3 hi = ((Vector3)(kv.Value.b + Vector3Int.one)) * VoxelSize;
                var col = go.AddComponent<BoxCollider>();
                Vector3 size = hi - lo;
                col.center = (lo + hi) * 0.5f - center;
                col.size = new Vector3(Mathf.Max(size.x, 0.16f), Mathf.Max(size.y, 0.16f), Mathf.Max(size.z, 0.16f));
            }
        }

        static Material CreateMaterial(Texture2D palette)
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            var m = new Material(sh) { name = "PlaneVoxelMaterial" };
            if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", palette);
            if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", palette);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", Color.white);
            if (m.HasProperty("_Color")) m.SetColor("_Color", Color.white);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.15f);
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", 0.15f);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0f);
            return m;
        }

        // perfil da fuselagem: x de -hw a hw-1, y de yb a yt (inclusivo)
        static void Profile(int z, out int hw, out int yb, out int yt)
        {
            if (z >= 11) { hw = 4; yb = -4; yt = 2; return; }
            if (z >= -6) { hw = 4; yb = -4; yt = 3; return; }
            float t = (-6 - z) / 20f;
            hw = Mathf.Max(1, Mathf.RoundToInt(4 - 2 * t));
            yt = Mathf.Max(1, Mathf.RoundToInt(3 - 1.5f * t));
            yb = Mathf.Min(-1, Mathf.RoundToInt(-4 + 2.5f * t));
        }

        static void Body(VoxelModel m, int z0, int z1, string part)
        {
            for (int z = z0; z <= z1; z++)
            {
                Profile(z, out int hw, out int yb, out int yt);
                for (int x = -hw; x < hw; x++)
                    for (int y = yb; y <= yt; y++)
                    {
                        bool edge = x == -hw || x == hw - 1;
                        Color32 c = White;
                        if (edge && (y == -2 || y == -1)) c = Blue;
                        else if (edge && y == -3) c = Yellow;
                        if (edge && hw == 4 && z >= -5 && z <= 9 && z != 2 && y >= 0 && y <= 2) c = Glass;
                        if (z >= 9 && z <= 10 && y >= 1 && y <= yt && x >= -hw + 1 && x < hw - 1) c = Glass;
                        m.Set(x, y, z, c, part);
                    }
            }
        }

        static VoxelModel CreateModel()
        {
            var m = new VoxelModel(VoxelSize);

            Body(m, -26, 14, PlaneParts.Fuselage);
            Body(m, -38, -27, PlaneParts.Tail);

            // estabilizador horizontal
            for (int xi = 0; xi < 18; xi++)
            {
                int zmax = -30 - xi / 6;
                for (int z = -37; z <= zmax; z++)
                {
                    Color32 c = xi >= 14 ? Blue : White;
                    m.SetIfEmpty(xi, 0, z, c, PlaneParts.Tail);
                    m.SetIfEmpty(-1 - xi, 0, z, c, PlaneParts.Tail);
                }
            }
            // estabilizador vertical
            for (int h = 0; h <= 14; h++)
            {
                int zmin = -38 + h / 10, zmax = -28 - h / 2;
                for (int z = zmin; z <= zmax; z++)
                    for (int x = -1; x <= 0; x++)
                        m.Set(x, 1 + h, z, h >= 13 ? Yellow : Blue, PlaneParts.Tail);
            }

            // asas altas com leve diedro
            for (int xi = 0; xi < 46; xi++)
            {
                int yBase = 4 + Mathf.RoundToInt(xi * 0.06f);
                int thick = xi < 30 ? 2 : 1;
                int zmin = -4 + Mathf.RoundToInt(xi * 5f / 45f);
                for (int z = zmin; z <= 9; z++)
                    for (int t = 0; t < thick; t++)
                    {
                        Color32 c = White;
                        if (z == 9 && xi >= 5 && xi <= 40) c = Yellow;
                        if (xi >= 41) c = Blue;
                        m.Set(xi, yBase + t, z, c, PlaneParts.WingRight);
                        m.Set(-1 - xi, yBase + t, z, c, PlaneParts.WingLeft);
                    }
            }

            // motor: capo + helice
            for (int z = 15; z <= 26; z++)
            {
                int hw = z >= 25 ? 3 : 4;
                int yb = z >= 25 ? -2 : -3, yt = z >= 25 ? 1 : 2;
                for (int x = -hw; x < hw; x++)
                    for (int y = yb; y <= yt; y++)
                    {
                        Color32 c = White;
                        if (z == 26) c = Blue;
                        else if (z == 22) c = Yellow;
                        m.Set(x, y, z, c, PlaneParts.Engine);
                    }
            }
            for (int x = -1; x <= 0; x++)
                for (int y = -1; y <= 0; y++) m.Set(x, y, 27, Yellow, PlaneParts.Engine);
            for (int y = -8; y <= 7; y++)
                for (int x = -1; x <= 0; x++)
                    m.Set(x, y, 28, (y <= -7 || y >= 6) ? Yellow : Prop, PlaneParts.Engine);

            // trem triciclo (base das rodas em y=-10 => -1,2 m)
            for (int y = -9; y <= -5; y++) for (int x = -1; x <= 0; x++) m.Set(x, y, 20, Metal, PlaneParts.GearFront);
            for (int z = 19; z <= 21; z++) for (int y = -10; y <= -8; y++) for (int x = -1; x <= 0; x++)
                        m.Set(x, y, z, Tire, PlaneParts.GearFront);
            for (int k = 0; k <= 7; k++)
            {
                int y = -5 - Mathf.RoundToInt(k * 3f / 7f);
                for (int z = -1; z <= 0; z++)
                {
                    m.Set(3 + k, y, z, Metal, PlaneParts.GearRight);
                    m.Set(-1 - (3 + k), y, z, Metal, PlaneParts.GearLeft);
                }
            }
            for (int z = -2; z <= 1; z++) for (int y = -10; y <= -8; y++) for (int x = 10; x <= 11; x++)
                    {
                        m.Set(x, y, z, Tire, PlaneParts.GearRight);
                        m.Set(-1 - x, y, z, Tire, PlaneParts.GearLeft);
                    }
            return m;
        }
    }
}
