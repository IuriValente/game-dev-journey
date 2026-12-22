using System;
using System.IO;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Aviao.Editor
{
    /// <summary>
    /// Tira fotos da cena do prototipo para comparar o visual, sem apertar Play e sem salvar a cena.
    /// Uso: Unity -batchmode -quit -projectPath PASTA -executeMethod Aviao.Editor.VisualCapture.Run -fotos PASTA_DE_SAIDA
    /// </summary>
    public static class VisualCapture
    {
        public static void Run()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-fotos");
            string dir = i >= 0 && i + 1 < args.Length ? args[i + 1] : "Temp/fotos";
            Directory.CreateDirectory(dir);

            EditorSceneManager.OpenScene("Assets/Scenes/Prototipo.unity");
            var cam = UnityEngine.Camera.main;
            var plane = GameObject.Find("Aviao").transform;
            Vector3 home = plane.position;
            var argv = System.Environment.GetCommandLineArgs();
            int ai = System.Array.IndexOf(argv, "-aviao");
            new GameObject("Extras").AddComponent<Aviao.Gameplay.SceneryExtras>().Build(null); // em edicao o Awake nao roda
            Aviao.UI.PlaneSelector.Mount(plane, ai >= 0 ? int.Parse(argv[ai + 1]) : 0); // fotos com o Guarani (a cena nao e salva)

            // 1) atras do aviao no ar, como o jogo comeca
            Shot(cam, home + new Vector3(0f, 4.5f, -14f), home + new Vector3(0f, 0.5f, 20f), dir + "/1-voo.png");
            // 2) aproximacao da pista
            plane.position = new Vector3(0f, 35f, -760f);
            Shot(cam, plane.position + new Vector3(3f, 4.5f, -15f), new Vector3(0f, 8f, -450f), dir + "/2-aproximacao.png");
            // 3) perto do chao, de lado
            plane.position = new Vector3(0f, 1.3f, -200f);
            Shot(cam, new Vector3(16f, 4f, -214f), new Vector3(-4f, 2f, -185f), dir + "/3-solo.png");
            // 4) vista do alto, para o cenario
            plane.position = home;
            Shot(cam, new Vector3(-260f, 110f, -520f), new Vector3(40f, 0f, -60f), dir + "/4-alto.png");
            // 5) visao de dentro da cabine, em voo
            plane.position = new Vector3(0f, 90f, -1100f);
            Aviao.Cockpit.CabinDecor.PreviewAll = true;
            var cockpit = Aviao.Cockpit.CockpitBuilder.Build(plane);
            foreach (var n in new[] { "Fuselage", "Engine" })
                plane.Find(n).GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.ShadowsOnly;
            var eye = cockpit.transform.Find(Aviao.Cockpit.CockpitBuilder.EyeName);
            Aviao.Cockpit.CockpitNose.Build(plane, eye);
            cam.fieldOfView = 70f;
            cam.nearClipPlane = 0.05f;
            Shot(cam, eye.position, eye.position + eye.forward * 10f, dir + "/5-cabine.png");
        }

        static void Shot(UnityEngine.Camera cam, Vector3 pos, Vector3 lookAt, string path)
        {
            cam.transform.position = pos;
            cam.transform.LookAt(lookAt);

            var rt = new RenderTexture(1600, 900, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var request = new UniversalRenderPipeline.SingleCameraRequest { destination = rt };
            // duas vezes: a primeira carrega os shaders
            RenderPipeline.SubmitRenderRequest(cam, request);
            RenderPipeline.SubmitRenderRequest(cam, request);

            RenderTexture.active = rt;
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            tex.Apply();
            RenderTexture.active = null;
            File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
            rt.Release();
        }
    }
}
