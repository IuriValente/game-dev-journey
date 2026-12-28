using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Aviao.Editor
{
    /// <summary>
    /// Visual "fim de tarde": sol baixo, ceu com nuvens, neblina, efeitos de camera, campos,
    /// arvores, montanhas, janelas nos predios e luzes de pista. Menu: Aviao/Aplicar visual.
    /// Pode rodar quantas vezes quiser. Nao mexe no aviao, na fisica nem nas regras do jogo.
    /// </summary>
    public static class VisualUpgrade
    {
        const string ScenePath = "Assets/Scenes/Prototipo.unity";
        const string ArtDir = "Assets/Art/Cenario";
        const string RootName = "Cenario Visual";

        static readonly Color Neblina = new Color(0.82f, 0.68f, 0.58f);

        [MenuItem("Aviao/Aplicar visual (fim de tarde)")]
        public static void ApplyFromMenu()
        {
            if (Application.isPlaying) return;
            ApplyToOpenScene();
            EditorSceneManager.MarkAllScenesDirty();
        }

        // Uso: Unity -batchmode -quit -projectPath PASTA -executeMethod Aviao.Editor.VisualUpgrade.ApplyFromCommandLine
        public static void ApplyFromCommandLine()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath);
            ApplyToOpenScene();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        public static void ApplyToOpenScene()
        {
            PlayerSettings.colorSpace = ColorSpace.Linear; // necessario para luz realista

            var old = GameObject.Find(RootName);
            if (old != null) Object.DestroyImmediate(old);
            if (!AssetDatabase.IsValidFolder("Assets/Art")) AssetDatabase.CreateFolder("Assets", "Art");
            if (!AssetDatabase.IsValidFolder(ArtDir)) AssetDatabase.CreateFolder("Assets/Art", "Cenario");

            SetupPipeline();
            var sun = SetupSun();
            SetupSkyAndFog(sun);
            SetupPostProcessing();
            SetupMaterials();

            var root = new GameObject(RootName).transform;
            BuildTrees(root);
            BuildMountains(root);
            BuildWindows(root);
            BuildRunwayLights(root);
            EnsurePlaneMenu();
            AssetDatabase.SaveAssets();
        }

        static void EnsurePlaneMenu()
        {
            if (Object.FindAnyObjectByType<Aviao.UI.PlaneSelector>() == null)
                new GameObject("Menu do Aviao").AddComponent<Aviao.UI.PlaneSelector>();
        }

        // ---------- Renderizacao ----------
        static void SetupPipeline()
        {
            var urp = GraphicsSettings.defaultRenderPipeline as UniversalRenderPipelineAsset;
            if (urp != null)
            {
                var so = new SerializedObject(urp);
                SetInt(so, "m_ShadowCascadeCount", 4);
                SetInt(so, "m_MainLightShadowmapResolution", 4096);
                SetInt(so, "m_SoftShadowQuality", 3);
                so.ApplyModifiedPropertiesWithoutUndo();
                urp.shadowDistance = 600f;
                urp.cascade4Split = new Vector3(0.03f, 0.1f, 0.3f);
                urp.supportsHDR = true;
                urp.msaaSampleCount = 4;
                EditorUtility.SetDirty(urp);
            }

            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/Settings/PrototipoRenderer.asset");
            if (renderer == null) return;

            // sem este arquivo o URP ignora todos os efeitos de camera
            var rso = new SerializedObject(renderer);
            var post = rso.FindProperty("postProcessData");
            if (post != null)
                post.objectReferenceValue = AssetDatabase.LoadAssetAtPath<PostProcessData>(
                    "Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset");
            rso.ApplyModifiedPropertiesWithoutUndo();

            AddAmbientOcclusion(renderer);
            EditorUtility.SetDirty(renderer);
        }

        // Sombra suave nos cantos (SSAO): da volume aos blocos.
        static void AddAmbientOcclusion(UniversalRendererData renderer)
        {
            foreach (var f in renderer.rendererFeatures)
                if (f != null && f.GetType().Name == "ScreenSpaceAmbientOcclusion") return;

            var type = typeof(UniversalRendererData).Assembly.GetType("UnityEngine.Rendering.Universal.ScreenSpaceAmbientOcclusion");
            if (type == null) { Debug.LogWarning("[Aviao] SSAO nao encontrado nesta versao do URP."); return; }

            var feature = (ScriptableRendererFeature)ScriptableObject.CreateInstance(type);
            feature.name = "OclusaoDeAmbiente";
            AssetDatabase.AddObjectToAsset(feature, renderer);
            AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feature, out _, out long id);

            var so = new SerializedObject(renderer);
            var list = so.FindProperty("m_RendererFeatures");
            var map = so.FindProperty("m_RendererFeatureMap");
            list.arraySize++;
            list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = feature;
            map.arraySize++;
            map.GetArrayElementAtIndex(map.arraySize - 1).longValue = id;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetInt(SerializedObject so, string name, int value)
        {
            var p = so.FindProperty(name);
            if (p != null) p.intValue = value;
        }

        static Light SetupSun()
        {
            var go = GameObject.Find("Sol");
            if (go == null) go = new GameObject("Sol");
            var l = go.GetComponent<Light>();
            if (l == null) l = go.AddComponent<Light>();
            go.transform.rotation = Quaternion.Euler(19f, -52f, 0f); // sol baixo, atras e a direita
            l.type = LightType.Directional;
            l.color = new Color(1f, 0.80f, 0.57f);
            l.intensity = 2.1f;
            l.shadows = LightShadows.Soft;
            l.shadowStrength = 0.85f;
            RenderSettings.sun = l;
            return l;
        }

        static void SetupSkyAndFog(Light sun)
        {
            var shader = Shader.Find("Aviao/CeuFimDeTarde");
            var path = ArtDir + "/CeuFimDeTarde.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(shader); AssetDatabase.CreateAsset(m, path); }
            // o sol desenhado no ceu fica um pouco a frente e de lado, para aparecer nas curvas
            var dir = new Vector3(0.85f, 0.2f, 0.45f).normalized;
            m.SetVector("_DirSol", new Vector4(dir.x, dir.y, dir.z, 0f));
            EditorUtility.SetDirty(m);
            RenderSettings.skybox = m;

            // luz ambiente em 3 cores (nao depende de "assar" luz)
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.50f, 0.60f, 0.80f);
            RenderSettings.ambientEquatorColor = new Color(0.72f, 0.60f, 0.52f);
            RenderSettings.ambientGroundColor = new Color(0.30f, 0.26f, 0.20f);

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.00024f;
            RenderSettings.fogColor = Neblina;
        }

        static void SetupPostProcessing()
        {
            const string path = "Assets/Settings/PrototipoVolume.asset";
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, path);
            }
            foreach (var c in profile.components)
                if (c != null) Object.DestroyImmediate(c, true);
            profile.components.Clear();

            var tone = Add<Tonemapping>(profile);
            tone.mode.Override(TonemappingMode.ACES);
            var bloom = Add<Bloom>(profile);
            bloom.threshold.Override(1.05f);
            bloom.intensity.Override(0.55f);
            bloom.scatter.Override(0.7f);
            var color = Add<ColorAdjustments>(profile);
            color.postExposure.Override(0.35f);
            color.contrast.Override(10f);
            color.saturation.Override(12f);
            var wb = Add<WhiteBalance>(profile);
            wb.temperature.Override(8f);
            var vig = Add<Vignette>(profile);
            vig.intensity.Override(0.22f);
            vig.smoothness.Override(0.5f);
            EditorUtility.SetDirty(profile);

            var go = GameObject.Find("Volume Global");
            if (go == null) go = new GameObject("Volume Global");
            var vol = go.GetComponent<Volume>();
            if (vol == null) vol = go.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = profile;

            var cam = Object.FindAnyObjectByType<UnityEngine.Camera>();
            if (cam != null) cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
        }

        static T Add<T>(VolumeProfile profile) where T : VolumeComponent
        {
            var c = profile.Add<T>(false);
            c.name = typeof(T).Name;
            AssetDatabase.AddObjectToAsset(c, profile);
            return c;
        }

        // ---------- Materiais ----------
        static Material Mat(string name, Color color, float smoothness = 0.08f)
        {
            var path = ArtDir + "/" + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, path); }
            m.SetColor("_BaseColor", color);
            m.SetFloat("_Smoothness", smoothness);
            m.enableInstancing = true;
            EditorUtility.SetDirty(m);
            return m;
        }

        static Material Glow(string name, Color color, float strength)
        {
            var m = Mat(name, color);
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeIndirectEmission;
            m.SetColor("_EmissionColor", color.linear * strength);
            return m;
        }

        static void Tune(string name, Color color, float smoothness)
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/" + name + ".mat");
            if (m == null) return;
            m.SetColor("_BaseColor", color);
            m.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(m);
        }

        static void SetupMaterials()
        {
            Tune("Asfalto", new Color(0.20f, 0.19f, 0.20f), 0.28f);
            Tune("Concreto", new Color(0.72f, 0.68f, 0.62f), 0.1f);
            Tune("Tijolo", new Color(0.66f, 0.33f, 0.24f), 0.08f);
            Tune("FaixaBranca", new Color(0.90f, 0.88f, 0.82f), 0.2f);

            var grass = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Grama.mat");
            if (grass == null) return;
            grass.SetTexture("_BaseMap", FieldsTexture());
            grass.SetTextureScale("_BaseMap", new Vector2(8f, 8f)); // cada repeticao = 1 km
            grass.SetColor("_BaseColor", Color.white);
            grass.SetFloat("_Smoothness", 0f);
            EditorUtility.SetDirty(grass);
        }

        // Campos em retalhos, um "pixel" a cada 8 m (estilo voxel).
        static Texture2D FieldsTexture()
        {
            string path = ArtDir + "/campos.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (existing != null) return existing;

            const int size = 128;
            var rng = new System.Random(7);
            var tex = new Texture2D(size, size, TextureFormat.RGB24, true) { filterMode = FilterMode.Point, anisoLevel = 8 };
            Color[] palette =
            {
                new Color(0.29f, 0.45f, 0.18f), new Color(0.36f, 0.52f, 0.20f), new Color(0.24f, 0.39f, 0.17f),
                new Color(0.52f, 0.55f, 0.24f), new Color(0.68f, 0.57f, 0.28f), new Color(0.47f, 0.35f, 0.22f),
            };
            var px = new Color[size * size];
            for (int y = 0; y < size;)
            {
                int h = rng.Next(10, 24);
                for (int x = 0; x < size;)
                {
                    int w = rng.Next(12, 34);
                    var c = palette[rng.Next(palette.Length)];
                    for (int j = y; j < Mathf.Min(y + h, size); j++)
                        for (int i = x; i < Mathf.Min(x + w, size); i++)
                        {
                            bool edge = i == x || j == y;
                            float n = 0.92f + (float)rng.NextDouble() * 0.16f;
                            px[j * size + i] = (edge ? palette[2] * 0.8f : c) * n;
                        }
                    x += w;
                }
                y += h;
            }
            tex.SetPixels(px);
            tex.Apply(true);
            AssetDatabase.CreateAsset(tex, path);
            return tex;
        }

        // ---------- Cenario ----------
        static void AddBox(List<CombineInstance> list, Mesh cube, Vector3 center, Vector3 size)
        {
            list.Add(new CombineInstance { mesh = cube, transform = Matrix4x4.TRS(center, Quaternion.identity, size) });
        }

        static Mesh CubeMesh()
        {
            var tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var mesh = tmp.GetComponent<MeshFilter>().sharedMesh;
            Object.DestroyImmediate(tmp);
            return mesh;
        }

        // Junta todas as caixas de uma cor numa malha so (bem mais leve para desenhar).
        static void Combined(Transform root, string name, List<CombineInstance> list, Material mat, bool shadows = true)
        {
            var mesh = new Mesh { name = name, indexFormat = IndexFormat.UInt32 };
            mesh.CombineMeshes(list.ToArray(), true, true);
            string path = ArtDir + "/" + name + ".asset";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(mesh, path);

            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            if (!shadows) r.shadowCastingMode = ShadowCastingMode.Off;
            go.isStatic = true;
        }

        static bool Clear(float x, float z)
        {
            // corredor da pista e da aproximacao livres
            float margin = z < -600f || z > 600f ? 130f : 70f;
            if (Mathf.Abs(x) < margin) return false;
            var buildings = GameObject.Find("Predios");
            if (buildings != null)
                foreach (Transform b in buildings.transform)
                    if (Mathf.Abs(x - b.position.x) < b.localScale.x / 2f + 12f && Mathf.Abs(z - b.position.z) < b.localScale.z / 2f + 12f)
                        return false;
            return true;
        }

        static void BuildTrees(Transform root)
        {
            var cube = CubeMesh();
            var trunks = new List<CombineInstance>();
            var leaves = new[] { new List<CombineInstance>(), new List<CombineInstance>(), new List<CombineInstance>() };
            var colliders = new GameObject("Arvores (colisao)").transform;
            colliders.SetParent(root, false);

            var rng = new System.Random(21);
            float Range(float a, float b) => a + (float)rng.NextDouble() * (b - a);

            for (int group = 0; group < 260; group++)
            {
                var center = new Vector2(Range(-1500f, 1500f), Range(-3200f, 2600f));
                int count = rng.Next(5, 16);
                int tone = rng.Next(3);
                for (int i = 0; i < count; i++)
                {
                    float x = center.x + Range(-35f, 35f), z = center.y + Range(-35f, 35f);
                    if (!Clear(x, z)) continue;
                    float s = Range(0.8f, 1.5f);
                    AddBox(trunks, cube, new Vector3(x, 1.5f * s, z), new Vector3(0.9f, 3f, 0.9f) * s);
                    AddBox(leaves[tone], cube, new Vector3(x, 4.5f * s, z), new Vector3(5f, 3f, 5f) * s);
                    AddBox(leaves[tone], cube, new Vector3(x, 7f * s, z), new Vector3(3.2f, 2f, 3.2f) * s);
                    AddBox(leaves[tone], cube, new Vector3(x, 8.6f * s, z), new Vector3(1.6f, 1.2f, 1.6f) * s);

                    var col = new GameObject("Arvore").AddComponent<BoxCollider>();
                    col.transform.SetParent(colliders, false);
                    col.transform.position = new Vector3(x, 4.5f * s, z);
                    col.size = new Vector3(3.5f, 9f, 3.5f) * s;
                    col.gameObject.isStatic = true;
                }
            }

            Combined(root, "troncos", trunks, Mat("Tronco", new Color(0.36f, 0.24f, 0.15f)));
            Combined(root, "folhas-a", leaves[0], Mat("FolhaA", new Color(0.18f, 0.36f, 0.14f)));
            Combined(root, "folhas-b", leaves[1], Mat("FolhaB", new Color(0.30f, 0.44f, 0.14f)));
            Combined(root, "folhas-c", leaves[2], Mat("FolhaC", new Color(0.55f, 0.42f, 0.13f)));
        }

        // Montanhas em degraus no horizonte, longe da area de voo.
        static void BuildMountains(Transform root)
        {
            var cube = CubeMesh();
            var rock = new List<CombineInstance>();
            var rng = new System.Random(5);
            for (int i = 0; i < 56; i++)
            {
                float angle = i / 56f * Mathf.PI * 2f + (float)rng.NextDouble() * 0.08f;
                float radius = 3600f + (float)rng.NextDouble() * 350f;
                var p = new Vector3(Mathf.Sin(angle) * radius, 0f, Mathf.Cos(angle) * radius);
                float width = 350f + (float)rng.NextDouble() * 350f;
                float height = 90f + (float)rng.NextDouble() * 230f;
                const int steps = 6;
                for (int s = 0; s < steps; s++)
                {
                    float w = width * (1f - s / (float)steps);
                    AddBox(rock, cube, p + Vector3.up * (height / steps * (s + 0.5f)), new Vector3(w, height / steps, w));
                }
            }
            Combined(root, "montanhas", rock, Mat("Montanha", new Color(0.28f, 0.34f, 0.38f)), false);
        }

        static void BuildWindows(Transform root)
        {
            var buildings = GameObject.Find("Predios");
            if (buildings == null) return;
            var cube = CubeMesh();
            var glass = new List<CombineInstance>();
            var lit = new List<CombineInstance>();
            var roof = new List<CombineInstance>();
            var rng = new System.Random(11);

            foreach (Transform b in buildings.transform)
            {
                Vector3 c = b.position, size = b.localScale;
                for (float y = 2.5f; y < size.y - 1.5f; y += 4f)
                {
                    for (float x = -size.x / 2f + 3f; x <= size.x / 2f - 2f; x += 4.5f)
                        foreach (float side in new[] { -1f, 1f })
                            AddBox(rng.Next(5) == 0 ? lit : glass, cube,
                                new Vector3(c.x + x, y, c.z + side * (size.z / 2f + 0.05f)), new Vector3(2.2f, 1.8f, 0.15f));
                    for (float z = -size.z / 2f + 3f; z <= size.z / 2f - 2f; z += 4.5f)
                        foreach (float side in new[] { -1f, 1f })
                            AddBox(rng.Next(5) == 0 ? lit : glass, cube,
                                new Vector3(c.x + side * (size.x / 2f + 0.05f), y, c.z + z), new Vector3(0.15f, 1.8f, 2.2f));
                }
                AddBox(roof, cube, new Vector3(c.x, size.y + 0.4f, c.z), new Vector3(size.x + 1f, 0.8f, size.z + 1f));
            }

            Combined(root, "vidros", glass, Mat("Vidro", new Color(0.12f, 0.20f, 0.28f), 0.9f), false);
            Combined(root, "janelas-acesas", lit, Glow("JanelaAcesa", new Color(1f, 0.72f, 0.35f), 2.2f), false);
            Combined(root, "telhados", roof, Mat("Telhado", new Color(0.30f, 0.24f, 0.24f)));
        }

        static void BuildRunwayLights(Transform root)
        {
            var cube = CubeMesh();
            var white = new List<CombineInstance>();
            var green = new List<CombineInstance>();
            var red = new List<CombineInstance>();
            var size = new Vector3(0.45f, 0.45f, 0.45f);
            for (float z = -600f; z <= 600f; z += 40f)
                foreach (float x in new[] { -16.5f, 16.5f })
                    AddBox(white, cube, new Vector3(x, 0.3f, z), size);
            for (float x = -15f; x <= 15f; x += 3f)
            {
                AddBox(green, cube, new Vector3(x, 0.3f, -603f), size);
                AddBox(red, cube, new Vector3(x, 0.3f, 603f), size);
            }
            Combined(root, "luzes-borda", white, Glow("LuzBranca", new Color(1f, 0.86f, 0.6f), 5f), false);
            Combined(root, "luzes-inicio", green, Glow("LuzVerde", new Color(0.2f, 1f, 0.4f), 4f), false);
            Combined(root, "luzes-fim", red, Glow("LuzVermelha", new Color(1f, 0.15f, 0.1f), 4f), false);
        }
    }
}
