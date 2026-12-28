using UnityEngine;
using Aviao.Data;

namespace Aviao.Flight
{
    /// <summary>
    /// Contas dos flaps (C# puro). O flap nao tem formulas proprias espalhadas pelo voo: ele gera uma FICHA
    /// derivada da ficha limpa (CL maximo, angulo de estol, trimagem e arrasto novos) e todo o resto (AeroMath,
    /// HandlingModel, protecao de estol, efeito solo) usa essa ficha sem saber que existe flap.
    /// </summary>
    public static class FlapModel
    {
        /// <summary>Menor angulo de estol aceito com flap (graus): evita divisao por zero com numeros errados.</summary>
        const float MinStallAngleDeg = 1f;

        /// <summary>Estagios de flap do aviao, sem contar "recolhido" (0 = aviao sem flaps).</summary>
        public static int StageCount(AircraftSpecs s) { return s.flaps != null ? s.flaps.Length : 0; }

        /// <summary>Angulo do ultimo estagio (graus).</summary>
        public static float MaxAngleDeg(AircraftSpecs s)
        {
            int n = StageCount(s);
            return n > 0 ? s.flaps[n - 1].angleDeg : 0f;
        }

        /// <summary>Angulo do estagio pedido (graus); 0 = recolhido.</summary>
        public static float StageAngleDeg(AircraftSpecs s, int stage)
        {
            return stage <= 0 || StageCount(s) == 0 ? 0f : s.flaps[Mathf.Min(stage, s.flaps.Length) - 1].angleDeg;
        }

        /// <summary>Velocidade maxima (m/s) do estagio. 0 = sem limite.</summary>
        public static float StageLimitMs(AircraftSpecs s, int stage)
        {
            return stage <= 0 || StageCount(s) == 0 ? 0f : AeroMath.KmhToMs(s.flaps[Mathf.Min(stage, s.flaps.Length) - 1].maxSpeedKmh);
        }

        /// <summary>Efeito do flap num angulo qualquer (entre dois estagios, mistura os dois).</summary>
        public static FlapStage At(AircraftSpecs clean, float angleDeg)
        {
            var low = new FlapStage(0f, clean.maxLiftCoefficient, 0f, 0f, 0f, 0f);
            for (int i = 0; i < StageCount(clean); i++)
            {
                FlapStage high = clean.flaps[i];
                if (angleDeg <= high.angleDeg)
                    return FlapStage.Lerp(low, high, Mathf.InverseLerp(low.angleDeg, high.angleDeg, angleDeg));
                low = high;
            }
            return low;
        }

        /// <summary>
        /// Escreve em target (copia de clean) os numeros do aviao com o flap neste angulo. A inclinacao da curva de
        /// sustentacao nao muda: o flap a empurra para cima (flapLiftOffset) e o estol chega num angulo um pouco menor.
        /// </summary>
        public static void Configure(AircraftSpecs clean, float angleDeg, AircraftSpecs target)
        {
            FlapStage f = At(clean, angleDeg);
            float slope = clean.maxLiftCoefficient / clean.stallAngleDeg;
            target.maxLiftCoefficient = f.maxLiftCoefficient;
            target.stallAngleDeg = Mathf.Max(clean.stallAngleDeg - f.stallAngleDropDeg, MinStallAngleDeg);
            target.trimAngleDeg = clean.trimAngleDeg + f.trimShiftDeg;
            target.parasiteDrag = clean.parasiteDrag + f.dragIncrement;
            target.flapLiftOffset = f.maxLiftCoefficient - slope * target.stallAngleDeg;
        }

        /// <summary>Ficha nova do aviao com o flap parado neste angulo (0 = igual a limpa).</summary>
        public static AircraftSpecs WithFlaps(AircraftSpecs clean, float angleDeg)
        {
            AircraftSpecs s = clean.Clone();
            if (angleDeg > 0f && StageCount(clean) > 0) Configure(clean, angleDeg, s);
            return s;
        }

