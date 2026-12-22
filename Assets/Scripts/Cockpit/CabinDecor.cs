using UnityEngine;
using UnityEngine.Rendering;
using Aviao.Toys;
using Aviao.Voxels;
using static Aviao.Cockpit.CockpitBuilder;

namespace Aviao.Cockpit
{
    /// <summary>
    /// Enfeites e detalhes das cabines, todos gerados por codigo e com desenho proprio:
    /// detalhes fixos (parafusos, fone, copo, saida de ar, bussola) e os itens da lojinha.
    /// Bonecos = voxels pequenos; pinheirinho e foto = imagem 2D em camadas (parece ter volume).
    /// </summary>
    public static class CabinDecor
    {
        public const string PrefPoints = "aviao.loja.pontos", PrefOwned = "aviao.loja.meus", PrefEquipped = "aviao.loja.usando";
        const string RootChild = "Decor";
        const float V = 0.005f; // voxel dos detalhes: 5 mm

        /// <summary>So para as fotos automaticas: mostra todos os itens sem mexer no que foi comprado.</summary>
        public static bool PreviewAll;

        public static CabinWallet LoadWallet()
        {
            return new CabinWallet(PlayerPrefs.GetInt(PrefPoints, 0), PlayerPrefs.GetString(PrefOwned, ""),
                PlayerPrefs.HasKey(PrefEquipped) ? PlayerPrefs.GetString(PrefEquipped) : null);
        }

        public static void SaveWallet(CabinWallet w)
        {
            PlayerPrefs.SetInt(PrefPoints, w.Points);
            PlayerPrefs.SetString(PrefOwned, w.OwnedText);
            PlayerPrefs.SetString(PrefEquipped, w.EquippedText);
            PlayerPrefs.Save();
        }

        /// <summary>(Re)cria os enfeites dentro da cabine. topY = altura da moldura de cima do para-brisa.</summary>
        public static void Attach(Transform cockpit, float topY)
        {
            Transform old = cockpit.Find(RootChild);
            if (old != null) { old.name = "DecorAntigo"; Object.Destroy(old.gameObject); }
            var root = new GameObject(RootChild).transform;
            root.SetParent(cockpit, false);

            Details(root);
            Compass(root, topY);

            CabinWallet w = LoadWallet();
            if (PreviewAll || w.IsEquipped("cachorro")) Dog(root, new Vector3(0.08f, 0.12f, 1.14f));
            if (PreviewAll || w.IsEquipped("havaiana")) Hula(root, new Vector3(0.19f, 0.12f, 1.14f));
            if (PreviewAll || w.IsEquipped("piloto")) Captain(root, new Vector3(0.285f, 0.12f, 1.14f));
            if (PreviewAll || w.IsEquipped("pinheiro")) Tree(root, new Vector3(0.11f, topY, 1.11f));
            if (PreviewAll || w.IsEquipped("foto")) Photo(root, new Vector3(0.36f, 0.095f, 1.105f));
        }

        // ---------------------------------------------------------------- pecas

        static Color32 C(int r, int g, int b) { return new Color32((byte)r, (byte)g, (byte)b, 255); }

        static int I(float cm) { return Mathf.RoundToInt(cm * 0.01f / V); }

        // caixa em centimetros, relativa a origem da peca
        internal static void B(VoxelModel m, Color32 c, float x0, float y0, float z0, float x1, float y1, float z1)
        {
            int ax = I(x0), ay = I(y0), az = I(z0);
            for (int x = ax; x < Mathf.Max(ax + 1, I(x1)); x++)
                for (int y = ay; y < Mathf.Max(ay + 1, I(y1)); y++)
                    for (int z = az; z < Mathf.Max(az + 1, I(z1)); z++)
                        m.Set(x, y, z, c, "P");
        }

        internal static Transform Piece(Transform parent, string name, Vector3 pos, System.Action<VoxelModel> paint)
        {
            var model = new VoxelModel(V);
            paint(model);
            Texture2D palette = model.CreatePaletteTexture();
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.AddComponent<MeshFilter>().sharedMesh = VoxelMeshBuilder.Build(model.GetPart("P"), V, palette, Vector3.zero);
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = CreateMaterial(palette);
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
            return go.transform;
        }

        static void Toy(Transform part, float hz, float damping, float gain, bool hanging = false)
        {
            var t = part.gameObject.AddComponent<CabinToy>();
            t.Hz = hz; t.Damping = damping; t.Gain = gain; t.Hanging = hanging;
        }

