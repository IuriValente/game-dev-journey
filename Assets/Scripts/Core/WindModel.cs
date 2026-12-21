using System;
using System.Collections.Generic;
using UnityEngine;

namespace Aviao.Flight
{
    /// <summary>
    /// Vento + turbulencia em C# puro, deterministico a partir de uma semente.
    ///
    /// - Vento medio: direcao e intensidade constantes, mais fraco perto do chao (perfil logaritmico
    ///   da camada-limite, z0 = rugosidade). Da o "gradiente de vento" na final.
    /// - Turbulencia: modelo Dryden de baixa altitude (MIL-F-8785C), com intensidade e tamanho das
    ///   rajadas que dependem da altura e do vento a 20 ft. Gerada como soma de senos no ESPACO
    ///   (o aviao "atravessa" um campo de rajadas congelado; hipotese de Taylor): rajadas suaves e
    ///   continuas, sem tremor quadro a quadro, e independentes do dt.
    /// - Rajadas mais curtas que 4 envergaduras sao cortadas (a asa "media" a rajada ao longo da envergadura).
    /// - Perto de predios a turbulencia aumenta (simplificacao, sem simular a esteira).
    /// Detalhes e fontes: docs/fisica-voo.md.
    /// </summary>
    public sealed class WindModel
    {
        // ---- Constantes fisicas / do modelo Dryden (MIL-F-8785C, baixa altitude) ----
        const float FeetToMeters = 0.3048f;
        /// <summary>Altura de referencia do vento: 20 ft.</summary>
        public const float ReferenceHeightM = 20f * FeetToMeters;
        /// <summary>Faixa de validade do modelo de baixa altitude: 10 a 1.000 ft. Fora dela, usa a borda.</summary>
        public const float MinModelHeightM = 10f * FeetToMeters;
        public const float MaxModelHeightM = 1000f * FeetToMeters;
        /// <summary>sigma_w = 0,1 x W20 (Dryden, baixa altitude).</summary>
        public const float SigmaWPerW20 = 0.1f;
        /// <summary>Fator 0,8 do espectro de rolagem (Dryden, MIL-F-8785C).</summary>
        const float RollSpectrumFactor = 0.8f;

        // ---- Escolhas de implementacao (documentadas) ----
        /// <summary>Maior comprimento de rajada sintetizado (m).</summary>
        public const float LongestWavelengthM = 3000f;
        /// <summary>Menor rajada sintetizada = 4 envergaduras (filtro da envergadura).</summary>
        public const float ShortestWavelengthInSpans = 4f;
        /// <summary>Senos por canal (u, v, w, p).</summary>
        public const int ComponentsPerChannel = 12;
        /// <summary>Velocidade minima com que o aviao atravessa o campo de rajadas (m/s), ex.: parado no chao.</summary>
        public const float MinAdvectionSpeedMs = 1f;
        /// <summary>Passo maximo aceito por chamada (s): protege contra travadas longas.</summary>
        public const float MaxStepS = 0.1f;
        /// <summary>Alcance da turbulencia de predio, em alturas do predio (lateral e para cima).</summary>
        public const float ObstacleReachInHeights = 2f;

        const int ChU = 0, ChV = 1, ChW = 2, ChP = 3, Channels = 4;

        readonly WindSettings _s;
        readonly float _span;
        readonly float[] _edges = new float[ComponentsPerChannel + 1];
        readonly float[,] _omega = new float[Channels, ComponentsPerChannel];
        readonly float[,] _phase = new float[Channels, ComponentsPerChannel];
        readonly List<Bounds> _obstacles = new List<Bounds>();
        double _distance;

        /// <summary>Vento total no ponto (m/s, mundo) = medio + rajada. Resultado do ultimo Step.</summary>
        public Vector3 Current { get; private set; }
        /// <summary>So a parte da rajada (m/s, mundo).</summary>
        public Vector3 Gust { get; private set; }
        /// <summary>Taxa de rolagem imposta pela turbulencia (rad/s).</summary>
        public float RollGustRate { get; private set; }
        /// <summary>Intensidades atuais (desvio padrao, m/s) horizontal e vertical, ja com predios.</summary>
        public float SigmaHorizontal { get; private set; }
        public float SigmaVertical { get; private set; }
        public WindSettings Settings { get { return _s; } }

