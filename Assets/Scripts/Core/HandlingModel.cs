using UnityEngine;
using Aviao.Data;

namespace Aviao.Flight
{
    /// <summary>Estado do aviao que os comandos precisam ler (um "retrato" a cada passo de fisica).</summary>
    public struct HandlingState
    {
        /// <summary>Velocidade em relacao ao AR (m/s), ja descontado o vento.</summary>
        public float airspeedMs;
        /// <summary>Angulo de ataque (graus), positivo = vento batendo por baixo da asa.</summary>
        public float alphaDeg;
        /// <summary>Derrapagem (rad), positiva = o aviao escorrega para a direita.</summary>
        public float betaRad;
        /// <summary>Velocidade angular em eixos do aviao (rad/s): x = nariz desce, y = nariz a direita, z = asa esquerda desce.</summary>
        public Vector3 angularVelocityLocal;
        /// <summary>Manche: +1 puxa (nariz sobe). Aileron: +1 asa direita desce. Leme: +1 nariz a direita.</summary>
        public float pitchIn, rollIn, yawIn;
        /// <summary>Rodas tocando o chao (roda do nariz e rotacao funcionam como no protótipo).</summary>
        public bool onWheels;
        /// <summary>Qualquer parte tocando o chao (desliga a ajuda artificial de nivelamento).</summary>
        public bool grounded;
        /// <summary>Saude da cauda: 1 = inteira, 0,2 = arrancada.</summary>
        public float tail;
        /// <summary>Taxa de rolagem imposta pela turbulencia (rad/s), da rajada diferencial entre as asas.</summary>
        public float gustRollRate;
        /// <summary>Quanto a asa direita esta "abaixada" no mundo (transform.right.y). So para a ajuda artificial.</summary>
        public float rightWingUp;
    }

    /// <summary>
    /// Comandos e estabilidade do aviao, em C# puro (testavel sem cena). Devolve a aceleracao
    /// angular (rad/s2, eixos locais) que o AircraftController aplica com ForceMode.Acceleration.
    ///
    /// Como um aviao de verdade (resumo; detalhes em docs/fisica-voo.md):
    /// - Profundor pede ANGULO DE ATAQUE (nao giro): solto, o nariz volta ao angulo de trimagem.
    ///   Devagar, puxar tudo pede mais que o angulo de estol: segurar estola o aviao. Rapido, a protecao de
    ///   estol (ajuda ao jogador, StallLimiter) para o manche um pouco antes do estol.
    ///   A "mola" cresce com V^2 (pressao dinamica) e o amortecimento com V: mole em baixa velocidade.
    /// - Aileron pede TAXA DE ROLAGEM proporcional a velocidade (25 a 30 graus/s a 100 kt na ficha).
    ///   Nao ha nivelamento automatico: so o diedro, quando o aviao derrapa.
    /// - Leme pede DERRAPAGEM; o cata-vento alinha o nariz com o vento relativo.
    /// - Estol: nariz cai, aileron perde forca e uma asa cai para o lado da derrapagem/rajada.
    /// </summary>
    public static class HandlingModel
    {
        /// <summary>Limite do erro de angulo usado na mola do nariz (rad): evita torques enormes de cauda/parafuso.</summary>
        public const float MaxAlphaErrorRad = 0.5f;
        /// <summary>Limite da derrapagem usada no cata-vento e no diedro (rad).</summary>
        public const float MaxBetaRad = 0.6f;
        /// <summary>Teto do fator de pressao dinamica (V/Vref)^2: protege contra mergulhos muito rapidos.</summary>
        public const float MaxQRatio = 3f;
        /// <summary>Teto do fator de velocidade V/Vref.</summary>
        public const float MaxVRatio = 1.75f;
        /// <summary>Amortecimento minimo (fracao do nominal) para o aviao nao girar solto quase parado.</summary>
        public const float MinDampingFraction = 0.15f;
        /// <summary>Derrapagem (rad) que decide sozinha o lado da queda de asa no estol (2 graus).</summary>
        public const float WingDropSlipRefRad = 2f * Mathf.Deg2Rad;
        /// <summary>Rolagem de rajada (rad/s) que decide sozinha o lado da queda de asa (~3 graus/s).</summary>
        public const float WingDropGustRefRadS = 0.05f;
        /// <summary>Abaixo disso (m/s) os angulos de vento nao fazem sentido; so amortecimento.</summary>
        public const float MinAeroSpeedMs = 1f;
        /// <summary>Autoridade minima da cauda danificada (o que sobra do profundor/leme).</summary>
        public const float DamagedTailAuthority = 0.25f;