        // Cachorrinho cabecudo, olhando para o piloto: focinho saliente, orelhas caidas, olhos grandes e coleira.
        static void Dog(Transform root, Vector3 at)
        {
            Color32 pelo = C(226, 164, 86), escuro = C(120, 68, 34), branco = C(255, 250, 238), preto = C(16, 14, 14),
                coleira = C(230, 40, 44), lingua = C(255, 110, 130), ouro = C(255, 204, 40), base_ = C(40, 110, 200);
            var body = Piece(root, "Cachorro", at, m =>
            {
                B(m, base_, -3f, 0f, -2.5f, 3f, 0.5f, 3f);
                B(m, pelo, -2f, 0.5f, -0.5f, 2f, 3f, 2.5f);       // corpo sentado
                B(m, branco, -1f, 0.5f, -1f, 1f, 2.5f, -0.5f);    // peito
                B(m, pelo, -2f, 0.5f, -2f, -1f, 1.5f, -0.5f);     // patas da frente
                B(m, pelo, 1f, 0.5f, -2f, 2f, 1.5f, -0.5f);
                B(m, branco, -2f, 0.5f, -2.5f, -1f, 1f, -2f);
                B(m, branco, 1f, 0.5f, -2.5f, 2f, 1f, -2f);
                B(m, escuro, -0.5f, 2f, 2.5f, 0.5f, 4f, 3f);      // rabo
                B(m, coleira, -1.5f, 3f, -1f, 1.5f, 3.5f, 2f);
                B(m, ouro, -0.5f, 2.5f, -1.5f, 0.5f, 3f, -1f);    // plaquinha
            });
            var head = Piece(body, "Cabeca", new Vector3(0f, 0.035f, 0f), m =>
            {
                B(m, pelo, -3f, 0.5f, -2f, 3f, 5.5f, 2f);
                B(m, escuro, -4.5f, 1f, -1f, -3f, 5f, 1f);        // orelhas caidas
                B(m, escuro, 3f, 1f, -1f, 4.5f, 5f, 1f);
                B(m, branco, -0.5f, 3f, -2.5f, 0.5f, 5.5f, -2f);  // mancha na testa
                B(m, branco, -2f, 0f, -4f, 2f, 2.5f, -2f);        // focinho
                B(m, preto, -1f, 2f, -4.5f, 1f, 3f, -3.5f);       // nariz
                B(m, preto, -1f, 0.5f, -4.5f, 1f, 1f, -4f);       // boca
                B(m, lingua, -0.5f, -0.5f, -4.5f, 0.5f, 0.5f, -4f);
                B(m, branco, -2.5f, 3f, -2.5f, -1f, 4.5f, -2f);   // olhos
                B(m, branco, 1f, 3f, -2.5f, 2.5f, 4.5f, -2f);
                B(m, preto, -2f, 3f, -3f, -1f, 4f, -2.5f);
                B(m, preto, 1f, 3f, -3f, 2f, 4f, -2.5f);
            });
            body.localScale = Vector3.one * 1.5f;
            body.localRotation = Quaternion.Euler(0f, 24f, 0f);   // virado para o olho do piloto
            foreach (var r in body.GetComponentsInChildren<MeshRenderer>())
                r.sharedMaterial.SetColor("_EmissionColor", new Color(0.55f, 0.55f, 0.55f, 1f));
            Toy(head, 2.2f, 0.07f, 1.8f);
        }

        static void Hula(Transform root, Vector3 at)
        {
            Color32 pele = C(196, 134, 92), palha = C(120, 160, 52), palhaClara = C(176, 196, 76), flor = C(230, 56, 104), cabelo = C(40, 26, 22), preto = C(20, 18, 18), madeira = C(110, 72, 40);
            var feet = Piece(root, "Havaiana", at, m =>
            {
                B(m, madeira, -2f, 0f, -2f, 2f, 0.5f, 2f);
                B(m, pele, -1f, 0.5f, -0.5f, -0.5f, 2.5f, 0.5f);
                B(m, pele, 0.5f, 0.5f, -0.5f, 1f, 2.5f, 0.5f);
            });
            var hips = Piece(feet, "Corpo", new Vector3(0f, 0.024f, 0f), m =>
            {
                for (int i = 0; i < 8; i++) // saia de palha em tiras
                {
                    float x = -2f + i * 0.5f;
                    B(m, i % 2 == 0 ? palha : palhaClara, x, -1f, -1.5f, x + 0.5f, 1.5f, 1.5f);
                }
                B(m, flor, -1.5f, 1.5f, -1f, 1.5f, 2f, 1f);
                B(m, pele, -1f, 2f, -0.5f, 1f, 4f, 0.5f);
                B(m, flor, -1f, 3f, -1f, 1f, 4f, -0.5f);
                B(m, pele, -2.5f, 2f, -0.5f, -1.5f, 4f, 0f);
                B(m, pele, 1.5f, 3f, -0.5f, 2.5f, 5f, 0f);
                B(m, pele, -1f, 4f, -1f, 1f, 6f, 1f);
                B(m, cabelo, -1.5f, 3.5f, 0f, 1.5f, 6.5f, 1.5f);
                B(m, cabelo, -1f, 6f, -1f, 1f, 6.5f, 0f);
                B(m, flor, 0.5f, 5.5f, -1.5f, 1.5f, 6.5f, -1f);
                B(m, preto, -0.5f, 5f, -1.5f, 0f, 5.5f, -1f);
                B(m, preto, 0.5f, 5f, -1.5f, 1f, 5.5f, -1f);
            });
            Toy(hips, 1.7f, 0.1f, 1.3f);
        }

