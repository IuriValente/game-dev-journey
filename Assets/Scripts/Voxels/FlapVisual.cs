using System.Collections.Generic;
using UnityEngine;
using Aviao.Flight;

namespace Aviao.Voxels
{
    /// <summary>
    /// Chapa do flap na borda de tras de cada asa: desce e recua junto com o flap (so le o aviao, nao muda
    /// a fisica). E filha da asa: se a asa quebrar, vai junto. Nao tem colisor.
    /// </summary>
    public class FlapVisual : MonoBehaviour
    {
        const float Thickness = 0.04f;

        float _travel; // quanto a chapa recua quando toda baixada (m)
        AircraftController _aircraft;

        void Awake() { _aircraft = GetComponentInParent<AircraftController>(); }

        void Update()
        {
            if (_aircraft == null || !transform.IsChildOf(_aircraft.transform)) return;
            transform.localRotation = Quaternion.Euler(-_aircraft.FlapAngleDeg, 0f, 0f); // borda de tras desce
            transform.localPosition = new Vector3(0f, 0f, -_travel * _aircraft.FlapPosition);
        }

        /// <summary>Flaps de x0 a x1 (m, a partir do meio do aviao), com a largura (corda) dada.</summary>
        public static void Add(PlaneParts plane, VoxelModel model, float s, float x0, float x1, float chord)
        {
            foreach (string part in new[] { PlaneParts.WingRight, PlaneParts.WingLeft })
            {
                if (!plane.Parts.TryGetValue(part, out GameObject wing)) continue;
                float side = part == PlaneParts.WingRight ? 1f : -1f;
                List<VoxelModel.Voxel> vox = model.GetPart(part);
                if (!TrailingEdge(vox, s, side * (x0 + s * 0.5f), out float y0, out float z0)) continue;
                if (!TrailingEdge(vox, s, side * (x1 - s * 0.5f), out float y1, out float z1)) continue;

                float roll = Mathf.Atan2(y1 - y0, x1 - x0) * Mathf.Rad2Deg * side; // diedro
                float yaw = -Mathf.Atan2(z1 - z0, x1 - x0) * Mathf.Rad2Deg * side; // borda inclinada
                Transform root = plane.Root.transform;

                var mount = new GameObject("Flap");
                mount.transform.SetParent(wing.transform, false);
                // recolhido, a chapa fica encostada por baixo do fim da asa
                mount.transform.position = root.TransformPoint(new Vector3(side * (x0 + x1) * 0.5f,
                    (y0 + y1) * 0.5f - Thickness * 0.6f, (z0 + z1) * 0.5f + chord));
                mount.transform.rotation = root.rotation * Quaternion.Euler(0f, yaw, roll);

                var hinge = new GameObject("Dobradica");
                hinge.transform.SetParent(mount.transform, false);
                hinge.AddComponent<FlapVisual>()._travel = chord * 0.35f;

                var plate = GameObject.CreatePrimitive(PrimitiveType.Cube);
                plate.name = "Chapa";
                DestroyImmediate(plate.GetComponent<Collider>());
                plate.transform.SetParent(hinge.transform, false);
                plate.transform.localPosition = new Vector3(0f, 0f, -chord * 0.5f);
                plate.transform.localScale = new Vector3(x1 - x0, Thickness, chord);
                Shader sh = Shader.Find("Universal Render Pipeline/Lit");
                if (sh == null) sh = Shader.Find("Standard");
                plate.GetComponent<MeshRenderer>().sharedMaterial =
                    new Material(sh) { name = "FlapMaterial", color = new Color32(196, 200, 206, 255) };
            }
        }

        // Ponto mais atras da asa naquela coluna, e a altura de baixo dele.
        static bool TrailingEdge(List<VoxelModel.Voxel> vox, float s, float x, out float y, out float z)
        {
            int ix = Mathf.FloorToInt(x / s), zi = int.MaxValue, yi = int.MaxValue;
            foreach (var v in vox)
            {
                Vector3Int p = v.Position;
                if (p.x != ix) continue;
                if (p.z < zi) { zi = p.z; yi = p.y; }
                else if (p.z == zi) yi = Mathf.Min(yi, p.y);
            }
            y = yi == int.MaxValue ? 0f : yi * s;
            z = zi == int.MaxValue ? 0f : zi * s;
            return zi != int.MaxValue;
        }
    }
}
