using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Aviao.Cockpit
{
    /// <summary>
    /// Nariz do aviao visto de dentro: a fuselagem e o motor inteiros ficam escondidos na cabine
    /// (senao o piloto veria paredes por dentro), entao aqui se copia so o pedaco A FRENTE do painel.
    /// Assim a helice aparece presa ao aviao.
    /// </summary>
    public static class CockpitNose
    {
        public const float AheadOfEye = 0.75f; // m: o corte fica escondido atras do painel

        public const float BelowEye = 0.3f;    // m: o topo do nariz fica abaixo do olho, para ver a pista por cima

        /// <summary>Cria as copias cortadas como filhas das partes. Quem chama apaga depois.</summary>
        public static List<GameObject> Build(Transform plane, Transform eye)
        {
            var made = new List<GameObject>();
            float cut = plane.InverseTransformPoint(eye != null ? eye.position : plane.position).z + AheadOfEye;
            float maxY = eye != null ? plane.InverseTransformPoint(eye.position).y - BelowEye : float.MaxValue;
            foreach (string name in new[] { "Fuselage", "Engine" })
            {
                Transform part = plane.Find(name);
                var filter = part != null ? part.GetComponent<MeshFilter>() : null;
                if (filter == null || filter.sharedMesh == null || !filter.sharedMesh.isReadable) continue;
                Mesh mesh = Clip(filter.sharedMesh, plane.worldToLocalMatrix * part.localToWorldMatrix, cut, maxY);
                if (mesh == null) continue;
                var go = new GameObject("Nariz");
                go.transform.SetParent(part, false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = part.GetComponent<MeshRenderer>().sharedMaterial;
                mr.shadowCastingMode = ShadowCastingMode.Off;
                made.Add(go);
            }
            return made;
        }

        // Corta cada triangulo no plano z = cut (coordenadas do aviao), guarda o que esta a frente e achata o que passa de maxY.
        static Mesh Clip(Mesh source, Matrix4x4 toPlane, float cut, float maxY)
        {
            Vector3[] v = source.vertices, n = source.normals;
            Vector2[] uv = source.uv;
            int[] tris = source.triangles;
            var verts = new List<Vector3>();
            var norms = new List<Vector3>();
            var uvs = new List<Vector2>();
            var indices = new List<int>();
            var depth = new float[v.Length];
            for (int i = 0; i < v.Length; i++) depth[i] = toPlane.MultiplyPoint3x4(v[i]).z - cut;

            var poly = new List<int>(4);
            for (int t = 0; t < tris.Length; t += 3)
            {
                int start = verts.Count;
                for (int e = 0; e < 3; e++)
                {
                    int a = tris[t + e], b = tris[t + (e + 1) % 3];
                    if (depth[a] >= 0f) { verts.Add(v[a]); norms.Add(n[a]); uvs.Add(uv[a]); }
                    if ((depth[a] >= 0f) != (depth[b] >= 0f))
                    {
                        float k = depth[a] / (depth[a] - depth[b]);
                        verts.Add(Vector3.Lerp(v[a], v[b], k));
                        norms.Add(n[a]);
                        uvs.Add(Vector2.Lerp(uv[a], uv[b], k));
                    }
                }
                for (int i = 2; i < verts.Count - start; i++)
                {
                    indices.Add(start); indices.Add(start + i - 1); indices.Add(start + i);
                }
            }
            if (indices.Count == 0) return null;
            Matrix4x4 back = toPlane.inverse;
            for (int i = 0; i < verts.Count; i++)
            {
                Vector3 q = toPlane.MultiplyPoint3x4(verts[i]);
                if (q.y > maxY) { q.y = maxY; verts[i] = back.MultiplyPoint3x4(q); }
            }
            var mesh = new Mesh { name = "Nariz", indexFormat = IndexFormat.UInt32 };
            mesh.SetVertices(verts);
            mesh.SetNormals(norms);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(indices, 0);
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
