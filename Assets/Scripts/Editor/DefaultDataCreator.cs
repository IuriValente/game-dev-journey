using UnityEditor;
using UnityEngine;
using Aviao.Data;

namespace Aviao.EditorTools
{
    /// <summary>
    /// Menu "Aviao/Criar dados padrao": cria os arquivos de dados em Assets/Data com os valores
    /// do protótipo. Nao sobrescreve arquivos que ja existem (seus ajustes ficam salvos).
    /// </summary>
    public static class DefaultDataCreator
    {
        const string Folder = "Assets/Data";

        [MenuItem("Aviao/Criar dados padrao")]
        public static void CreateDefaults()
        {
            if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets", "Data");

            var aircraft = LoadOrCreate<AircraftDefinition>("Aviao", AircraftDefinition.CreateDefault);
            LoadOrCreate<ScoringConfig>("Pontuacao", ScoringConfig.CreateDefault);
            LoadOrCreate<MissionDefinition>("Missao_FalhaMotor", () =>
            {
                var m = MissionDefinition.CreateDefault();
                m.aircraft = aircraft;
                return m;
            });

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Aviao] Dados padrao conferidos em " + Folder + ". Ligue-os no Inspector (veja docs/dados.md).");
        }

        static T LoadOrCreate<T>(string name, System.Func<T> factory) where T : ScriptableObject
        {
            string path = Folder + "/" + name + ".asset";
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;
            T created = factory();
            created.hideFlags = HideFlags.None; // o padrao vem como DontSave; o asset precisa ser salvo
            AssetDatabase.CreateAsset(created, path);
            return created;
        }
    }
}
