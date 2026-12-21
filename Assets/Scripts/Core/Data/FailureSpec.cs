using System;
using UnityEngine;

namespace Aviao.Data
{
    /// <summary>Tipo de emergencia. Para criar uma nova, acrescente aqui (no fim da lista).</summary>
    public enum FailureType
    {
        /// <summary>Sem falha (voo normal).</summary>
        None = 0,
        /// <summary>Motor para de funcionar.</summary>
        EngineFailure = 1,
        /// <summary>Colisao com passaros (fase 2).</summary>
        BirdStrike = 2
    }

    /// <summary>Quando a falha acontece.</summary>
    public enum FailureTiming
    {
        /// <summary>Logo no primeiro quadro da fase.</summary>
        AtStart = 0,
        /// <summary>Depois de alguns segundos de voo.</summary>
        AfterSeconds = 1
    }

    /// <summary>Descricao da falha de uma fase (C# puro).</summary>
    [Serializable]
    public class FailureSpec
    {
        public FailureType type = FailureType.EngineFailure;
        public FailureTiming timing = FailureTiming.AfterSeconds;
        [Tooltip("Segundos de voo ate a falha (so vale para 'AfterSeconds').")]
        public float seconds = 10f;

        /// <summary>Segundos negativos ou invalidos viram 0 (falha no inicio).</summary>
        public void Sanitize()
        {
            if (float.IsNaN(seconds) || seconds < 0f) seconds = 0f;
        }
    }
}