        static void Captain(Transform root, Vector3 at)
        {
            Color32 farda = C(34, 52, 96), pele = C(232, 184, 146), ouro = C(244, 192, 40), branco = C(238, 238, 236), preto = C(20, 18, 18), bigode = C(90, 56, 34);
            var body = Piece(root, "Pilotinho", at, m =>
            {
                B(m, preto, -2f, 0f, -1.5f, 2f, 0.5f, 1.5f);
                B(m, farda, -1.5f, 0.5f, -1f, 1.5f, 3f, 1f);
                B(m, branco, -0.5f, 2f, -1.5f, 0.5f, 3f, -1f);
                B(m, ouro, -1.5f, 2f, -1.5f, -1f, 2.5f, -1f);
            });
            var head = Piece(body, "Cabeca", new Vector3(0f, 0.03f, 0f), m =>
            {
                B(m, pele, -2.5f, 0f, -2f, 2.5f, 4f, 2f);
                B(m, farda, -3f, 4f, -2.5f, 3f, 5.5f, 2.5f);
                B(m, preto, -2.5f, 3.5f, -3f, 2.5f, 4f, -2f);
                B(m, ouro, -0.5f, 4.5f, -3f, 0.5f, 5f, -2.5f);
                B(m, preto, -1.5f, 2.5f, -2.5f, -0.5f, 3f, -2f);
                B(m, preto, 0.5f, 2.5f, -2.5f, 1.5f, 3f, -2f);
                B(m, bigode, -1.5f, 1f, -2.5f, 1.5f, 1.5f, -2f);
            });
            Toy(head, 2f, 0.09f, 1.5f);
        }

        static void Details(Transform root)
        {
            Color32 metal = C(168, 172, 178), preto = C(18, 19, 22), cinza = C(72, 76, 84), branco = C(232, 232, 228), vermelho = C(200, 44, 40), couro = C(96, 66, 44);
            Piece(root, "Detalhes", new Vector3(0f, 0f, 1.155f), m =>
            {
                // parafusos entre os relogios
                foreach (float x in new[] { -41f, -29.5f, -18.5f, -7.5f, 3f })
                    foreach (float y in new[] { -6f, 5.5f })
                        B(m, metal, x, y, 0f, x + 1f, y + 1f, 0.5f);
                // chaves a direita da barra de potencia
                for (int i = 0; i < 3; i++)
                {
                    float x = 8.5f + i * 2f;
                    B(m, cinza, x, 3.5f, -0.5f, x + 1.5f, 5.5f, 0.5f);
                    B(m, i == 0 ? vermelho : branco, x + 0.5f, 4.5f, -1.5f, x + 1f, 5.5f, -0.5f);
                }
                // saida de ar do lado do copiloto
                B(m, cinza, 30f, -2f, -0.5f, 36f, 4f, 0f);
                for (int i = 0; i < 4; i++) B(m, preto, 31f, -1f + i * 1.3f, -1f, 35f, -0.4f + i * 1.3f, -0.5f);
            });
            // fone de ouvido pendurado na coluna esquerda
            Piece(root, "Fone", new Vector3(-0.385f, 0.13f, 1.11f), m =>
            {
                B(m, preto, -2.5f, 6f, 0f, 2.5f, 7f, 1f);
                B(m, preto, -3.5f, 1f, 0f, -2.5f, 6f, 1f);
                B(m, preto, 2.5f, 1f, 0f, 3.5f, 6f, 1f);
                B(m, cinza, -4.5f, -2f, -1f, -2f, 2f, 1.5f);
                B(m, cinza, 2f, -2f, -1f, 4.5f, 2f, 1.5f);
                B(m, preto, -0.5f, -8f, 0.5f, 0f, -1f, 1f);
            });
            // copo de cafe no painel, lado do copiloto
            Piece(root, "Copo", new Vector3(0.43f, 0.12f, 1.14f), m =>
            {
                B(m, branco, -2f, 0f, -2f, 2f, 5f, 2f);
                B(m, couro, -2.5f, 1.5f, -2.5f, 2.5f, 3.5f, 2.5f);
                B(m, preto, -2f, 5f, -2f, 2f, 5.5f, 2f);
            });
        }

