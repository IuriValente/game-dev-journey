using UnityEngine;
using Aviao.Data;
using Aviao.Flight;

namespace Aviao.Tests
{
    /// <summary>
    /// Simulador 3D de passo fixo, so para testes (estol, queda de asa e parafuso). Faz as MESMAS contas do
    /// AircraftController: AeroMath.Coefficients (sustentacao em cruz(vento, asa direita), arrasto, deriva),
    /// AeroMath.PropThrustN e HandlingModel.AngularAcceleration aplicada como aceleracao angular
    /// (ForceMode.Acceleration). Vento zero por padrao, sem chao, motor em marcha lenta ou parado.
    /// Eixos da Unity: x = direita, y = cima, z = frente; giro +x = nariz desce, +y = nariz a direita, +z = asa esquerda desce.
    /// </summary>
    public class FlightSim3D
    {
        public AircraftSpecs S;   // trocar durante o voo = mexer nos flaps (FlapSystem.Specs)
        public Vector3 Pos, Vel, AngVel;   // mundo
        public Quaternion Rot;
        public float Throttle;
        public bool EngineFailed, GearDown = true;
        public float Time;
        public float Tail = 1f, GustRollRate;   // cauda (0,2 = arrancada) e rajada de rolagem (rad/s)
        public Vector3 Wind;                    // vento no aviao (m/s, mundo, para onde sopra)
        // Ultimo passo (para os testes lerem)
        public float AlphaDeg, BetaRad, Airspeed, SpinFraction, StallDepth;

        public FlightSim3D(AircraftSpecs s, float speedMs, float heightM)
        {
            S = s;
            Pos = new Vector3(0f, heightM, 0f);
            Rot = Quaternion.AngleAxis(-s.trimAngleDeg, Vector3.right); // nariz acima no angulo de trimagem
            Vel = new Vector3(0f, 0f, speedMs);
            AlphaDeg = s.trimAngleDeg;
            Airspeed = speedMs;
            GearDown = !s.retractableGear;
        }

        public Vector3 Right { get { return Rot * Vector3.right; } }
        public Vector3 Forward { get { return Rot * Vector3.forward; } }
        /// <summary>Inclinacao das asas (graus), + = asa direita no alto.</summary>
        public float BankDeg { get { return Mathf.Asin(Mathf.Clamp(Right.y, -1f, 1f)) * Mathf.Rad2Deg; } }
        /// <summary>Giro em torno da vertical (rad/s), o que o "giro" do parafuso mostra.</summary>
        public float YawRateWorld { get { return AngVel.y; } }

        public void Step(float dt, float pitchIn, float rollIn, float yawIn)
        {
            Vector3 vAir = Vel - Wind;
            float air = vAir.magnitude;
            Vector3 vLocal = Quaternion.Inverse(Rot) * vAir;
            float alpha = air > HandlingModel.MinAeroSpeedMs ? Mathf.Atan2(-vLocal.y, vLocal.z) * Mathf.Rad2Deg : 0f;
            float beta = air > HandlingModel.MinAeroSpeedMs ? Mathf.Atan2(vLocal.x, vLocal.z) : 0f;
            Vector3 right = Right;
            Vector3 force = Vector3.down * (S.massKg * AeroMath.Gravity);
            if (air > 0.5f)
            {
                Vector3 vDir = vAir / air;
                float q = AeroMath.DynamicPressure(air);
                float cl, cd;
                AeroMath.Coefficients(S, alpha, GearDown, EngineFailed, 0f, out cl, out cd);
                Vector3 liftDir = Vector3.Cross(vDir, right);
                if (liftDir.sqrMagnitude > 1e-4f) force += liftDir.normalized * (q * S.wingAreaM2 * cl);
                force += -vDir * (q * S.wingAreaM2 * cd);
                force += -right * (q * S.sideForceArea * beta * 3f * Tail);
            }
            if (!EngineFailed) force += Forward * AeroMath.PropThrustN(Throttle, air, S);

            Vector3 wLocal = Quaternion.Inverse(Rot) * AngVel;
            var st = new HandlingState
            {
                airspeedMs = air, alphaDeg = alpha, betaRad = beta, angularVelocityLocal = wLocal,
                pitchIn = pitchIn, rollIn = rollIn, yawIn = yawIn, tail = Tail, gustRollRate = GustRollRate, rightWingUp = right.y,
            };
            Vector3 acc = HandlingModel.AngularAcceleration(st, S);
            AlphaDeg = alpha; BetaRad = beta; Airspeed = air;
            SpinFraction = HandlingModel.SpinFraction(alpha, wLocal, S, air);
            StallDepth = HandlingModel.StallDepth(alpha, S);

            // Euler semi-implicito (como o PhysX): velocidades primeiro, depois posicao e rotacao.
            AngVel += Rot * acc * dt;
            Vel += force / S.massKg * dt;
            Pos += Vel * dt;
            float wm = AngVel.magnitude;
            if (wm > 1e-6f) Rot = Quaternion.AngleAxis(wm * dt * Mathf.Rad2Deg, AngVel / wm) * Rot;
            Rot = Quaternion.Normalize(Rot);
            Time += dt;
        }
    }
}