        /// <summary>Angulo de ataque (graus) pedido pelo manche. Solto = angulo de trimagem.</summary>
        public static float TargetAlphaDeg(float pitchIn, AircraftSpecs s, float tail = 1f)
        {
            pitchIn = Mathf.Clamp(pitchIn, -1f, 1f);
            float span = pitchIn >= 0f ? s.stickMaxAlphaDeg - s.trimAngleDeg : s.trimAngleDeg - s.stickMinAlphaDeg;
            return s.trimAngleDeg + pitchIn * span * TailAuthority(tail);
        }

        /// <summary>
        /// Protecao de estol (ajuda ao jogador): 0 = desligada (perto da velocidade de estol), 1 = inteira
        /// (rapido). Passa de um ao outro sem degrau.
        /// </summary>
        public static float StallLimiter(float airspeedMs, AircraftSpecs s)
        {
            if (float.IsNaN(airspeedMs)) return 0f;
            float t = Mathf.InverseLerp(s.stallLimiterOffSpeedRatio, s.stallLimiterFullSpeedRatio, airspeedMs / s.StallSpeedMs);
            return s.stallLimiterStrength * Mathf.SmoothStep(0f, 1f, t);
        }

        /// <summary>
        /// Igual a TargetAlphaDeg, mas rapido o pedido para antes do estol. Ate esse limite o manche responde
        /// igual. O lado negativo nao precisa: o manche todo a frente (-6 graus) fica longe do estol negativo.
        /// stalledSpin (0 a 1): asa ja estolada E girando. Ai a protecao sai: ela evita entrar no parafuso, mas nao
        /// tira o aviao dele (o parafuso continua com a mesma forca, mesmo ganhando velocidade na queda).
        /// </summary>
        public static float LimitedTargetAlphaDeg(float pitchIn, float airspeedMs, AircraftSpecs s, float tail = 1f, float stalledSpin = 0f)
        {
            float target = TargetAlphaDeg(pitchIn, s, tail);
            float limit = Mathf.Max(s.stallAngleDeg - s.stallLimiterMarginDeg, s.trimAngleDeg);
            float max = Mathf.Lerp(Mathf.Max(s.stickMaxAlphaDeg, limit), limit, StallLimiter(airspeedMs, s) * (1f - Mathf.Clamp01(stalledSpin)));
            return Mathf.Min(target, max);
        }

        /// <summary>0 = sem estol; 1 = estol completo (angulo de estol + stallDepthRangeDeg).</summary>
        public static float StallDepth(float alphaDeg, AircraftSpecs s)
        {
            return Mathf.Clamp01((Mathf.Abs(alphaDeg) - s.stallAngleDeg) / s.stallDepthRangeDeg);
        }

        /// <summary>Taxa de rolagem (rad/s) em equilibrio para um aileron e uma velocidade, sem estol.</summary>
        public static float SteadyRollRateRad(float rollIn, float airspeedMs, AircraftSpecs s)
        {
            return Mathf.Clamp(rollIn, -1f, 1f) * s.maxRollRate * Mathf.Deg2Rad * VRatio(airspeedMs, s);
        }

        public static float VRatio(float airspeedMs, AircraftSpecs s)
        {
            if (float.IsNaN(airspeedMs)) return 0f;
            return Mathf.Clamp(airspeedMs / s.referenceSpeedMs, 0f, MaxVRatio);
        }

        public static float QRatio(float airspeedMs, AircraftSpecs s)
        {
            float r = VRatio(airspeedMs, s);
            return Mathf.Min(r * r, MaxQRatio);
        }

        static float TailAuthority(float tail)
        {
            return Mathf.Lerp(DamagedTailAuthority, 1f, Mathf.Clamp01(tail));
        }

        /// <summary>O parafuso so existe perto do estol: comeca 8 graus antes e vale inteiro no angulo de estol.</summary>
        public const float SpinGateLeadDeg = 8f;
        /// <summary>Graus depois do estol em que a queda de asa e a autorrotacao ficam completas.</summary>
        public const float StallOnsetRangeDeg = 2f;
        /// <summary>Giro (fracao da taxa de parafuso) que ja conta como parafuso desenvolvido.</summary>
        public const float SpinDevelopedFraction = 0.8f;
        /// <summary>SpinFraction acima disso = "PARAFUSO" no HUD.</summary>
        public const float SpinWarningFraction = 0.5f;

        /// <summary>0 -> 1 nos primeiros graus depois do angulo de estol.</summary>
        public static float StallOnset(float alphaDeg, AircraftSpecs s)
        {
            return Mathf.Clamp01((Mathf.Abs(alphaDeg) - s.stallAngleDeg) / StallOnsetRangeDeg);
        }

