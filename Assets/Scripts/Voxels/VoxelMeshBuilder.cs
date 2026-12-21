using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Aviao.Voxels
{
    /// <summary>Gera uma malha so com as faces visiveis dos voxels. UVs apontam para o texel da cor na paleta.</summary>
    public static class VoxelMeshBuilder
    {
        // normal, origem do canto, eixos u e v (u x v = normal; ordem anti-horaria vista de fora)
        private static readonly Vector3Int[] N = {
            new Vector3Int(1,0,0), new Vector3Int(-1,0,0), new Vector3Int(0,1,0),
            new Vector3Int(0,-1,0), new Vector3Int(0,0,1), new Vector3Int(0,0,-1) };
        private static readonly Vector3Int[] O = {
            new Vector3Int(1,0,0), new Vector3Int(0,0,0), new Vector3Int(0,1,0),
            new Vector3Int(0,0,0), new Vector3Int(0,0,1), new Vector3Int(0,0,0) };
        private static readonly Vector3Int[] U = {
            new Vector3Int(0,1,0), new Vector3Int(0,0,1), new Vector3Int(0,0,1),
            new Vector3Int(1,0,0), new Vector3Int(1,0,0), new Vector3Int(0,1,0) };
        private static readonly Vector3Int[] V = {
            new Vector3Int(0,0,1), new Vector3Int(0,1,0), new Vector3Int(1,0,0),
            new Vector3Int(0,0,1), new Vector3Int(0,1,0), new Vector3Int(1,0,0) };

        public static Mesh Build(IEnumerable<VoxelModel.Voxel> voxels, float voxelSize, Texture2D palette)
            => Build(voxels, voxelSize, palette, Vector3.zero);

        /// <param name="pivot">Deslocamento (m) subtraido dos vertices, para a malha ficar centrada no pivo da parte.</param>
        public static Mesh Build(IEnumerable<VoxelModel.Voxel> voxels, float voxelSize, Texture2D palette, Vector3 pivot)
        {
            // paleta: cor -> indice do texel
            int pw = Mathf.Max(1, palette != null ? palette.width : 1);
            var colorIndex = new Dictionary<uint, int>();
            Color32[] pal = palette != null ? palette.GetPixels32() : new Color32[] { new Color32(255, 255, 255, 255) };
            for (int i = 0; i < pal.Length; i++) { uint k = VoxelModel.Pack(pal[i]); if (!colorIndex.ContainsKey(k)) colorIndex[k] = i; }

            var occ = new Dictionary<Vector3Int, int>();
            foreach (var v in voxels)
            {
                uint k = VoxelModel.Pack(v.Color);
                if (!colorIndex.TryGetValue(k, out int idx)) idx = Nearest(pal, v.Color);
                occ[v.Position] = idx;
            }

            var verts = new List<Vector3>(occ.Count * 4);
            var norms = new List<Vector3>(occ.Count * 4);
            var uvs = new List<Vector2>(occ.Count * 4);
            var tris = new List<int>(occ.Count * 6);

            foreach (var kv in occ)
            {
                Vector3Int p = kv.Key;
                var uv = new Vector2((kv.Value + 0.5f) / pw, 0.5f);
                for (int f = 0; f < 6; f++)
                {
                    if (occ.ContainsKey(p + N[f])) continue;
                    int b = verts.Count;
                    Vector3Int o = p + O[f];
                    Vector3 n = new Vector3(N[f].x, N[f].y, N[f].z);
                    verts.Add(((Vector3)o) * voxelSize - pivot);
                    verts.Add(((Vector3)(o + U[f])) * voxelSize - pivot);
                    verts.Add(((Vector3)(o + U[f] + V[f])) * voxelSize - pivot);
                    verts.Add(((Vector3)(o + V[f])) * voxelSize - pivot);
                    for (int j = 0; j < 4; j++) { norms.Add(n); uvs.Add(uv); }
                    // Unity usa sentido horario para a face frontal
                    tris.Add(b); tris.Add(b + 1); tris.Add(b + 2);
                    tris.Add(b); tris.Add(b + 2); tris.Add(b + 3);
                }
            }

            var mesh = new Mesh { name = "VoxelMesh", indexFormat = IndexFormat.UInt32 };
            mesh.SetVertices(verts);
            mesh.SetNormals(norms);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        // ------------------------------------------------------------------
        // Malha "gulosa" (greedy meshing): junta faces vizinhas da mesma cor em retangulos grandes.
        // Resultado visual igual ao de Build, com muito menos triangulos.
        // ------------------------------------------------------------------

        /// <summary>Um retangulo de face: voxel de origem, direcao da face (0..5), tamanho e indice da cor.</summary>
        public struct Quad
        {
            public Vector3Int Origin; // voxel do canto minimo do retangulo
            public int Face;          // 0 +X, 1 -X, 2 +Y, 3 -Y, 4 +Z, 5 -Z
            public int W, H;          // tamanho em voxels ao longo de U e V da face
            public int Color;         // indice da cor na paleta
        }

        /// <summary>Calcula os retangulos da malha gulosa. Funcao pura (nao usa a Unity), por isso da para testar fora dela.</summary>
        public static List<Quad> GreedyQuads(IList<Vector3Int> positions, IList<int> colors)
        {
            var quads = new List<Quad>();
            if (positions.Count == 0) return quads;

            Vector3Int mn = positions[0], mx = positions[0];
            for (int i = 1; i < positions.Count; i++) { mn = Vector3Int.Min(mn, positions[i]); mx = Vector3Int.Max(mx, positions[i]); }
            int[] dim = { mx.x - mn.x + 1, mx.y - mn.y + 1, mx.z - mn.z + 1 };
            // grade densa: 0 = vazio, senao (indice da cor + 1)
            var grid = new int[dim[0] * dim[1] * dim[2]];
            for (int i = 0; i < positions.Count; i++)
            {
                Vector3Int p = positions[i] - mn;
                grid[p.x + dim[0] * (p.y + dim[1] * p.z)] = colors[i] + 1;
            }

            var c = new int[3];
            for (int f = 0; f < 6; f++)
            {
                int a = Axis(N[f]), ua = Axis(U[f]), va = Axis(V[f]);
                int sign = N[f][a];
                int du = dim[ua], dv = dim[va];
                var mask = new int[du * dv];
                for (int k = 0; k < dim[a]; k++)
                {
                    for (int iv = 0; iv < dv; iv++)
                        for (int iu = 0; iu < du; iu++)
                        {
                            c[a] = k; c[ua] = iu; c[va] = iv;
                            int col = grid[c[0] + dim[0] * (c[1] + dim[1] * c[2])];
                            int kn = k + sign;
                            if (col != 0 && kn >= 0 && kn < dim[a])
                            {
                                c[a] = kn;
                                if (grid[c[0] + dim[0] * (c[1] + dim[1] * c[2])] != 0) col = 0; // face tapada
                            }
                            mask[iv * du + iu] = col;
                        }

                    for (int iv = 0; iv < dv; iv++)
                        for (int iu = 0; iu < du; iu++)
                        {
                            int col = mask[iv * du + iu];
                            if (col == 0) continue;
                            int w = 1;
                            while (iu + w < du && mask[iv * du + iu + w] == col) w++;
                            int h = 1;
                            bool ok = true;
                            while (iv + h < dv && ok)
                            {
                                for (int t = 0; t < w; t++)
                                    if (mask[(iv + h) * du + iu + t] != col) { ok = false; break; }
                                if (ok) h++;
                            }
                            for (int dy = 0; dy < h; dy++)
                                for (int dx = 0; dx < w; dx++) mask[(iv + dy) * du + iu + dx] = 0;

                            c[a] = k; c[ua] = iu; c[va] = iv;
                            quads.Add(new Quad
                            {
                                Origin = new Vector3Int(c[0], c[1], c[2]) + mn,
                                Face = f, W = w, H = h, Color = col - 1
                            });
                        }
                }
            }
            return quads;
        }

        static int Axis(Vector3Int v) { return v.x != 0 ? 0 : (v.y != 0 ? 1 : 2); }

        /// <summary>Igual a Build, mas com malha gulosa (bem menos triangulos).</summary>
        public static Mesh BuildGreedy(IEnumerable<VoxelModel.Voxel> voxels, float voxelSize, Texture2D palette, Vector3 pivot)
        {
            int pw = Mathf.Max(1, palette != null ? palette.width : 1);
            var colorIndex = new Dictionary<uint, int>();
            Color32[] pal = palette != null ? palette.GetPixels32() : new Color32[] { new Color32(255, 255, 255, 255) };
            for (int i = 0; i < pal.Length; i++) { uint k = VoxelModel.Pack(pal[i]); if (!colorIndex.ContainsKey(k)) colorIndex[k] = i; }

            var pos = new List<Vector3Int>();
            var col = new List<int>();
            foreach (var v in voxels)
            {
                if (!colorIndex.TryGetValue(VoxelModel.Pack(v.Color), out int idx)) idx = Nearest(pal, v.Color);
                pos.Add(v.Position);
                col.Add(idx);
            }

            List<Quad> quads = GreedyQuads(pos, col);
            var verts = new List<Vector3>(quads.Count * 4);
            var norms = new List<Vector3>(quads.Count * 4);
            var uvs = new List<Vector2>(quads.Count * 4);
            var tris = new List<int>(quads.Count * 6);
            foreach (Quad q in quads)
            {
                int f = q.Face;
                int b = verts.Count;
                Vector3Int o = q.Origin + O[f];
                Vector3Int du = U[f] * q.W, dv = V[f] * q.H;
                Vector3 n = new Vector3(N[f].x, N[f].y, N[f].z);
                var uv = new Vector2((q.Color + 0.5f) / pw, 0.5f);
                verts.Add(((Vector3)o) * voxelSize - pivot);
                verts.Add(((Vector3)(o + du)) * voxelSize - pivot);
                verts.Add(((Vector3)(o + du + dv)) * voxelSize - pivot);
                verts.Add(((Vector3)(o + dv)) * voxelSize - pivot);
                for (int j = 0; j < 4; j++) { norms.Add(n); uvs.Add(uv); }
                tris.Add(b); tris.Add(b + 1); tris.Add(b + 2);
                tris.Add(b); tris.Add(b + 2); tris.Add(b + 3);
            }

            var mesh = new Mesh { name = "VoxelMeshGreedy", indexFormat = IndexFormat.UInt32 };
            mesh.SetVertices(verts);
            mesh.SetNormals(norms);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        private static int Nearest(Color32[] pal, Color32 c)
        {
            int best = 0; int bd = int.MaxValue;
            for (int i = 0; i < pal.Length; i++)
            {
                int dr = pal[i].r - c.r, dg = pal[i].g - c.g, db = pal[i].b - c.b;
                int d = dr * dr + dg * dg + db * db;
                if (d < bd) { bd = d; best = i; }
            }
            return best;
        }
    }
}
