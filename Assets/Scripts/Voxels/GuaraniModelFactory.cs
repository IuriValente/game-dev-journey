using System.Collections.Generic;
using UnityEngine;

namespace Aviao.Voxels
{
    /// <summary>
    /// Monta o Guarani G-180 na cena: gera os voxels (GuaraniVoxelGenerator), faz uma malha por parte
    /// (com malha gulosa, bem leve) e poucos BoxColliders por parte.
    /// Devolve um PlaneParts com os MESMOS nomes que o resto do jogo usa:
    /// Fuselage, WingLeft, WingRight, Tail, Engine, GearFront, GearLeft, GearRight.
    /// A helice ("Propeller") e filha de Engine: se o motor se soltar, ela vai junto.
    /// A fabrica antiga (PlaneModelFactory) continua existindo, sem mudar.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public static class GuaraniModelFactory
    {
        public const string DisplayName = "Guarani G-180";

        // Limite de BoxColliders por parte (poucos, agrupados)
        static readonly Dictionary<string, int> MaxBoxes = new Dictionary<string, int>
        {
            { PlaneParts.Fuselage, 5 }, { PlaneParts.Tail, 5 }, { PlaneParts.Engine, 3 },
            { PlaneParts.WingLeft, 8 }, { PlaneParts.WingRight, 8 },
            { PlaneParts.GearFront, 2 }, { PlaneParts.GearLeft, 3 }, { PlaneParts.GearRight, 3 },
        };

        /// <summary>Constroi o aviao como filhos de parent (se for null, cria um objeto "Aviao").</summary>
        public static PlaneParts Build(Transform parent)
        {
            VoxelModel model = GuaraniVoxelGenerator.Generate();
            PlaneParts parts = Assemble(parent, model, DisplayName, GuaraniVoxelGenerator.VoxelSize,
                GuaraniVoxelGenerator.GroundOffsetM, GuaraniVoxelGenerator.HubPosition);
            AirbrakeVisual.AddWingSpoilers(parts, model, GuaraniVoxelGenerator.VoxelSize, 1.3f, 2.9f, -0.35f, 0.4f);
            PlaneDecals.AddPilotAndCode(parts, model, GuaraniVoxelGenerator.VoxelSize, "G-180", new Color32(245, 246, 248, 255));
            FlapVisual.Add(parts, model, GuaraniVoxelGenerator.VoxelSize, 0.6f, 2.3f, 0.42f);
            Park(parts, 60f, 120f); // parada, nenhuma das 3 pas fica em pe na frente da cabine
            return parts;
        }

        // Posicao em que a helice para (e ja nasce), para nao tapar a visao.
        static void Park(PlaneParts parts, float restDeg, float stepDeg)
        {
            if (!parts.Parts.TryGetValue(GuaraniVoxelGenerator.PropellerPart, out GameObject prop)) return;
            var spinner = prop.GetComponent<PropellerSpinner>();
            spinner.RestAngleDeg = restDeg;
            spinner.RestStepDeg = stepDeg;
            prop.transform.localRotation = Quaternion.Euler(0f, 0f, -restDeg);
        }

        public const string CarcaraName = "Carcará X-9";

        public static PlaneParts BuildCarcara(Transform parent)
        {
            VoxelModel model = CarcaraVoxelGenerator.Generate();
            PlaneParts parts = Assemble(parent, model, CarcaraName, CarcaraVoxelGenerator.VoxelSize,
                CarcaraVoxelGenerator.GroundOffsetM, CarcaraVoxelGenerator.HubPosition);
            Park(parts, 45f, 90f); // 4 pas: descansa em "X"
            AirbrakeVisual.AddVentral(parts, model, CarcaraVoxelGenerator.VoxelSize, 0.7f, 0.2f, 0.7f);
            PlaneDecals.AddPilotAndCode(parts, model, CarcaraVoxelGenerator.VoxelSize, "X-9", new Color32(245, 246, 248, 255));
            FlapVisual.Add(parts, model, CarcaraVoxelGenerator.VoxelSize, 0.6f, 2.3f, 0.4f);
            return parts;
        }

        /// <summary>Monta qualquer modelo com as mesmas partes (malha, colisores e helice).</summary>
        static PlaneParts Assemble(Transform parent, VoxelModel model, string displayName, float s, float groundOffset, Vector3 hub)
        {
            if (parent == null) parent = new GameObject("Aviao").transform;
            Texture2D palette = model.CreatePaletteTexture();
            Material mat = CreateMaterial(palette);

            // guarda no proprio aviao qual modelo esta montado (tamanho do voxel e altura das rodas)
            var info = parent.GetComponent<VoxelPlaneInfo>();
            if (info == null) info = parent.gameObject.AddComponent<VoxelPlaneInfo>();
            info.DisplayName = displayName;
            info.VoxelSizeM = s;
            info.GroundOffsetM = groundOffset;

            var result = new PlaneParts
            {
                Root = parent.gameObject,
                SharedMaterial = mat,
                VoxelSizeM = s,
                GroundOffsetM = groundOffset,
                DisplayName = displayName,
            };

            foreach (string name in PlaneParts.AllNames)
            {
                List<VoxelModel.Voxel> vox = model.GetPart(name);
                if (vox.Count == 0) continue;

                Vector3Int min = vox[0].Position, max = vox[0].Position;
                foreach (var v in vox) { min = Vector3Int.Min(min, v.Position); max = Vector3Int.Max(max, v.Position); }
                Vector3 center = ((Vector3)(min + max + Vector3Int.one)) * 0.5f * s;

                var go = new GameObject(name);
                go.transform.SetParent(parent, false);
                go.transform.localPosition = center;

                var mf = go.AddComponent<MeshFilter>();
                mf.sharedMesh = VoxelMeshBuilder.BuildGreedy(vox, s, palette, center);
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = mat;
                result.TriangleCount += (int)mf.sharedMesh.GetIndexCount(0) / 3;
                result.ColliderCount += AddColliders(go, vox, center, s, MaxBoxes[name]);
                result.Parts[name] = go;
            }

            AddPropeller(model, result, palette, mat, s, hub);
            return result;
        }

        static void AddPropeller(VoxelModel model, PlaneParts result, Texture2D palette, Material mat, float s, Vector3 hub)
        {
            List<VoxelModel.Voxel> vox = model.GetPart(GuaraniVoxelGenerator.PropellerPart);
            if (vox.Count == 0 || !result.Parts.TryGetValue(PlaneParts.Engine, out GameObject engine)) return;

            var go = new GameObject(GuaraniVoxelGenerator.PropellerPart);
            go.transform.SetParent(engine.transform, false);
            // o pivo e o centro do cubo da helice: assim ela gira no lugar certo
            go.transform.position = engine.transform.parent.TransformPoint(hub);
            go.AddComponent<MeshFilter>().sharedMesh =
                VoxelMeshBuilder.BuildGreedy(vox, s, palette, hub);
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            go.AddComponent<PropellerSpinner>();
            result.TriangleCount += (int)go.GetComponent<MeshFilter>().sharedMesh.GetIndexCount(0) / 3;
            result.Parts[GuaraniVoxelGenerator.PropellerPart] = go;
            result.Propeller = go;
        }

        /// <summary>Poucos BoxColliders por parte (veja VoxelColliderPlanner). Devolve quantos criou.</summary>
        static int AddColliders(GameObject go, List<VoxelModel.Voxel> vox, Vector3 center, float s, int maxBoxes)
        {
            var pos = new List<Vector3Int>(vox.Count);
            foreach (var v in vox) pos.Add(v.Position);
            List<VoxelColliderPlanner.Box> boxes = VoxelColliderPlanner.Plan(pos, maxBoxes);
            foreach (var b in boxes)
            {
                Vector3 lo = ((Vector3)b.Lo) * s;
                Vector3 hi = ((Vector3)(b.Hi + Vector3Int.one)) * s;
                Vector3 size = hi - lo;
                var col = go.AddComponent<BoxCollider>();
                col.center = (lo + hi) * 0.5f - center;
                col.size = new Vector3(Mathf.Max(size.x, 0.12f), Mathf.Max(size.y, 0.12f), Mathf.Max(size.z, 0.12f));
            }
            return boxes.Count;
        }

        static Material CreateMaterial(Texture2D palette)
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            var m = new Material(sh) { name = "GuaraniVoxelMaterial" };
            if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", palette);
            if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", palette);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", Color.white);
            if (m.HasProperty("_Color")) m.SetColor("_Color", Color.white);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.2f);
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", 0.2f);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0f);
            return m;
        }
    }
}
