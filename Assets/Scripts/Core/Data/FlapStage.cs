using System;
using UnityEngine;

namespace Aviao.Data
{
    /// <summary>
    /// Um estagio de flap (uma posicao da alavanca, sem contar "recolhido"). C# puro.
    /// Os valores sao em relacao ao aviao limpo; a origem de cada numero esta em docs/fisica-voo.md, secao 8.
    /// </summary>
    [Serializable]
    public struct FlapStage
    {
        [Tooltip("Angulo do flap (graus). Cada estagio maior que o anterior.")]
        public float angleDeg;
        [Tooltip("CL maximo do aviao com este flap. Maior = estola mais devagar.")]
        public float maxLiftCoefficient;
        [Tooltip("Arrasto parasita extra com este flap (sem freio aereo).")]
        public float dragIncrement;
        [Tooltip("Quantos graus antes a asa estola com este flap (o flap da sustentacao, mas adianta o angulo de estol).")]
        public float stallAngleDropDeg;
        [Tooltip("Mudanca do angulo com o manche solto (graus, negativo = nariz mais baixo).")]
        public float trimShiftDeg;
        [Tooltip("Velocidade maxima com este flap (km/h). 0 = sem limite.")]
        public float maxSpeedKmh;

        public FlapStage(float angleDeg, float maxLiftCoefficient, float dragIncrement, float stallAngleDropDeg, float trimShiftDeg, float maxSpeedKmh)
        {
            this.angleDeg = angleDeg;
            this.maxLiftCoefficient = maxLiftCoefficient;
            this.dragIncrement = dragIncrement;
            this.stallAngleDropDeg = stallAngleDropDeg;
            this.trimShiftDeg = trimShiftDeg;
            this.maxSpeedKmh = maxSpeedKmh;
        }

        public static FlapStage Lerp(FlapStage a, FlapStage b, float t)
        {
            return new FlapStage(
                Mathf.Lerp(a.angleDeg, b.angleDeg, t),
                Mathf.Lerp(a.maxLiftCoefficient, b.maxLiftCoefficient, t),
                Mathf.Lerp(a.dragIncrement, b.dragIncrement, t),
                Mathf.Lerp(a.stallAngleDropDeg, b.stallAngleDropDeg, t),
                Mathf.Lerp(a.trimShiftDeg, b.trimShiftDeg, t),
                Mathf.Lerp(a.maxSpeedKmh, b.maxSpeedKmh, t));
        }
    }
}
