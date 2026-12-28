using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using Aviao.Data;
using Aviao.Flight;
using Aviao.Save;

namespace Aviao.Gameplay
{
    /// <summary>
    /// Qual fase esta sendo jogada e o que ela muda na cena (pista, area alternativa, vento).
    /// A escolha fica em memoria e sobrevive ao recarregar a cena, entao R repete a mesma fase.
    /// Sem fase escolhida = voo livre, como era antes.
    /// </summary>
    public static class FaseDirector
    {
        public const string PrefWind = "aviao.opc.vento", PrefTurbulence = "aviao.opc.turbulencia";
        const float SceneRunwayLength = 1200f; // comprimento da pista montada na cena

        static FaseConfig[] _all;

        /// <summary>Indice da fase em jogo (0 = primeira); -1 = voo livre.</summary>
        public static int Index { get; private set; } = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetSession() { Index = -1; _all = null; }

        /// <summary>Todas as fases, em ordem.</summary>
        public static FaseConfig[] All
        {
            get
            {
                if (_all == null)
                {
                    _all = Resources.LoadAll<FaseConfig>("Fases");
                    Array.Sort(_all, (a, b) => a.order.CompareTo(b.order));
                }
                return _all;
            }
        }

        public static FaseConfig Current { get { return Index >= 0 && Index < All.Length ? All[Index] : null; } }

        public static string[] Ids { get { return Array.ConvertAll(All, f => f.id); } }

        /// <summary>Le o progresso salvo (mesmo arquivo do MissionManager).</summary>
        public static SaveService OpenSave()
        {
            var save = new SaveService(new DiskFileStore(), Path.Combine(Application.persistentDataPath, "save.json"));
            save.Load();
            return save;
        }

        public static void Play(int index)
        {
            Index = Mathf.Clamp(index, 0, All.Length - 1);
            Reload();
        }

        public static void SetFreeFlight() { Index = -1; }

        static void Reload()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        /// <summary>
        /// Vento das opcoes do jogador. Numa fase, a fase decide a forca (zero = sem vento) e o jogador
        /// ainda pode desligar; no voo livre valem as opcoes (moderado ou forte).
        /// </summary>
        public static void ApplyWind(WindSettings wind)
        {
            if (wind == null) return;
            int level = Mathf.Clamp(PlayerPrefs.GetInt(PrefWind, 1), 0, 2);
            var fase = Current;
            float ms = fase != null ? fase.windMs : (level == 2 ? 7f : 3.5f);
            wind.enabled = level > 0 && ms > 0f;
            // m/s a 6 m do chao (no alto venta mais): 3,5 = brisa de ~13 km/h, 7 = ~25 km/h
            wind.speedAt6mMs = ms;
            wind.turbulenceScale = PlayerPrefs.GetInt(PrefTurbulence, 1); // 0 = ar liso, 1 = normal, 2 = forte
        }

        /// <summary>Ajusta a pista da cena e desenha a area alternativa. Chamado uma vez por voo.</summary>
        public static void ApplyScene(FaseConfig fase)
        {
            if (fase == null) return;
            float scale = fase.runwayLength / SceneRunwayLength;
            var runway = GameObject.Find("Pista");
            if (runway != null) Stretch(runway.transform, scale, fase.runwayCenterZ);
            var visual = GameObject.Find("Cenario Visual");
            if (visual != null)
                foreach (Transform child in visual.transform)
                    if (child.name.StartsWith("luzes-", StringComparison.Ordinal)) Stretch(child, scale, fase.runwayCenterZ);
            if (fase.hasAlternate) BuildAlternate(fase, runway);
        }

        static void Stretch(Transform t, float scale, float centerZ)
        {
            t.localScale = Vector3.Scale(t.localScale, new Vector3(1f, 1f, scale));
            t.position += new Vector3(0f, 0f, centerZ);
        }

        // Faixa de terra batida com balizas laranja (sem colisor: o aviao rola no chao de sempre).
        static void BuildAlternate(FaseConfig fase, GameObject runway)
        {
            var like = runway != null ? runway.GetComponentInChildren<MeshRenderer>() : null;
            if (like == null) return;
            var root = new GameObject("Area alternativa").transform;
            var dirt = new Material(like.sharedMaterial);
            dirt.SetColor("_BaseColor", new Color(0.52f, 0.38f, 0.22f));
            var orange = new Material(like.sharedMaterial);
            orange.SetColor("_BaseColor", new Color(0.95f, 0.45f, 0.10f));

            float x = fase.alternateCenterX, z = fase.alternateCenterZ;
            float half = fase.alternateHalfWidth, len = fase.alternateLength;
            Box(root, dirt, new Vector3(x, 0.02f, z), new Vector3(half * 2f, 0.04f, len));
            for (float d = -len / 2f; d <= len / 2f + 0.1f; d += 50f)
                foreach (float side in new[] { -half, half })
                    Box(root, orange, new Vector3(x + side, 0.4f, z + d), new Vector3(0.8f, 0.8f, 0.8f));
        }

        static void Box(Transform parent, Material material, Vector3 position, Vector3 size)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            go.transform.localScale = size;
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
        }
    }
}
