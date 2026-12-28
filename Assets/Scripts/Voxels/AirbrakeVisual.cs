using System.Collections.Generic;
using UnityEngine;
using Aviao.Flight;

namespace Aviao.Voxels
{
    /// <summary>
    /// Chapa do freio aereo que abre e fecha junto com o freio (so le o aviao, nao muda a fisica).
    /// E filha da parte onde esta presa: se a asa quebrar, a chapa vai junto. Nao tem colisor.
    /// </summary>
    public class AirbrakeVisual : MonoBehaviour
    {
        public float OpenAngle = 60f;   // graus em torno do eixo X (positivo sobe a borda de tras)

        AircraftController _aircraft;

        void Awake() { _aircraft = GetComponentInParent<AircraftController>(); }

        void Update()
        {
            if (_aircraft == null || !transform.IsChildOf(_aircraft.transform)) return;
            transform.localRotation = Quaternion.Euler(OpenAngle * _aircraft.AirbrakePosition, 0f, 0f);
        }

        static readonly Color32 PanelColor = new Color32(214, 52, 36, 255);
        const float Thickness = 0.035f;

        /// <summary>Uma chapa em cima de cada asa, de x0 a x1 (m), presa na frente em zHinge.</summary>
        public static void AddWingSpoilers(PlaneParts plane, VoxelModel model, float s,
                                           float x0, float x1, float zHinge, float chord, Color32? color = null)
        {
            foreach (string part in new[] { PlaneParts.WingRight, PlaneParts.WingLeft })
            {
                if (!plane.Parts.TryGetValue(part, out GameObject wing)) continue;
                float side = part == PlaneParts.WingRight ? 1f : -1f;
                List<VoxelModel.Voxel> vox = model.GetPart(part);
                // altura do topo da asa nas duas pontas da chapa (acompanha o diedro)
                float y0 = Surface(vox, s, side * (x0 + s * 0.5f), zHinge - chord, zHinge, true);
                float y1 = Surface(vox, s, side * (x1 - s * 0.5f), zHinge - chord, zHinge, true);
                float roll = Mathf.Atan2(y1 - y0, x1 - x0) * Mathf.Rad2Deg * side;
                var pos = new Vector3(side * (x0 + x1) * 0.5f, (y0 + y1) * 0.5f + Thickness, zHinge);
                Panel(wing, plane.Root.transform, pos, roll, x1 - x0, chord, 60f, color ?? PanelColor);
            }
        }

        /// <summary>Uma chapa na barriga (avioes com freio ventral), que abre para baixo.</summary>
        public static void AddVentral(PlaneParts plane, VoxelModel model, float s, float width, float zHinge, float chord)
        {
            if (!plane.Parts.TryGetValue(PlaneParts.Fuselage, out GameObject body)) return;
            var vox = new List<VoxelModel.Voxel>(model.GetPart(PlaneParts.Fuselage));
            vox.AddRange(model.GetPart(PlaneParts.WingRight));
            float y = Surface(vox, s, s * 0.5f, zHinge - chord, zHinge, false);
            Panel(body, plane.Root.transform, new Vector3(0f, y - Thickness, zHinge), 0f, width, chord, -55f, PanelColor);
        }

        /// <summary>Topo (ou fundo) dos voxels na coluna x, entre zMin e zMax.</summary>
        static float Surface(List<VoxelModel.Voxel> vox, float s, float x, float zMin, float zMax, bool top)
        {
            int ix = Mathf.FloorToInt(x / s), z0 = Mathf.FloorToInt(zMin / s), z1 = Mathf.FloorToInt(zMax / s);
            bool found = false;
            int best = 0;
            foreach (var v in vox)
            {
                Vector3Int p = v.Position;
                if (p.x != ix || p.z < z0 || p.z > z1) continue;
                if (!found || (top ? p.y > best : p.y < best)) best = p.y;
                found = true;
            }
            return found ? (top ? best + 1 : best) * s : 0f;
        }

        static void Panel(GameObject part, Transform root, Vector3 posInPlane, float roll,
                          float width, float chord, float openAngle, Color32 color)
        {
            var mount = new GameObject("FreioAereo");
            mount.transform.SetParent(part.transform, false);
            mount.transform.position = root.TransformPoint(posInPlane);
            mount.transform.rotation = root.rotation * Quaternion.Euler(0f, 0f, roll);

            var hinge = new GameObject("Dobradica");
            hinge.transform.SetParent(mount.transform, false);

            var plate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            plate.name = "Chapa";
            DestroyImmediate(plate.GetComponent<Collider>());
            plate.transform.SetParent(hinge.transform, false);
            plate.transform.localPosition = new Vector3(0f, 0f, -chord * 0.5f);
            plate.transform.localScale = new Vector3(width, Thickness, chord);
            Shader sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            var mat = new Material(sh) { name = "FreioAereoMaterial", color = color };
            plate.GetComponent<MeshRenderer>().sharedMaterial = mat;

            hinge.AddComponent<AirbrakeVisual>().OpenAngle = openAngle;
        }
    }
}
