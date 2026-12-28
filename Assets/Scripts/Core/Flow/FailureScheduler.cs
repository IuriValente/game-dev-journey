using Aviao.Data;

namespace Aviao.Flow
{
    /// <summary>
    /// Decide QUANDO a falha da fase acontece (C# puro, tempo injetado: facil de testar).
    /// Uso: a cada passo da fisica chame <see cref="TryTrigger"/> com o tempo de voo; quando
    /// devolver true, aplique a falha (uma unica vez).
    /// </summary>
    public class FailureScheduler
    {
        readonly FailureSpec _spec;

        /// <summary>Verdadeiro depois que a falha ja foi disparada.</summary>
        public bool Triggered { get; private set; }

        /// <summary>Tipo da falha desta fase.</summary>
        public FailureType Type { get { return _spec.type; } }

        /// <summary>Segundos de voo em que a falha acontece (0 = no inicio). Negativo = nunca.</summary>
        public float TriggerTime
        {
            get
            {
                if (_spec.type == FailureType.None) return -1f;
                return _spec.timing == FailureTiming.AtStart ? 0f : _spec.seconds;
            }
        }

        /// <summary>Sem falha (spec nula) = fase de voo normal.</summary>
        public FailureScheduler(FailureSpec spec)
        {
            _spec = spec ?? new FailureSpec { type = FailureType.None };
        }

        /// <summary>
        /// Chame com o tempo de voo decorrido (s). Devolve true UMA vez, no momento em que a falha
        /// deve acontecer; o tipo vem em <paramref name="type"/>.
        /// </summary>
        public bool TryTrigger(float elapsedSeconds, out FailureType type)
        {
            type = _spec.type;
            if (Triggered || _spec.type == FailureType.None) return false;
            if (elapsedSeconds < TriggerTime) return false;
            Triggered = true;
            return true;
        }

        /// <summary>Volta ao estado inicial (para reiniciar a fase sem recarregar a cena).</summary>
        public void Reset()
        {
            Triggered = false;
        }
    }
}
