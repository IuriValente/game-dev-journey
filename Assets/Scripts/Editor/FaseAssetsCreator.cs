using UnityEditor;
using UnityEngine;
using Aviao.Data;

namespace Aviao.EditorTools
{
    /// <summary>
    /// Cria os arquivos das 5 fases iniciais (menu "Aviao/Criar fases"). So cria o que falta:
    /// ajustes feitos no Inspector nunca sao sobrescritos.
    /// </summary>
    public static class FaseAssetsCreator
    {
        const string Folder = "Assets/Resources/Fases";

        [MenuItem("Aviao/Criar fases")]
        public static void CreateAll()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Resources")) AssetDatabase.CreateFolder("Assets", "Resources");
            if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/Resources", "Fases");

            Create(1, "Primeiro planeio", "O motor vai falhar. Plane até a pista longa e pouse suave.",
                f => { f.passScore = 5000; f.failureSeconds = 10f; });
            Create(2, "Mais longe", "Você começa mais baixo. Guarde altura e não desperdice planeio.",
                f => { f.startAltitude = 220f; f.failureSeconds = 12f; f.passScore = 6000; });
            Create(3, "Pista curta", "Pista curta e um pouco de vento. Há uma faixa de terra ao lado.",
                f =>
                {
                    f.failureSeconds = 8f; f.runwayLength = 700f; f.windMs = 3.5f; f.passScore = 6000;
                    f.hasAlternate = true;
                });
            Create(4, "Vento e campo", "Outro avião, pista curta e vento. Decida cedo onde pousar.",
                f =>
                {
                    f.aircraftModel = AircraftCatalog.Guarani; f.startAltitude = 300f; f.startSpeedKmh = 150f;
                    f.failureSeconds = 8f; f.runwayLength = 700f; f.windMs = 3.5f; f.passScore = 7000;
                    f.hasAlternate = true;
                });
            Create(5, "Alta velocidade", "Turboélice rápido e pesado. Controle a velocidade até o toque.",
                f =>
                {
                    f.aircraftModel = AircraftCatalog.Carcara; f.startAltitude = 350f; f.startZ = -3100f; // as montanhas comecam a ~3.250 m
                    f.startSpeedKmh = 280f; f.failureSeconds = 8f; f.windMs = 3.5f; f.passScore = 7000;
                });
            AssetDatabase.SaveAssets();
        }

        static void Create(int order, string name, string description, System.Action<FaseConfig> setup)
        {
            string path = Folder + "/Fase0" + order + ".asset";
            if (AssetDatabase.LoadAssetAtPath<FaseConfig>(path) != null) return;
            var fase = ScriptableObject.CreateInstance<FaseConfig>();
            fase.order = order;
            fase.id = "fase-" + order;
            fase.displayName = name;
            fase.description = description;
            setup(fase);
            AssetDatabase.CreateAsset(fase, path);
        }
    }
}