        static void Compass(Transform root, float topY)
        {
            Color32 preto = C(18, 19, 22), metal = C(168, 172, 178), branco = C(240, 240, 236), vermelho = C(230, 50, 44);
            var at = new Vector3(-0.07f, topY - 0.03f, 1.11f);
            Piece(root, "Bussola", at, m =>
            {
                B(m, preto, -3f, -3f, 0f, 3f, 3f, 2f);
                B(m, metal, -0.5f, 3f, 0.5f, 0.5f, 4f, 1.5f);
            });
            Transform needle = Piece(root, "Agulha", at + new Vector3(0f, 0f, -0.006f), m =>
            {
                B(m, vermelho, -0.5f, 0f, 0f, 0.5f, 2.5f, 0.5f);
                B(m, branco, -0.5f, -2.5f, 0f, 0.5f, 0f, 0.5f);
            });
            needle.gameObject.AddComponent<CabinCompass>();
        }

        // ---------------------------------------------------------------- itens 2D em camadas

        static void Tree(Transform root, Vector3 at)
        {
            string[] art =
            {
                ".....g.....", "....ggg....", "...gGggg...", "....ggg....", "...gGggg...", "..ggGggggg.",
                "...ggggg...", "..gGggggg..", ".ggGgggggg.", "ggggggggggg", "....bbb....", "....bbb....",
            };
            var pivot = new GameObject("Pinheirinho").transform;
            pivot.SetParent(root, false);
            pivot.localPosition = at;
            Piece(pivot, "Cordao", new Vector3(0f, -0.04f, 0f), m => B(m, C(230, 230, 220), 0f, 0f, 0f, 0.5f, 4f, 0.5f));
            Flat(pivot, art, 0.0055f, new Vector3(0.001f, -0.073f, 0f));
            Toy(pivot, 1.5f, 0.05f, 1.8f, true);
        }

        static void Photo(Transform root, Vector3 at)
        {
            string[] art =
            {
                "wwwwwwwwwwwwww", "wssssssssssssw", "wssssssssyyssw", "wssssssssyyssw", "wsssmsssssssww",
                "wssmmmssssmssw", "wsmmmmmssmmmsw", "wggggggggggggw", "wggrggggggkggw", "wwwwwwwwwwwwww", "wwwwwwwwwwwwww",
            };
            var go = new GameObject("Foto").transform;
            go.SetParent(root, false);
            go.localPosition = at;
            go.localRotation = Quaternion.Euler(0f, 0f, -7f);
            Flat(go, art, 0.0055f, Vector3.zero);
        }

        // Imagem de poucos pixels repetida em 4 camadas (as de tras mais escuras): parece ter espessura.
        static void Flat(Transform parent, string[] art, float pixel, Vector3 pos)
        {
            int h = art.Length, w = art[0].Length;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    Color32 c = new Color32(0, 0, 0, 0);
                    switch (x < art[y].Length ? art[y][x] : '.')
                    {
                        case 'g': c = C(46, 128, 62); break;
                        case 'G': c = C(96, 176, 92); break;
                        case 'b': c = C(120, 78, 44); break;
                        case 'w': c = C(244, 240, 230); break;
                        case 's': c = C(120, 184, 232); break;
                        case 'y': c = C(252, 208, 60); break;
                        case 'm': c = C(108, 100, 140); break;
                        case 'r': c = C(220, 60, 50); break;
                        case 'k': c = C(60, 44, 36); break;
                    }
                    tex.SetPixel(x, h - 1 - y, c);
                }
            tex.Apply();
            var sprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 1f / pixel);
            for (int i = 3; i >= 0; i--)
            {
                var layer = new GameObject("Camada" + i).AddComponent<SpriteRenderer>();
                layer.transform.SetParent(parent, false);
                layer.transform.localPosition = pos + new Vector3(0f, 0f, i * 0.0012f);
                layer.sprite = sprite;
                layer.sortingOrder = 3 - i;
                float k = i == 0 ? 1f : 0.55f;
                layer.color = new Color(k, k, k, 1f);
            }
        }
    }
}