        public WindModel(WindSettings settings, float wingSpanM)
        {
            _s = settings ?? new WindSettings();
            _s.Sanitize();
            _span = float.IsNaN(wingSpanM) || wingSpanM < 1f ? 1f : wingSpanM;

            float omegaMin = 2f * Mathf.PI / LongestWavelengthM;
            float omegaMax = 2f * Mathf.PI / (ShortestWavelengthInSpans * _span);
            if (omegaMax <= omegaMin) omegaMax = omegaMin * 2f;
            for (int j = 0; j <= ComponentsPerChannel; j++)
                _edges[j] = omegaMin * Mathf.Pow(omegaMax / omegaMin, j / (float)ComponentsPerChannel);

            var rng = new SplitMix(unchecked((ulong)(uint)_s.seed) * 0x9E3779B97F4A7C15UL + 1UL);
            for (int c = 0; c < Channels; c++)
                for (int k = 0; k < ComponentsPerChannel; k++)
                {
                    // Frequencia sorteada dentro da faixa (evita repeticao perfeita) e fase sorteada.
                    float r = 0.25f + 0.5f * rng.NextFloat();
                    _omega[c, k] = _edges[k] * Mathf.Pow(_edges[k + 1] / _edges[k], r);
                    _phase[c, k] = 2f * Mathf.PI * rng.NextFloat();
                }
            Reset();
        }

        /// <summary>Volta ao inicio do campo de rajadas (mesma sequencia de antes).</summary>
        public void Reset()
        {
            _distance = 0.0;
            Current = Vector3.zero; Gust = Vector3.zero; RollGustRate = 0f;
        }

        /// <summary>Registra um predio (caixa no mundo) para a turbulencia extra.</summary>
        public void AddObstacle(Bounds box) { _obstacles.Add(box); }
        public void ClearObstacles() { _obstacles.Clear(); }

        /// <summary>Direcao para ONDE o vento sopra (unitario, horizontal).</summary>
        public Vector3 DownwindDirection
        {
            get
            {
                float a = _s.fromDirectionDeg * Mathf.Deg2Rad;
                return new Vector3(-Mathf.Sin(a), 0f, -Mathf.Cos(a));
            }
        }

        /// <summary>Fator do perfil logaritmico: 1 a 6 m (20 ft), menor embaixo, maior em cima.</summary>
        public static float ProfileFactor(float heightM, float roughnessM)
        {
            float z0 = Mathf.Max(roughnessM, 0.001f);
            float h = Mathf.Clamp(float.IsNaN(heightM) ? 0f : heightM, 2f * z0, MaxModelHeightM);
            return Mathf.Log(h / z0) / Mathf.Log(ReferenceHeightM / z0);
        }

        /// <summary>Vento medio (sem rajada) numa altura (m/s, mundo).</summary>
        public Vector3 MeanWindAt(float heightM)
        {
            if (!_s.enabled) return Vector3.zero;
            return DownwindDirection * (_s.speedAt6mMs * ProfileFactor(heightM, _s.surfaceRoughnessM));
        }

        static float Denominator(float heightM)
        {
            float hFt = Mathf.Clamp(heightM, MinModelHeightM, MaxModelHeightM) / FeetToMeters;
            return 0.177f + 0.000823f * hFt;
        }

        /// <summary>Escala das rajadas horizontais L_u = L_v (m), Dryden MIL-F-8785C.</summary>
        public static float LengthHorizontalM(float heightM)
        {
            float h = Mathf.Clamp(heightM, MinModelHeightM, MaxModelHeightM);
            return h / Mathf.Pow(Denominator(heightM), 1.2f);
        }

        /// <summary>Escala das rajadas verticais L_w = h (m).</summary>
        public static float LengthVerticalM(float heightM)
        {
            return Mathf.Clamp(heightM, MinModelHeightM, MaxModelHeightM);
        }

        /// <summary>sigma_u = sigma_v = sigma_w / (0,177 + 0,000823 h)^0,4: horizontal mais forte perto do chao.</summary>
        public static float HorizontalOverVertical(float heightM)
        {
            return 1f / Mathf.Pow(Denominator(heightM), 0.4f);
        }

        /// <summary>Desvio padrao da rajada vertical (m/s) do espectro inteiro: 0,1 x W20 x escala.</summary>
        public float SigmaW { get { return _s.enabled ? SigmaWPerW20 * _s.speedAt6mMs * _s.turbulenceScale : 0f; } }