        static float SpinGate(float alphaDeg, AircraftSpecs s, float leadDeg = SpinGateLeadDeg)
        {
            return Mathf.Clamp01((Mathf.Abs(alphaDeg) - (s.stallAngleDeg - leadDeg)) / leadDeg);
        }

        /// <summary>Giro (rad/s) em torno da direcao do voo, no plano rolagem/guinada. + = para a esquerda.</summary>
        public static float SpinRotation(float alphaDeg, Vector3 angularVelocityLocal)
        {
            float a = alphaDeg * Mathf.Deg2Rad;
            return angularVelocityLocal.z * Mathf.Cos(a) - angularVelocityLocal.y * Mathf.Sin(a);
        }

        /// <summary>0 = sem parafuso; 1 = parafuso desenvolvido (girando perto da taxa de parafuso com o angulo alto).
        /// Rapido, so conta colado no estol: rolar com aileron e puxar numa curva nao e parafuso (antes contava, e
        /// o "parafuso" falso levava o nariz para o estol). Com a asa estolada a conta e a mesma em qualquer velocidade.</summary>
        public static float SpinFraction(float alphaDeg, Vector3 angularVelocityLocal, AircraftSpecs s, float airspeedMs = 0f)
        {
            if (float.IsNaN(alphaDeg)) return 0f;
            float omega = Mathf.Max(s.spinRateDegS * Mathf.Deg2Rad, 0.1f);
            float r = Mathf.Abs(SpinRotation(alphaDeg, angularVelocityLocal));
            float lead = Mathf.Lerp(SpinGateLeadDeg, Mathf.Clamp(s.stallLimiterMarginDeg, 0.1f, SpinGateLeadDeg), StallLimiter(airspeedMs, s));
            float f = Mathf.Clamp01(r / (SpinDevelopedFraction * omega)) * SpinGate(alphaDeg, s, lead);
            return float.IsNaN(f) ? 0f : f;
        }

        /// <summary>Aviso de estol (buzina/luz): o angulo esta a menos de stallWarningMarginDeg do estol.</summary>
        public static bool StallWarning(float alphaDeg, AircraftSpecs s)
        {
            return Mathf.Abs(alphaDeg) > s.stallAngleDeg - s.stallWarningMarginDeg;
        }

