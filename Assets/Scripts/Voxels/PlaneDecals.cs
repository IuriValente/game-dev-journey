using System.Collections.Generic;
using UnityEngine;

namespace Aviao.Voxels
{
    /// <summary>
    /// Detalhes so de aparencia, com voxels menores que os do aviao: montantes das asas, piloto na janela
    /// e o "A-160" na cauda. Nao tem colisor nem muda a fisica; quebram junto com a parte onde estao.
    /// </summary>
    public static class PlaneDecals
    {
        /// <summary>Nome dos detalhes que somem na visao de cabine.</summary>
        public const string OutsideOnly = "DetalheExterno";

        static readonly Color32 Red = new Color32(214, 58, 40, 255);
        static readonly Color32 Strut = new Color32(190, 194, 200, 255);

        public static void AddAlvoradaDetails(PlaneParts plane)
        {
            Transform root = plane.Root.transform;
            foreach (int side in new[] { -1, 1 })
            {
                string wing = side > 0 ? PlaneParts.WingRight : PlaneParts.WingLeft;
                if (plane.Parts.TryGetValue(wing, out GameObject w))
                    Beam(w, root, new Vector3(side * 0.50f, -0.40f, 0.45f), new Vector3(side * 2.64f, 0.60f, 0.45f), 0.08f);

                if (plane.Parts.TryGetValue(PlaneParts.Tail, out GameObject tail))
                    Picture(tail, root, Text("A-160", Red), 0.045f, new Vector3(side * 0.128f, 0.70f, -4.02f), side, "Matricula");

                if (plane.Parts.TryGetValue(PlaneParts.Fuselage, out GameObject body))
                    Picture(body, root, Pilot(), 0.055f, new Vector3(side * 0.488f, 0.20f, 0.66f), side, OutsideOnly);
            }
        }

        /// <summary>
        /// Piloto na janela e matricula na cauda para os outros avioes. A posicao sai do proprio modelo:
        /// o piloto vai no meio do vidro e o texto no meio da deriva.
        /// </summary>
        public static void AddPilotAndCode(PlaneParts plane, VoxelModel model, float s, string code, Color32 codeColor)
        {
            Transform root = plane.Root.transform;
            var glass = new Color32(62, 112, 150, 255);
            var window = new List<Vector3>();
            foreach (var v in model.GetPart(PlaneParts.Fuselage))
                if (v.Color.r == glass.r && v.Color.g == glass.g && v.Color.b == glass.b)
                    window.Add(((Vector3)v.Position + Vector3.one * 0.5f) * s);
            List<VoxelModel.Voxel> tailVoxels = model.GetPart(PlaneParts.Tail);

            foreach (int side in new[] { -1, 1 })
            {
                if (window.Count > 0 && plane.Parts.TryGetValue(PlaneParts.Fuselage, out GameObject body))
                {
                    Vector3 mid = Vector3.zero;
                    foreach (Vector3 p in window) mid += p;
                    mid /= window.Count;
                    float x = SideX(model.GetPart(PlaneParts.Fuselage), s, side, mid.y - 0.12f, mid.y + 0.1f, mid.z - 0.18f, mid.z + 0.18f);
                    Picture(body, root, Pilot(), 0.055f, new Vector3(side * (x + 0.012f), mid.y, mid.z), side, OutsideOnly);
                }

                if (tailVoxels.Count == 0 || !plane.Parts.TryGetValue(PlaneParts.Tail, out GameObject tail)) continue;
                // deriva: voxels perto do centro; o texto fica um pouco acima da metade da altura
                float low = float.MaxValue, high = float.MinValue;
                foreach (var v in tailVoxels)
                {
                    if (Mathf.Abs((v.Position.x + 0.5f) * s) > 0.2f) continue;
                    low = Mathf.Min(low, v.Position.y * s);
                    high = Mathf.Max(high, v.Position.y * s);
                }
                float y = Mathf.Lerp(low, high, 0.55f), back = float.MaxValue, front = float.MinValue;
                foreach (var v in tailVoxels)
                {
                    if (Mathf.Abs((v.Position.x + 0.5f) * s) > 0.2f || Mathf.Abs((v.Position.y + 0.5f) * s - y) > 0.1f) continue;
                    back = Mathf.Min(back, v.Position.z * s);
                    front = Mathf.Max(front, (v.Position.z + 1) * s);
                }
                if (front <= back) continue;
                var art = Text(code, codeColor);
                float size = Mathf.Min(0.05f, (front - back) * 0.9f / art.Item1[0].Length);
                float z = (back + front) * 0.5f;
                float half = art.Item1[0].Length * size * 0.5f;
                float wall = SideX(tailVoxels, s, side, y - size * 3f, y + size * 3f, z - half, z + half);
                Picture(tail, root, art, size, new Vector3(side * (wall + 0.012f), y, z), side, "Matricula");
            }
        }

