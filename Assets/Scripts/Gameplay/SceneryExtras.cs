using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Aviao.Gameplay
{
    /// <summary>
    /// Enfeita o cenario ao iniciar o jogo (sem mexer no arquivo da cena): mais arvores, arbustos, fardos de feno,
    /// casas, um hangar, uma biruta e uma caixa d'agua. Sorteio com semente fixa: sempre igual.
    /// Cada cor vira uma malha por quadrado de 1 km (leve para desenhar); os colisores entram no
    /// sistema de colisao por proximidade (ProximityColliders), que procura "Arvores (colisao)".
    /// </summary>
    public partial class SceneryExtras : MonoBehaviour
    {
        const float Chunk = 1000f;

        readonly Dictionary<(Material, int, int), List<CombineInstance>> _parts = new Dictionary<(Material, int, int), List<CombineInstance>>();
        readonly List<Vector4> _blocked = new List<Vector4>(); // predios: x, z, meia largura, meio comprimento
        Transform _colliders;
        Mesh _cube;
        System.Random _rng;

        void Awake() { Build(transform); }

        public void Build(Transform owner)
        {
            if (_colliders != null) return;
            var root = new GameObject("Cenario extra").transform;
            _colliders = new GameObject("Arvores (colisao)").transform;
            _colliders.SetParent(root, false);
            var tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _cube = tmp.GetComponent<MeshFilter>().sharedMesh;
            DestroyImmediate(tmp);
            _rng = new System.Random(77);
            var buildings = GameObject.Find("Predios");
            if (buildings != null)
                foreach (Transform b in buildings.transform)
                    _blocked.Add(new Vector4(b.position.x, b.position.z, b.localScale.x / 2f + 14f, b.localScale.z / 2f + 14f));

            Material trunk = Mat("troncos", new Color(0.36f, 0.24f, 0.15f));
            Material[] leaves =
            {
                Mat("folhas-a", new Color(0.18f, 0.36f, 0.14f)), Mat("folhas-b", new Color(0.30f, 0.44f, 0.14f)),
                Mat("folhas-c", new Color(0.55f, 0.42f, 0.13f)),
            };
            Material pine = Paint(trunk, new Color(0.10f, 0.27f, 0.17f)), wall = Paint(trunk, new Color(0.88f, 0.82f, 0.70f)),
                roof = Paint(trunk, new Color(0.62f, 0.22f, 0.16f)), hay = Paint(trunk, new Color(0.82f, 0.66f, 0.26f)),
                metal = Paint(trunk, new Color(0.55f, 0.58f, 0.62f)), orange = Paint(trunk, new Color(0.95f, 0.45f, 0.10f));

            Houses(wall, roof);          // primeiro: as arvores desviam delas
            Airfield(metal, roof, wall, orange);
            Farms(trunk);                // antes das arvores, que desviam das fazendas
            Trees(trunk, leaves, pine);
            Bushes(leaves);
            Hay(hay);
            Hills(trunk, pine);
            ApproachPines(trunk, pine);
            Flush(root);
        }

        float Range(float a, float b) { return a + (float)_rng.NextDouble() * (b - a); }

        // corredor da pista e da aproximacao livres, e longe dos predios
        bool Clear(float x, float z)
        {
            float margin = z < -600f || z > 600f ? 130f : 75f;
            if (Mathf.Abs(x) < margin) return false;
            foreach (var b in _blocked)
                if (Mathf.Abs(x - b.x) < b.z && Mathf.Abs(z - b.y) < b.w) return false;
            return true;
        }

        void Trees(Material trunk, Material[] leaves, Material pine)
        {
            for (int group = 0; group < 420; group++)
            {
                // metade perto da pista (e onde se ve de perto), metade espalhada
                bool near = group % 2 == 0;
                float cx = near ? Range(90f, 500f) * (_rng.Next(2) == 0 ? -1f : 1f) : Range(-2000f, 2000f);
                float cz = near ? Range(-2400f, 1400f) : Range(-3600f, 3200f);
                bool pines = _rng.Next(3) != 0; // a maioria e pinheiro, como na imagem conceito
                Material tone = leaves[_rng.Next(leaves.Length)];
                int count = _rng.Next(4, 12);
                for (int i = 0; i < count; i++)
                {
                    float x = cx + Range(-30f, 30f), z = cz + Range(-30f, 30f);
                    if (!Clear(x, z)) continue;
                    float s = Range(0.7f, 1.6f);
                    Box(trunk, x, 1.5f * s, z, 0.9f * s, 3f * s, 0.9f * s);
                    if (pines)
                        PineCrown(pine, x, z, s);
                    else
                    {
                        Box(tone, x, 4.5f * s, z, 5f * s, 3f * s, 5f * s);
                        Box(tone, x, 7f * s, z, 3.2f * s, 2f * s, 3.2f * s);
                    }
                    Solid(new Vector3(x, 4.5f * s, z), new Vector3(3.5f, 9f, 3.5f) * s);
                }
            }
        }

        void Bushes(Material[] leaves)
        {
            for (int i = 0; i < 2500; i++)
            {
                float x = Range(-700f, 700f), z = Range(-2800f, 1600f);
                if (Mathf.Abs(x) < 24f || !Clear(x, z) && Mathf.Abs(x) > 75f) continue; // perto da pista so arbusto baixo
                var fase = FaseDirector.Current;
                if (fase != null && fase.hasAlternate && Mathf.Abs(x - fase.alternateCenterX) < fase.alternateHalfWidth + 2f) continue;
                float s = Range(0.6f, 1.6f);
                Material m = leaves[_rng.Next(leaves.Length)];
                Box(m, x, 0.4f * s, z, 1.8f * s, 0.8f * s, 1.6f * s);
                Box(m, x + 0.3f * s, 1f * s, z, 1f * s, 0.6f * s, 1f * s);
            }
        }

        void Hay(Material hay)
        {
            for (int field = 0; field < 45; field++)
            {
                float cx = Range(90f, 650f) * (_rng.Next(2) == 0 ? -1f : 1f), cz = Range(-2400f, 1400f);
                for (int i = 0; i < 9; i++)
                {
                    float x = cx + (i % 3) * 9f, z = cz + (i / 3) * 9f;
                    if (Clear(x, z)) Box(hay, x, 0.8f, z, 1.6f, 1.6f, 2.4f);
                }
            }
        }

        void Houses(Material wall, Material roof)
        {
            for (int village = 0; village < 14; village++)
            {
                float cx = Range(150f, 800f) * (village % 2 == 0 ? -1f : 1f), cz = Range(-2600f, 1800f);
                for (int i = 0; i < 4; i++)
                {
                    float x = cx + Range(-40f, 40f), z = cz + Range(-40f, 40f);
                    if (!Clear(x, z)) continue;
                    float w = Range(7f, 11f), d = Range(8f, 14f);
                    Box(wall, x, 2f, z, w, 4f, d);
                    Box(roof, x, 4.6f, z, w + 1f, 1.2f, d + 1f);
                    Box(roof, x, 5.6f, z, w * 0.6f, 0.9f, d + 1f);
                    Solid(new Vector3(x, 3f, z), new Vector3(w, 6f, d));
                    _blocked.Add(new Vector4(x, z, w / 2f + 8f, d / 2f + 8f));
                }
            }
        }

        // Coisas de aerodromo ao lado da pista: hangar, biruta e caixa d'agua.
        void Airfield(Material metal, Material roof, Material wall, Material orange)
        {
            Box(metal, -55f, 4f, -380f, 22f, 8f, 26f);
            Box(roof, -55f, 8.6f, -380f, 23f, 1.2f, 27f);
            Box(roof, -55f, 9.8f, -380f, 14f, 1.2f, 27f);
            Box(wall, -43.9f, 3f, -380f, 0.3f, 6f, 18f); // portao
            Solid(new Vector3(-55f, 5f, -380f), new Vector3(22f, 10f, 26f));

            Box(metal, 24f, 3f, -450f, 0.3f, 6f, 0.3f);  // biruta
            for (int i = 0; i < 4; i++)
                Box(i % 2 == 0 ? orange : wall, 24.6f + i * 0.9f, 5.8f - i * 0.12f, -450f, 0.9f, 1f - i * 0.18f, 1f - i * 0.18f);

            for (int i = 0; i < 4; i++)
                Box(metal, -60f + (i % 2) * 6f, 8f, -300f + (i / 2) * 6f, 0.6f, 16f, 0.6f);
            Box(wall, -57f, 18f, -297f, 9f, 5f, 9f);
            Box(roof, -57f, 21f, -297f, 9.6f, 1f, 9.6f);
            Solid(new Vector3(-57f, 11f, -297f), new Vector3(9f, 22f, 9f));
            _blocked.Add(new Vector4(-55f, -340f, 30f, 80f));
        }

        void Box(Material m, float x, float y, float z, float w, float h, float d)
        {
            var key = (m, Mathf.FloorToInt(x / Chunk), Mathf.FloorToInt(z / Chunk));
            if (!_parts.TryGetValue(key, out var list)) _parts[key] = list = new List<CombineInstance>();
            list.Add(new CombineInstance { mesh = _cube, transform = Matrix4x4.TRS(new Vector3(x, y, z), Quaternion.identity, new Vector3(w, h, d)) });
        }

        void Solid(Vector3 center, Vector3 size)
        {
            var col = new GameObject("Solido").AddComponent<BoxCollider>();
            col.transform.SetParent(_colliders, false);
            col.transform.position = center;
            col.size = size;
        }

        void Flush(Transform root)
        {
            foreach (var kv in _parts)
            {
                var mesh = new Mesh { name = "Extra", indexFormat = IndexFormat.UInt32 };
                mesh.CombineMeshes(kv.Value.ToArray(), true, true);
                var go = new GameObject("Extra");
                go.transform.SetParent(root, false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                go.AddComponent<MeshRenderer>().sharedMaterial = kv.Key.Item1;
            }
            _parts.Clear();
        }

        // usa o material das arvores que ja existem na cena (mesma luz); se faltar, cria um
        static Material Mat(string sceneObject, Color fallback)
        {
            var go = GameObject.Find(sceneObject);
            var r = go != null ? go.GetComponent<MeshRenderer>() : null;
            if (r != null) return r.sharedMaterial;
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            m.SetColor("_BaseColor", fallback);
            m.SetFloat("_Smoothness", 0.08f);
            return m;
        }

        static Material Paint(Material like, Color color)
        {
            var m = new Material(like);
            m.SetColor("_BaseColor", color);
            return m;
        }
    }
}
