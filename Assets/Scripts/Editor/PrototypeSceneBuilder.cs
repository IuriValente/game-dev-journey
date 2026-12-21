using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Aviao.Damage;
using Aviao.Flight;
using Aviao.Gameplay;
using Aviao.Input;
using Aviao.UI;
using Aviao.Voxels;

namespace Aviao.Editor
{
    /// <summary>Monta o URP, a cena do protótipo e as Build Settings. Menu: Aviao/Montar cena do protótipo.</summary>
    public static class PrototypeSceneBuilder
    {
        const string ScenePath = "Assets/Scenes/Prototipo.unity";
        const string SettingsDir = "Assets/Settings";
        const string MaterialsDir = "Assets/Materials";

        [MenuItem("Aviao/Montar cena do protótipo")]
        public static void BuildFromMenu() { Build(); }

        // Uso: Unity -batchmode -quit -projectPath <pasta> -executeMethod Aviao.Editor.PrototypeSceneBuilder.BuildFromCommandLine
        public static void BuildFromCommandLine()
        {
            Build();
            AssetDatabase.SaveAssets();
        }

        static void Build()
        {
            EnsureFolder("Assets/Scenes");
            EnsureFolder(SettingsDir);
            EnsureFolder(MaterialsDir);

            SetupRenderPipeline();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateSun();
            CreateSky();
            CreateVolume();
            CreateGround();
            CreateRunway();
            CreateBuildings();
            var plane = CreateAircraft();
            CreateCamera(plane.transform);

            var hud = new GameObject("HUD");
            hud.AddComponent<Hud>();

            VisualUpgrade.ApplyToOpenScene(); // visual de fim de tarde e menu de aviao

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("[Aviao] Cena do protótipo montada em " + ScenePath);
        }

        // ---------- URP ----------
        static void SetupRenderPipeline()
        {
            var urp = GraphicsSettings.defaultRenderPipeline as UniversalRenderPipelineAsset;
            if (urp == null)
            {
                const string rendererPath = SettingsDir + "/PrototipoRenderer.asset";
                const string assetPath = SettingsDir + "/PrototipoURP.asset";
                var rd = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
                if (rd == null)
                {
                    rd = ScriptableObject.CreateInstance<UniversalRendererData>();
                    AssetDatabase.CreateAsset(rd, rendererPath);
                }
                urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(assetPath);
                if (urp == null)
                {
                    urp = UniversalRenderPipelineAsset.Create(rd);
                    AssetDatabase.CreateAsset(urp, assetPath);
                }
            }

            urp.msaaSampleCount = 4;
            urp.shadowDistance = 400f;
            var so = new SerializedObject(urp);
            var p = so.FindProperty("m_MainLightShadowsSupported");
            if (p != null) p.boolValue = true;
            p = so.FindProperty("m_SoftShadowsSupported");
            if (p != null) p.boolValue = true;
            p = so.FindProperty("m_SupportsHDR");
            if (p != null) p.boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(urp);

            GraphicsSettings.defaultRenderPipeline = urp;
            int current = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = urp;
            }
            QualitySettings.SetQualityLevel(current, false);
            AssetDatabase.SaveAssets();
        }

        // ---------- Cena ----------
        static void CreateSun()
        {
            var go = new GameObject("Sol");
            go.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            var l = go.AddComponent<Light>();
            l.type = LightType.Directional;
            l.intensity = 1.2f;
            l.color = new Color(1f, 0.96f, 0.88f);
            l.shadows = LightShadows.Soft;
            RenderSettings.sun = l;
        }

