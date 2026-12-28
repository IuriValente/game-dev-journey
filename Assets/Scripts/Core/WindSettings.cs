using System;
using UnityEngine;

namespace Aviao.Flight
{
    /// <summary>
    /// Ajustes do vento e da turbulencia (lugar unico de ajuste do vento). Aparece no Inspector
    /// do AircraftController, secao "Vento". Unidades SI; direcoes em graus (0 = norte = +Z, 90 = leste = +X).
    /// </summary>
    [Serializable]
    public class WindSettings
    {
        [Tooltip("Liga o vento e a turbulencia.")]
        public bool enabled = true;

        [Tooltip("De onde o vento VEM (graus, como na meteorologia). 0 = do norte (+Z), 90 = do leste (+X). " +
                 "A pista aponta para 0 graus: 330 = de frente, um pouco pela esquerda.")]
        public float fromDirectionDeg = 330f;

        [Tooltip("Vento medio a 6 m (20 ft) de altura (m/s). 7 m/s = 25 km/h = 13,6 kt. Mais alto, venta mais " +
                 "(perfil de camada-limite). A turbulencia tambem cresce com este numero (modelo Dryden).")]
        public float speedAt6mMs = 7f;

        [Tooltip("Multiplica a turbulencia. 1 = padrao do modelo Dryden para esse vento; 0 = ar liso; 2 = bem forte.")]
        [Range(0f, 3f)] public float turbulenceScale = 1f;

        [Tooltip("Rugosidade do terreno (m) para o perfil do vento. 0,03 = campo aberto com grama baixa.")]
        public float surfaceRoughnessM = 0.03f;

        [Tooltip("Turbulencia extra perto de predios (0 = nenhuma; 1 = dobra colado no predio). Simplificacao.")]
        [Range(0f, 3f)] public float buildingTurbulenceBoost = 1f;

        [Tooltip("Semente das rajadas. Mesma semente = mesmas rajadas (bom para testes e replays).")]
        public int seed = 20261220;

        /// <summary>Corrige valores que quebrariam a conta (NaN, negativos).</summary>
        public void Sanitize()
        {
            if (float.IsNaN(fromDirectionDeg) || float.IsInfinity(fromDirectionDeg)) fromDirectionDeg = 0f;
            if (float.IsNaN(speedAt6mMs) || speedAt6mMs < 0f) speedAt6mMs = 0f;
            if (float.IsNaN(turbulenceScale) || turbulenceScale < 0f) turbulenceScale = 0f;
            if (float.IsNaN(surfaceRoughnessM) || surfaceRoughnessM < 0.001f) surfaceRoughnessM = 0.001f;
            if (surfaceRoughnessM > 1f) surfaceRoughnessM = 1f;
            if (float.IsNaN(buildingTurbulenceBoost) || buildingTurbulenceBoost < 0f) buildingTurbulenceBoost = 0f;
        }
    }
}