        /// <summary>Aceleracao angular (rad/s2) em eixos locais. Sempre finita.</summary>
        public static Vector3 AngularAcceleration(HandlingState st, AircraftSpecs s)
        {
            float v = float.IsNaN(st.airspeedMs) ? 0f : Mathf.Max(0f, st.airspeedMs);
            float vr = VRatio(v, s);
            float qr = QRatio(v, s);
            float damp = Mathf.Max(vr, MinDampingFraction);
            float tail = Mathf.Clamp01(st.tail);
            float tailAuth = TailAuthority(tail);
            bool aero = v > MinAeroSpeedMs;
            float alpha = aero ? st.alphaDeg : 0f;
            float beta = aero ? Mathf.Clamp(st.betaRad, -MaxBetaRad, MaxBetaRad) : 0f;
            float depth = aero ? StallDepth(alpha, s) : 0f;
            Vector3 w = st.angularVelocityLocal;
            Vector3 acc = Vector3.zero;
            // Estol e parafuso (so no ar). onset: 0 -> 1 nos 2 graus logo depois do estol (a sustentacao
            // passa a cair com o angulo: e ai que a asa "cai" e o giro se alimenta sozinho).
            bool air = aero && !st.onWheels;
            float onset = air ? StallOnset(alpha, s) : 0f;
            float spin = air ? SpinFraction(alpha, w, s, v) : 0f;
            float ca = Mathf.Cos(alpha * Mathf.Deg2Rad), sa = Mathf.Sin(alpha * Mathf.Deg2Rad);

            float pitchIn = Mathf.Clamp(st.pitchIn, -1f, 1f);
            float rollIn = Mathf.Clamp(st.rollIn, -1f, 1f);
            float yawIn = Mathf.Clamp(st.yawIn, -1f, 1f);

            // ---- Arfagem ----
            if (st.onWheels)
            {
                // No chao: como no protótipo (rotacao para decolar, nariz no chao).
                float auth = AeroMath.ControlAuthority(v, s.groundControlReferenceSpeedMs);
                float target = -pitchIn * s.maxPitchRate * Mathf.Deg2Rad * auth * tailAuth;
                acc.x = (target - w.x) * s.rateResponse;
            }
            else
            {
                float targetAlpha = LimitedTargetAlphaDeg(pitchIn, v, s, tail, onset * spin);
                // Parafuso: o profundor fica "na sombra" da asa estolada e o giro (acoplamento de inercia)
                // segura o nariz alto: o angulo pedido vai para o angulo de parafuso. Manche a frente so
                // funciona depois que o leme contrario diminui o giro.
                targetAlpha = Mathf.Lerp(targetAlpha, Mathf.Sign(alpha == 0f ? 1f : alpha) * s.spinAlphaDeg, s.spinElevatorBlanking * spin);
                float err = Mathf.Clamp((alpha - targetAlpha) * Mathf.Deg2Rad, -MaxAlphaErrorRad, MaxAlphaErrorRad);
                // Cauda danificada: menos estabilidade (o aviao fica dificil de controlar).
                // A queda do nariz no estol some no parafuso desenvolvido (la manda o giro).
                acc.x = err * s.pitchStability * qr * tail
                        - w.x * s.pitchDamping * damp
                        + Mathf.Sign(alpha) * s.stallPitchBreak * depth * (1f - spin);
            }

            // ---- Rolagem ----
            float aileron = Mathf.Lerp(1f, s.stallAileronFactor, depth);
            float targetRoll = -rollIn * s.maxRollRate * Mathf.Deg2Rad * vr * aileron + st.gustRollRate;
            // Estolada, a asa perde o amortecimento de rolagem (a asa que desce estola mais).
            acc.z = (targetRoll - w.z) * s.rollResponse * damp * (1f - s.stallRollDampingLoss * onset);
            acc.z += beta * s.dihedralEffect * qr;
            // Giro em torno da direcao do voo (sem trocar angulo de ataque por derrapagem): +1 = para a esquerda.
            float spinAcc = 0f;
            if (onset > 0f)
            {
                // Queda de asa: >0 = asa direita cai. Derrapagem para a direita (beta < 0) estola a asa direita antes;
                // sem derrapagem nem rajada, cai para o lado do torque da helice (stallWingDropBias).
                float dir = Mathf.Clamp(-beta / WingDropSlipRefRad + st.gustRollRate / WingDropGustRefRadS + s.stallWingDropBias, -1f, 1f);
                spinAcc -= dir * s.wingDropAccel * onset;
            }
            if (air)
            {
                float r = SpinRotation(alpha, w);
                float omega = s.spinRateDegS * Mathf.Deg2Rad;
                // Autorrotacao: estolado, o giro se alimenta sozinho ate a taxa de parafuso.
                spinAcc += s.spinAutorotation * onset * r * (1f - Mathf.Abs(r) / omega);
                // Leme no parafuso: a favor do giro aprofunda, contra o giro e o que tira o aviao dele.
                spinAcc -= yawIn * s.spinRudderPower * tailAuth * SpinGate(alpha, s);
                acc.z += spinAcc * ca;
                acc.y -= spinAcc * sa;
                // No parafuso desenvolvido o aviao gira em torno da trajetoria (vertical), nao do proprio eixo.
                float perp = w.z * sa + w.y * ca;
                float lockGain = s.spinAxisLock * spin;
                acc.z -= lockGain * perp * sa;
                acc.y -= lockGain * perp * ca;
            }
            if (!st.grounded && s.autoLevel > 0f)
                acc.z += -st.rightWingUp * s.autoLevel * (1f - Mathf.Abs(rollIn));

            // ---- Guinada ----
            float rudderPower = s.yawStability * s.rudderMaxSideslipDeg * Mathf.Deg2Rad;
            if (st.onWheels)
            {
                // Roda do nariz: como no protótipo (vira mesmo devagar).
                float auth = AeroMath.ControlAuthority(v, s.groundControlReferenceSpeedMs);
                float yawAuth = Mathf.Max(auth, Mathf.Clamp01(v / 5f));
                float target = yawIn * s.maxYawRate * Mathf.Deg2Rad * yawAuth * tailAuth;
                acc.y = (target - w.y) * s.rateResponse + beta * s.yawStability * qr * tail;
            }
            else
            {
                acc.y += yawIn * rudderPower * qr * tailAuth
                        + beta * s.yawStability * qr * tail
                        - w.y * s.yawDamping * damp;
            }

            if (float.IsNaN(acc.x) || float.IsInfinity(acc.x)) acc.x = 0f;
            if (float.IsNaN(acc.y) || float.IsInfinity(acc.y)) acc.y = 0f;
            if (float.IsNaN(acc.z) || float.IsInfinity(acc.z)) acc.z = 0f;
            return acc;
        }
    }
}
