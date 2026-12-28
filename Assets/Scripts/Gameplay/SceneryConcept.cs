using UnityEngine;

namespace Aviao.Gameplay
{
    /// <summary>
    /// Parte do cenario inspirada na imagem conceito (docs/arte/referencia): morros em degraus com grama,
    /// pinheiros, fazendas com celeiro, trator, cercas, plantacao e estradas de terra.
    /// </summary>
    public partial class SceneryExtras
    {
        Material _pineLight;

        void PineCrown(Material pine, float x, float z, float s, float baseY = 0f)
        {
            if (_pineLight == null) _pineLight = Paint(pine, new Color(0.17f, 0.42f, 0.22f));
            for (int k = 0; k < 4; k++)
                Box(k % 2 == 0 ? pine : _pineLight, x, baseY + (3.2f + k * 1.8f) * s, z,
                    (4.6f - k) * s, 1.8f * s, (4.6f - k) * s);
        }

        // Bosques de pinheiros dos dois lados da aproximacao, onde o jogador ve de perto.
        void ApproachPines(Material trunk, Material pine)
        {
            for (int group = 0; group < 70; group++)
            {
                float cx = Range(105f, 320f) * (group % 2 == 0 ? -1f : 1f), cz = Range(-2600f, 900f);
                for (int i = 0; i < 12; i++)
                {
                    float x = cx + Range(-22f, 22f), z = cz + Range(-22f, 22f), s = Range(0.9f, 1.6f);
                    if (!Clear(x, z) || NearAlternate(x)) continue;
                    Box(trunk, x, 1.5f * s, z, 0.9f * s, 3f * s, 0.9f * s);
                    PineCrown(pine, x, z, s);
                    Solid(new Vector3(x, 4.5f * s, z), new Vector3(3.5f, 9f, 3.5f) * s);
                }
            }
        }

        static bool NearAlternate(float x)
        {
            var fase = FaseDirector.Current;
            return fase != null && fase.hasAlternate && Mathf.Abs(x - fase.alternateCenterX) < fase.alternateHalfWidth + 30f;
        }

        // Morros com laterais de terra e topo de grama. Os de longe tomam o lugar das montanhas cinzas,
        // nas mesmas posicoes; os de perto ficam fora do corredor de voo e tem colisao.
        void Hills(Material trunk, Material pine)
        {
            Material grass = Paint(trunk, new Color(0.27f, 0.47f, 0.17f)), grass2 = Paint(trunk, new Color(0.33f, 0.55f, 0.20f)),
                earth = Paint(trunk, new Color(0.50f, 0.34f, 0.21f)), rock = Paint(trunk, new Color(0.46f, 0.47f, 0.47f));

            var old = GameObject.Find("montanhas");
            if (old != null && old.TryGetComponent(out MeshRenderer oldMesh))
            {
                oldMesh.enabled = false;
                var far = new System.Random(5); // mesma semente das montanhas originais: mesmo lugar e tamanho
                for (int i = 0; i < 56; i++)
                {
                    float angle = i / 56f * Mathf.PI * 2f + (float)far.NextDouble() * 0.08f;
                    float radius = 3600f + (float)far.NextDouble() * 350f;
                    float x = Mathf.Sin(angle) * radius, z = Mathf.Cos(angle) * radius;
                    float width = 350f + (float)far.NextDouble() * 350f;
                    float height = 90f + (float)far.NextDouble() * 230f;
                    Hill(x, z, width, height, 6, i % 2 == 0 ? grass : grass2, height > 220f ? rock : earth, false);
                }
            }

            for (int i = 0; i < 26; i++)
            {
                float x = Range(620f, 1900f) * (i % 2 == 0 ? -1f : 1f), z = Range(-3000f, 2400f);
                float width = Range(90f, 220f), height = Range(18f, 55f);
                int steps = 3 + _rng.Next(2);
                if (_blocked.Exists(b => Mathf.Abs(x - b.x) < b.z + width / 2f && Mathf.Abs(z - b.y) < b.w + width / 2f)) continue; // nao enterra casas
                Hill(x, z, width, height, steps, i % 3 == 0 ? grass2 : grass, earth, true);
                for (int tree = 0; tree < 14; tree++) // pinheiros no alto
                {
                    float top = width / steps * 0.42f, tx = x + Range(-top, top), tz = z + Range(-top, top), s = Range(0.9f, 1.5f);
                    Box(trunk, tx, height + 1.5f * s, tz, 0.9f * s, 3f * s, 0.9f * s);
                    PineCrown(pine, tx, tz, s, height);
                }
            }
        }

        void Hill(float x, float z, float width, float height, int steps, Material top, Material side, bool solid)
        {
            float step = height / steps;
            for (int k = 0; k < steps; k++)
            {
                float w = width * (1f - k / (float)steps), cap = Mathf.Min(step * 0.25f, 6f);
                Box(side, x, step * k + (step - cap) * 0.5f, z, w, step - cap, w);
                Box(top, x, step * (k + 1) - cap * 0.5f, z, w + 2f, cap, w + 2f);
                if (solid) Solid(new Vector3(x, step * (k + 0.5f), z), new Vector3(w, step, w));
            }
            if (solid) _blocked.Add(new Vector4(x, z, width / 2f + 6f, width / 2f + 6f));
        }

