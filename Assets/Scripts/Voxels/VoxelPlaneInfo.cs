using UnityEngine;

namespace Aviao.Voxels
{
    /// <summary>
    /// Fica no objeto "Aviao" e guarda os numeros do MODELO em voxel que esta montado nele:
    /// tamanho do voxel e altura da parte de baixo das rodas. Assim qualquer script (pouso, camera, missao)
    /// pode perguntar "a que altura estao as rodas deste aviao?" em vez de usar um numero fixo.
    /// Para por o aviao no chao em y = h: transform.position.y = h - GroundOffsetM.
    /// </summary>
    public class VoxelPlaneInfo : MonoBehaviour
    {
        public string DisplayName = "Monomotor do prototipo";
        [Tooltip("Tamanho do voxel (m) deste aviao")]
        public float VoxelSizeM = 0.12f;
        [Tooltip("Altura (m, relativa ao Aviao) da parte de baixo das rodas; negativa")]
        public float GroundOffsetM = PlaneParts.GroundOffset;
    }
}