        // Ponto mais para fora (|x|) do modelo, daquele lado, dentro do retangulo pedido.
        static float SideX(List<VoxelModel.Voxel> voxels, float s, int side, float y0, float y1, float z0, float z1)
        {
            float best = 0f;
            foreach (var v in voxels)
            {
                float y = (v.Position.y + 0.5f) * s, z = (v.Position.z + 0.5f) * s, x = (v.Position.x + (side > 0 ? 1 : 0)) * s * side;
                if (y >= y0 && y <= y1 && z >= z0 && z <= z1 && x > best) best = x;
            }
            return best;
        }

        static void Beam(GameObject part, Transform root, Vector3 from, Vector3 to, float thickness)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "Montante";
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(part.transform, false);
            go.transform.position = root.TransformPoint((from + to) * 0.5f);
            go.transform.rotation = root.rotation * Quaternion.LookRotation(to - from);
            go.transform.localScale = new Vector3(thickness, thickness, (to - from).magnitude);
            go.GetComponent<MeshRenderer>().sharedMaterial = Solid(Strut);
        }

        /// <summary>Desenho em pixels (linhas de cima para baixo) deitado na lateral do aviao, lido de fora.</summary>
        static void Picture(GameObject part, Transform root, (string[] rows, Dictionary<char, Color32> colors) art,
                            float size, Vector3 centre, int side, string name)
        {
            int height = art.rows.Length, width = art.rows[0].Length;
            foreach (var color in art.colors)
            {
                var model = new VoxelModel(size);
                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                    {
                        if (art.rows[y][x] != color.Key) continue;
                        // visto de fora: do lado direito o texto corre para +Z, do esquerdo para -Z
                        int z = side > 0 ? x : width - 1 - x;
                        model.Set(0, height - 1 - y, z, color.Value, name);
                    }
                List<VoxelModel.Voxel> voxels = model.GetPart(name);
                if (voxels.Count == 0) continue;
                var go = new GameObject(name);
                go.transform.SetParent(part.transform, false);
                go.transform.position = root.TransformPoint(centre);
                go.transform.localScale = new Vector3(0.2f, 1f, 1f); // fino, como uma pintura
                var pivot = new Vector3(0.5f, height * 0.5f, width * 0.5f) * size;
                go.AddComponent<MeshFilter>().sharedMesh = VoxelMeshBuilder.Build(voxels, size, model.CreatePaletteTexture(), pivot);
                go.AddComponent<MeshRenderer>().sharedMaterial = Textured(model.CreatePaletteTexture());
            }
        }

        static (string[], Dictionary<char, Color32>) Text(string text, Color32 ink)
        {
            var font = new Dictionary<char, string[]>
            {
                { 'A', new[] { "###", "#.#", "###", "#.#", "#.#" } },
                { '-', new[] { "...", "...", "###", "...", "..." } },
                { '1', new[] { ".#.", "##.", ".#.", ".#.", "###" } },
                { '6', new[] { "###", "#..", "###", "#.#", "###" } },
                { '0', new[] { "###", "#.#", "#.#", "#.#", "###" } },
                { '8', new[] { "###", "#.#", "###", "#.#", "###" } },
                { '9', new[] { "###", "#.#", "###", "..#", "###" } },
                { 'G', new[] { "###", "#..", "#.#", "#.#", "###" } },
                { 'X', new[] { "#.#", "#.#", ".#.", "#.#", "#.#" } },
            };
            var rows = new string[5];
            for (int r = 0; r < 5; r++)
            {
                var parts = new List<string>();
                foreach (char c in text) parts.Add(font[c][r]);
                rows[r] = string.Join(".", parts);
            }
            return (rows, new Dictionary<char, Color32> { { '#', ink } });
        }

        // Piloto de perfil: cabelo, pele, olho, fone e camisa.
        static (string[], Dictionary<char, Color32>) Pilot()
        {
            string[] rows =
            {
                "..hhhh..",
                ".hhffhh.",
                ".hfffff.",
                ".ffffef.",
                ".ffffff.",
                "..ffff..",
                ".cccccc.",
                "cccccccc",
            };
            // o fone cruza o cabelo e cobre a orelha
            rows[1] = ".hkkfhh."; rows[2] = ".kkffff."; rows[3] = ".kkffef."; 
            return (rows, new Dictionary<char, Color32>
            {
                { 'h', new Color32(92, 58, 34, 255) }, { 'f', new Color32(232, 184, 146, 255) },
                { 'e', new Color32(30, 30, 34, 255) }, { 'k', new Color32(44, 50, 58, 255) },
                { 'c', new Color32(150, 118, 70, 255) },
            });
        }

        static Material Solid(Color32 color)
        {
            var m = Textured(null);
            m.color = color;
            return m;
        }

        static Material Textured(Texture2D palette)
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            var m = new Material(sh) { name = "DetalheAviaoMaterial" };
            if (palette != null && m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", palette);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.15f);
            return m;
        }
    }
}