        void Farms(Material like)
        {
            Material red = Paint(like, new Color(0.66f, 0.16f, 0.11f)), white = Paint(like, new Color(0.93f, 0.91f, 0.86f)),
                dark = Paint(like, new Color(0.24f, 0.17f, 0.14f)), wood = Paint(like, new Color(0.47f, 0.31f, 0.17f)),
                dirt = Paint(like, new Color(0.66f, 0.50f, 0.31f)), soil = Paint(like, new Color(0.40f, 0.27f, 0.16f)),
                crop = Paint(like, new Color(0.40f, 0.62f, 0.18f)), orange = Paint(like, new Color(0.90f, 0.40f, 0.08f)),
                tire = Paint(like, new Color(0.09f, 0.09f, 0.10f));

            // estrada de terra ao longo da aproximacao, um pouco a direita
            const float roadX = 92f;
            for (float z = -2600f; z < 700f; z += 40f)
                Box(dirt, roadX + Mathf.Sin(z * 0.006f) * 5f, 0.06f, z + 20f, 7f, 0.12f, 41f);

            foreach (float z in new[] { -2100f, -1350f, -700f, 180f })
            {
                float side = z == -1350f ? -1f : 1f;
                float x = side * 150f;
                if (NearAlternate(x)) continue;
                if (side > 0f) Box(dirt, (roadX + x) * 0.5f, 0.07f, z - 22f, x - roadX, 0.13f, 6f);

                // celeiro vermelho com portao e detalhes brancos
                Box(red, x, 4f, z, 14f, 8f, 18f);
                Box(dark, x, 9f, z, 15.2f, 2f, 19f);
                Box(dark, x, 10.8f, z, 10f, 1.8f, 19f);
                Box(dark, x, 12.2f, z, 5f, 1.2f, 19f);
                float front = z - 9.1f;
                Box(white, x, 3f, front, 6.4f, 6f, 0.2f);
                Box(red, x - 1.5f, 2.8f, front - 0.1f, 2.6f, 5.2f, 0.15f);
                Box(red, x + 1.5f, 2.8f, front - 0.1f, 2.6f, 5.2f, 0.15f);
                Box(white, x, 7.6f, front, 2.2f, 1.8f, 0.2f);
                Solid(new Vector3(x, 6f, z), new Vector3(15f, 12f, 19f));
                Box(white, x + side * 11f, 6f, z + 4f, 4.5f, 12f, 4.5f); // silo
                Box(red, x + side * 11f, 12.6f, z + 4f, 5.2f, 1.2f, 5.2f);
                Solid(new Vector3(x + side * 11f, 6.5f, z + 4f), new Vector3(5f, 13f, 5f));

                // plantacao em fileiras e cerca em volta
                float fz = z + 38f;
                Box(soil, x, 0.05f, fz, 44f, 0.1f, 34f);
                for (int row = 0; row < 9; row++)
                    for (int plant = 0; plant < 14; plant++)
                        Box(crop, x - 19.5f + plant * 3f, 0.55f, fz - 14f + row * 3.5f, 1.4f, 0.9f, 1.4f);
                Fence(wood, x - 24f, x + 24f, fz - 19f, fz + 19f);

                Tractor(x - side * 16f, z - 20f, orange, tire, wood, dark);
                _blocked.Add(new Vector4(x, z + 18f, 34f, 48f));
            }
        }

        void Fence(Material wood, float x0, float x1, float z0, float z1)
        {
            foreach (float z in new[] { z0, z1 })
            {
                for (float x = x0; x <= x1; x += 6f) Box(wood, x, 0.8f, z, 0.45f, 1.6f, 0.45f);
                foreach (float y in new[] { 0.6f, 1.2f }) Box(wood, (x0 + x1) * 0.5f, y, z, x1 - x0, 0.22f, 0.22f);
            }
            foreach (float x in new[] { x0, x1 })
            {
                for (float z = z0; z <= z1; z += 6.3f) Box(wood, x, 0.8f, z, 0.45f, 1.6f, 0.45f);
                foreach (float y in new[] { 0.6f, 1.2f }) Box(wood, x, y, (z0 + z1) * 0.5f, 0.22f, 0.22f, z1 - z0);
            }
        }

        void Tractor(float x, float z, Material body, Material tire, Material wood, Material dark)
        {
            Box(body, x, 1.5f, z + 0.9f, 1.4f, 1f, 2.4f);      // capo
            Box(body, x, 1.4f, z - 1f, 2f, 0.9f, 1.8f);        // base da cabine
            Box(dark, x, 2.7f, z - 1f, 1.7f, 1.7f, 1.6f);      // vidros
            Box(body, x, 3.7f, z - 1f, 2.1f, 0.3f, 2f);        // teto
            foreach (float side in new[] { -1.25f, 1.25f })
            {
                Box(tire, x + side, 1.1f, z - 1.1f, 0.6f, 2.2f, 2.2f);
                Box(tire, x + side * 0.8f, 0.6f, z + 1.6f, 0.45f, 1.2f, 1.2f);
                Box(tire, x + side, 0.7f, z - 4.6f, 0.45f, 1.4f, 1.4f); // rodas da carreta
            }
            Box(wood, x, 1.5f, z - 4.6f, 2.2f, 0.9f, 3.2f);    // carreta
        }
    }
}
