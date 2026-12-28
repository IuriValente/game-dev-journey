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
        const string PropellerPart = "Propeller";

        static readonly Color32 White = new Color32(236, 238, 240, 255);
        static readonly Color32 Red = new Color32(214, 58, 40, 255);
        static readonly Color32 Glass = new Color32(62, 112, 150, 255);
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
                // As pas viram uma peca que gira, mas continuam contando no tamanho e nos colliders do motor.
                List<VoxelModel.Voxel> blades = name == PlaneParts.Engine ? model.GetPart(PropellerPart) : null;
                List<VoxelModel.Voxel> solid = vox;
                if (blades != null) { solid = new List<VoxelModel.Voxel>(vox); solid.AddRange(blades); }

                Vector3Int min = solid[0].Position, max = solid[0].Position;
                foreach (var v in solid) { min = Vector3Int.Min(min, v.Position); max = Vector3Int.Max(max, v.Position); }
                Vector3 center = ((Vector3)(min + max + Vector3Int.one)) * 0.5f * VoxelSize;

                var go = new GameObject(name);
                go.transform.SetParent(parent, false);
                go.transform.localPosition = center;

                var mf = go.AddComponent<MeshFilter>();
                mf.sharedMesh = VoxelMeshBuilder.Build(vox, VoxelSize, palette, center);
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = mat;

                AddColliders(go, solid, min, max, center);
                result.Parts[name] = go;
                if (blades != null && blades.Count > 0) AddPropeller(go, blades, palette, mat, result);
            }
            AirbrakeVisual.AddWingSpoilers(result, model, VoxelSize, 1.6f, 3.6f, 0.48f, 0.42f,
                                           new Color32(196, 198, 196, 255)); // cor da asa, um pouco mais escura
            PlaneDecals.AddAlvoradaDetails(result);
            FlapVisual.Add(result, model, VoxelSize, 0.6f, 2.8f, 0.5f);
            return result;
        }

        // Helice filha do motor (se o motor se soltar, ela vai junto), com o pivo no centro do cubo para girar.
        static void AddPropeller(GameObject engine, List<VoxelModel.Voxel> blades, Texture2D palette, Material mat, PlaneParts result)
        {
            Vector3 hub = new Vector3(0f, 0f, 28.5f) * VoxelSize;
            var go = new GameObject(PropellerPart);
            go.transform.SetParent(engine.transform, false);
            go.transform.localPosition = hub - engine.transform.localPosition;
            go.AddComponent<MeshFilter>().sharedMesh = VoxelMeshBuilder.Build(blades, VoxelSize, palette, hub);
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            var spinner = go.AddComponent<PropellerSpinner>();
            spinner.RestAngleDeg = 45f; // parada inclinada: de dentro da cabine le-se como pa, nao como caixa
            spinner.RestStepDeg = 180f;
            go.transform.localRotation = Quaternion.Euler(0f, 0f, -45f);
            result.Parts[PropellerPart] = go;
            result.Propeller = go;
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
                        if (edge && (y == -2 || y == -1)) c = Red;
                        if (z >= 11 && y == yt) c = Red; // topo do capo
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
                    Color32 c = xi >= 14 ? Red : White;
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
                        m.Set(x, 1 + h, z, h >= 11 || h == 8 ? Red : White, PlaneParts.Tail);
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
                        if (xi >= 41) c = Red;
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
                        if (y >= 0 || y == -2) c = Red;
                        m.Set(x, y, z, c, PlaneParts.Engine);
                    }
            }
            for (int x = -1; x <= 0; x++)
                for (int y = -1; y <= 0; y++) m.Set(x, y, 27, Metal, PlaneParts.Engine);
            for (int y = -8; y <= 7; y++)
                for (int x = -1; x <= 0; x++)
                    m.Set(x, y, 28, (y <= -7 || y >= 6) ? White : Prop, PropellerPart);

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