        /// <summary>Turbulencia extra de predios: 1 = nenhuma; 1 + boost = colado no predio.</summary>
        public float ObstacleFactor(Vector3 p)
        {
            float best = 0f;
            for (int i = 0; i < _obstacles.Count; i++)
            {
                Bounds b = _obstacles[i];
                float height = Mathf.Max(b.max.y, 1f);
                float reach = ObstacleReachInHeights * height;
                float dx = Mathf.Max(0f, Mathf.Max(b.min.x - p.x, p.x - b.max.x));
                float dz = Mathf.Max(0f, Mathf.Max(b.min.z - p.z, p.z - b.max.z));
                float d = Mathf.Sqrt(dx * dx + dz * dz);
                float prox = Mathf.Clamp01(1f - d / reach) * Mathf.Clamp01(1f - p.y / reach);
                if (prox > best) best = prox;
            }
            return 1f + _s.buildingTurbulenceBoost * best;
        }

        // Fracoes acumuladas da variancia (espectros normalizados, integral de 0 a t = L x Omega).
        static float CdfFirstOrder(float t) { return 2f / Mathf.PI * Mathf.Atan(t); }
        static float CdfDryden2(float t) { return (2f * Mathf.Atan(t) - t / (1f + t * t)) / Mathf.PI; }

        float Channel(int c, float sigma, float length, bool secondOrder)
        {
            if (sigma <= 0f) return 0f;
            double sum = 0.0;
            float prev = secondOrder ? CdfDryden2(length * _edges[0]) : CdfFirstOrder(length * _edges[0]);
            for (int k = 0; k < ComponentsPerChannel; k++)
            {
                float t = length * _edges[k + 1];
                float cdf = secondOrder ? CdfDryden2(t) : CdfFirstOrder(t);
                float a = sigma * Mathf.Sqrt(2f * Mathf.Max(0f, cdf - prev));
                prev = cdf;
                sum += a * Math.Sin(_omega[c, k] * _distance + _phase[c, k]);
            }
            return (float)sum;
        }

        /// <summary>
        /// Avanca o campo de rajadas e devolve o vento total (m/s, mundo) no ponto.
        /// dt pode variar; dt &lt;= 0 so recalcula. Altura = position.y (chao plano em y = 0).
        /// </summary>
        public Vector3 Step(float dt, Vector3 position, float airspeedMs)
        {
            if (!_s.enabled || float.IsNaN(position.x) || float.IsNaN(position.y) || float.IsNaN(position.z))
            {
                Current = Vector3.zero; Gust = Vector3.zero; RollGustRate = 0f;
                SigmaHorizontal = 0f; SigmaVertical = 0f;
                return Current;
            }
            float h = Mathf.Max(0f, position.y);
            Vector3 mean = MeanWindAt(h);

            if (!float.IsNaN(dt) && dt > 0f)
            {
                float v = float.IsNaN(airspeedMs) ? 0f : Mathf.Abs(airspeedMs);
                float adv = Mathf.Max(v, Mathf.Max(mean.magnitude, MinAdvectionSpeedMs));
                _distance += adv * Mathf.Min(dt, MaxStepS);
            }

            float boost = ObstacleFactor(position);
            float sigmaW = SigmaW * boost;
            float sigmaU = sigmaW * HorizontalOverVertical(h);
            float lu = LengthHorizontalM(h);
            float lw = LengthVerticalM(h);
            // Rolagem (Dryden): sigma_p^2 = 0,8 sigma_w^2 (pi Lw / 4b)^(1/3) pi^2 / (8 b Lw); escala 4b/pi.
            float sigmaP = sigmaW * Mathf.Sqrt(RollSpectrumFactor * Mathf.Pow(Mathf.PI * lw / (4f * _span), 1f / 3f)
                                               * Mathf.PI * Mathf.PI / (8f * _span * lw));
            float lp = 4f * _span / Mathf.PI;

            float u = Channel(ChU, sigmaU, lu, false);
            float vv = Channel(ChV, sigmaU, lu, true); // MIL-F-8785C: L_v = L_u, espectro de 2a ordem
            float w = Channel(ChW, sigmaW, lw, true);
            RollGustRate = Channel(ChP, sigmaP, lp, false);

            Vector3 along = DownwindDirection;
            Vector3 across = Vector3.Cross(Vector3.up, along);
            Gust = along * u + across * vv + Vector3.up * w;
            Current = mean + Gust;
            SigmaHorizontal = sigmaU; SigmaVertical = sigmaW;
            return Current;
        }

        /// <summary>Gerador pseudo-aleatorio pequeno e identico em qualquer plataforma (SplitMix64).</summary>
        struct SplitMix
        {
            ulong _state;
            public SplitMix(ulong seed) { _state = seed; }
            public float NextFloat()
            {
                ulong z = (_state += 0x9E3779B97F4A7C15UL);
                z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
                z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
                z ^= z >> 31;
                return (z >> 40) / (float)(1UL << 24);
            }
        }
    }
}