        static void CreateSky()
        {
            var sh = Shader.Find("Skybox/Procedural");
            if (sh != null)
            {
                var path = MaterialsDir + "/Ceu.mat";
                var m = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, path); }
                RenderSettings.skybox = m;
            }
            RenderSettings.ambientMode = AmbientMode.Skybox;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.0002f;
            RenderSettings.fogColor = new Color(0.72f, 0.80f, 0.90f);
        }

        static void CreateVolume()
        {
            const string path = SettingsDir + "/PrototipoVolume.asset";
            AssetDatabase.DeleteAsset(path);
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);

            var tone = profile.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.ACES);
            AssetDatabase.AddObjectToAsset(tone, profile);

            var bloom = profile.Add<Bloom>(true);
            bloom.intensity.Override(0.25f);
            bloom.threshold.Override(1.0f);
            AssetDatabase.AddObjectToAsset(bloom, profile);

            var ca = profile.Add<ColorAdjustments>(true);
            ca.postExposure.Override(0.1f);
            ca.contrast.Override(8f);
            ca.saturation.Override(10f);
            AssetDatabase.AddObjectToAsset(ca, profile);

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();

            var go = new GameObject("Volume Global");
            var vol = go.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = profile;
        }

        static Material Mat(string name, Color c)
        {
            var path = MaterialsDir + "/" + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(m, path);
            }
            m.SetColor("_BaseColor", c);
            m.SetFloat("_Smoothness", 0.1f);
            EditorUtility.SetDirty(m);
            return m;
        }

        static GameObject Box(string name, Vector3 pos, Vector3 size, Material mat, bool collider = true, Transform parent = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = size;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            if (!collider) Object.DestroyImmediate(go.GetComponent<Collider>());
            go.isStatic = true;
            return go;
        }

        static void CreateGround()
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Plane);
            g.name = "Chao";
            g.transform.localScale = new Vector3(800f, 1f, 800f); // 8 km x 8 km
            g.GetComponent<MeshRenderer>().sharedMaterial = Mat("Grama", new Color(0.22f, 0.45f, 0.18f));
            g.isStatic = true;
        }

        static void CreateRunway()
        {
            var root = new GameObject("Pista").transform;
            var asphalt = Mat("Asfalto", new Color(0.13f, 0.13f, 0.14f));
            var white = Mat("FaixaBranca", new Color(0.95f, 0.95f, 0.95f));
            // topo da pista em y = 0.1
            Box("Asfalto", new Vector3(0, 0, 0), new Vector3(30f, 0.2f, 1200f), asphalt, true, root);
            // linha central tracejada
            for (float z = -560f; z <= 560f; z += 40f)
                Box("Faixa", new Vector3(0, 0.105f, z), new Vector3(0.6f, 0.02f, 20f), white, false, root);
            // cabeceiras (faixas de limiar)
            foreach (float z in new[] { -590f, 590f })
                for (int i = -5; i <= 5; i++)
                {
                    if (i == 0) continue;
                    Box("Cabeceira", new Vector3(i * 2.4f, 0.105f, z), new Vector3(1.2f, 0.02f, 18f), white, false, root);
                }
            // linhas laterais
            foreach (float x in new[] { -14.2f, 14.2f })
                Box("LinhaLateral", new Vector3(x, 0.105f, 0), new Vector3(0.4f, 0.02f, 1180f), white, false, root);
        }

        static void CreateBuildings()
        {
            var root = new GameObject("Predios").transform;
            var concrete = Mat("Concreto", new Color(0.55f, 0.55f, 0.58f));
            var brick = Mat("Tijolo", new Color(0.6f, 0.35f, 0.28f));
            (float x, float z, float w, float h, float d, bool b)[] list =
            {
                (-120f, -300f, 40f, 12f, 60f, false), (-160f, 100f, 60f, 20f, 40f, true),
                (140f, -100f, 30f, 10f, 30f, true), (180f, 350f, 50f, 25f, 50f, false),
                (-250f, 450f, 40f, 35f, 40f, false), (300f, -450f, 70f, 15f, 40f, true),
                (60f, 900f, 30f, 18f, 30f, false), (-40f, 750f, 25f, 12f, 25f, true),
                (0f, -1500f, 20f, 30f, 20f, false), (-80f, -1000f, 35f, 15f, 35f, true),
            };
            int i = 0;
            foreach (var t in list)
                Box("Predio" + (++i), new Vector3(t.x, t.h / 2f, t.z), new Vector3(t.w, t.h, t.d), t.b ? brick : concrete, true, root);
        }

        static GameObject CreateAircraft()
        {
            var root = new GameObject("Aviao");
            root.transform.position = new Vector3(0f, 250f, -2600f);
            root.transform.rotation = Quaternion.identity;

            var rb = root.AddComponent<Rigidbody>();
            rb.mass = 1100f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            GuaraniModelFactory.Build(root.transform); // Guarani G-180 (voxel 0,08 m). O modelo antigo: PlaneModelFactory.Build

            root.AddComponent<FlightInput>();
            root.AddComponent<AircraftController>();
            root.AddComponent<DamageSystem>();
            root.AddComponent<MissionManager>();
            // O MissionManager chama SetInitialState(new Vector3(0,250,-2600), Quaternion.identity, 140f, 0.4f) no Start.
            return root;
        }

        static void CreateCamera(Transform target)
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            var cam = go.AddComponent<UnityEngine.Camera>();
            cam.farClipPlane = 8000f;
            cam.nearClipPlane = 0.3f;
            cam.clearFlags = CameraClearFlags.Skybox;
            go.AddComponent<AudioListener>();
            var data = go.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.None;
            var chase = go.AddComponent<Aviao.Camera.ChaseCamera>();
            chase.Target = target;
            go.transform.position = target.position + new Vector3(0f, 4.5f, -14f);
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = Path.GetDirectoryName(path).Replace('\\', '/');
            var name = Path.GetFileName(path);
            if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, name);
        }
    }
}
