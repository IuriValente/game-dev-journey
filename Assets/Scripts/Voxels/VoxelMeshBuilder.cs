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
                    tris.Add(b); tris.Add(b + 2); tris.Add(b + 1);
                    tris.Add(b); tris.Add(b + 3); tris.Add(b + 2);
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
