using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Aviao.Flight;
using Aviao.Voxels;

namespace Aviao.Editor
{
    /// <summary>
    /// Ferramentas de editor do Guarani G-180.
    /// "Aviao/Trocar aviao para Guarani" refaz SO o modelo (as partes em voxel) do aviao da cena aberta.
    /// O objeto "Aviao" fica como esta: AircraftController, DamageSystem, FlightInput, MissionManager,
    /// Rigidbody, posicao e a camera (ChaseCamera.Target) continuam ligados.
    /// Da para desfazer com Ctrl+Z. Depois de trocar, salve a cena (Ctrl+S).
    /// </summary>
    public static class GuaraniSceneTools
    {
        [MenuItem("Aviao/Trocar aviao para Guarani")]
        public static void SwapToGuarani()
        {
            if (Application.isPlaying)
            {
                EditorUtility.DisplayDialog("Trocar aviao", "Saia do modo Play (botao Play) antes de trocar o aviao.", "OK");
                return;
            }

            var aircraft = Object.FindAnyObjectByType<AircraftController>();
            if (aircraft == null)
            {
                EditorUtility.DisplayDialog("Trocar aviao",
                    "Nao achei o aviao na cena aberta. Abra a cena Assets/Scenes/Prototipo.unity (ou use Aviao > Montar cena do prototipo).", "OK");
                return;
            }

            Transform root = aircraft.transform;
            Undo.IncrementCurrentGroup();
            Undo.SetCurrentGroupName("Trocar aviao para Guarani");
            int group = Undo.GetCurrentGroup();

            // 1) apaga as partes do modelo antigo (e o Guarani anterior, se voce rodar duas vezes)
            var old = new List<GameObject>();
            foreach (Transform child in root)
                foreach (string n in PlaneParts.AllNames)
                    if (child.name == n) { old.Add(child.gameObject); break; }
            foreach (GameObject go in old) Undo.DestroyObjectImmediate(go);

            // guarda (com Ctrl+Z) os dados do modelo no proprio aviao
            var info = root.GetComponent<VoxelPlaneInfo>();
            if (info == null) info = Undo.AddComponent<VoxelPlaneInfo>(root.gameObject);
            else Undo.RecordObject(info, "Dados do modelo");

            // 2) cria o Guarani como filhos do mesmo objeto "Aviao"
            PlaneParts parts = GuaraniModelFactory.Build(root);
            foreach (GameObject go in parts.Parts.Values)
                if (go.transform.parent == root) Undo.RegisterCreatedObjectUndo(go, "Criar parte do Guarani");

            Undo.CollapseUndoOperations(group);
            EditorSceneManager.MarkSceneDirty(root.gameObject.scene);
            Selection.activeGameObject = root.gameObject;
            Debug.Log("[Aviao] Guarani G-180 montado em '" + root.name + "': " + parts.TriangleCount + " triangulos, "
                      + parts.ColliderCount + " BoxColliders. Salve a cena (Ctrl+S). Rodas a " + parts.GroundOffsetM.ToString("0.00") + " m da origem.");
        }
    }
}
