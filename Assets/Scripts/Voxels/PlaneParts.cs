using System.Collections.Generic;
using UnityEngine;

namespace Aviao.Voxels
{
    /// <summary>Resultado de PlaneModelFactory.Build: raiz, partes nomeadas e material compartilhado.</summary>
    public class PlaneParts
    {
        public const string Fuselage = "Fuselage";
        public const string WingLeft = "WingLeft";
        public const string WingRight = "WingRight";
        public const string Tail = "Tail";
        public const string Engine = "Engine";
        public const string GearFront = "GearFront";
        public const string GearLeft = "GearLeft";
        public const string GearRight = "GearRight";

        public static readonly string[] AllNames =
            { Fuselage, WingLeft, WingRight, Tail, Engine, GearFront, GearLeft, GearRight };

        /// <summary>
        /// Altura (m, em relacao a Root) da parte de baixo das rodas: as rodas encostam em y = -1,2 m.
        /// Para o aviao ficar no chao em y = h, ponha Root em y = h - GroundOffset (= h + 1,2).
        /// </summary>
        public const float GroundOffset = -1.2f;

        /// <summary>Objeto raiz = o Transform passado a Build (as partes sao filhas dele). +Z frente, +Y cima.</summary>
        public GameObject Root;
        public Dictionary<string, GameObject> Parts = new Dictionary<string, GameObject>();
        public Material SharedMaterial;
    }
}