        /// <summary>
        /// Maior angulo (graus) que o vento deixa o flap ter nesta velocidade, com a alavanca em "stage".
        /// Ate a velocidade maxima do estagio: o angulo pedido. Acima dela o vento empurra o flap de volta: a forca nele
        /// e proporcional a angulo x V^2, entao o angulo que o mecanismo segura cai com (Vfe/V)^2.
        /// </summary>
        public static float AllowedAngleDeg(AircraftSpecs s, int stage, float airspeedMs)
        {
            float best = 0f;
            for (int i = 1; i <= Mathf.Min(stage, StageCount(s)); i++)
            {
                float limit = StageLimitMs(s, i), angle = StageAngleDeg(s, i);
                if (limit > 0f && airspeedMs > limit) angle *= limit * limit / (airspeedMs * airspeedMs);
                best = Mathf.Max(best, angle);
            }
            return best;
        }
    }

    /// <summary>
    /// Alavanca e flaps de um aviao em voo (C# puro): estagio pedido, posicao que se move aos poucos e a ficha de voo
    /// que vale agora. Recolhido, Specs devolve a PROPRIA ficha limpa: o voo sem flap e exatamente o de antes.
    /// </summary>
    public class FlapSystem
    {
        readonly AircraftSpecs _clean;
        AircraftSpecs _withFlaps;

        public FlapSystem(AircraftSpecs clean)
        {
            _clean = clean ?? new AircraftSpecs();
            Specs = _clean;
        }

        /// <summary>Estagio pedido na alavanca: 0 = recolhido, StageCount = todo baixado.</summary>
        public int Stage { get; private set; }
        /// <summary>Quantos estagios existem, sem contar "recolhido".</summary>
        public int StageCount { get { return FlapModel.StageCount(_clean); } }
        /// <summary>Angulo real do flap agora (graus).</summary>
        public float AngleDeg { get; private set; }
        /// <summary>Posicao real de 0 (recolhido) a 1 (todo baixado).</summary>
        public float Position
        {
            get { float max = FlapModel.MaxAngleDeg(_clean); return max > 0f ? Mathf.Clamp01(AngleDeg / max) : 0f; }
        }
        /// <summary>Velocidade maxima (km/h) do estagio pedido. 0 = recolhido ou sem limite.</summary>
        public float LimitKmh { get { return AeroMath.MsToKmh(FlapModel.StageLimitMs(_clean, Stage)); } }
        /// <summary>Rapido demais para o estagio pedido: o vento esta empurrando o flap de volta.</summary>
        public bool Overspeed { get; private set; }
        /// <summary>Ficha de voo que vale agora, com o efeito do flap.</summary>
        public AircraftSpecs Specs { get; private set; }

        /// <summary>Baixa um estagio. Devolve false se ja estava no ultimo.</summary>
        public bool Extend() { return SetStage(Stage + 1); }

        /// <summary>Recolhe um estagio. Devolve false se ja estava recolhido.</summary>
        public bool Retract() { return SetStage(Stage - 1); }

        bool SetStage(int stage)
        {
            if (stage < 0 || stage > StageCount) return false;
            Stage = stage;
            _withFlaps = null; // refaz a copia: pega ajustes feitos no Inspector enquanto isso
            return true;
        }

        /// <summary>Volta tudo para recolhido, na hora (recomecar a fase).</summary>
        public void Reset()
        {
            Stage = 0;
            AngleDeg = 0f;
            Overspeed = false;
            Specs = _clean;
        }

        /// <summary>Move o flap um passo na direcao do que a alavanca pede (e do que o vento deixa).</summary>
        public void Step(float dt, float airspeedMs)
        {
            float v = float.IsNaN(airspeedMs) ? 0f : Mathf.Max(0f, airspeedMs);
            float limit = FlapModel.StageLimitMs(_clean, Stage);
            Overspeed = limit > 0f && v > limit;
            float speed = FlapModel.MaxAngleDeg(_clean) / Mathf.Max(_clean.flapTravelSeconds, 0.05f);
            AngleDeg = Mathf.MoveTowards(AngleDeg, FlapModel.AllowedAngleDeg(_clean, Stage, v), speed * Mathf.Max(0f, dt));
            if (AngleDeg <= 0f) { Specs = _clean; return; }
            if (_withFlaps == null) _withFlaps = _clean.Clone();
            FlapModel.Configure(_clean, AngleDeg, _withFlaps);
            Specs = _withFlaps;
        }
    }
}
