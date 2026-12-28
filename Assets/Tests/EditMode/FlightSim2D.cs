using UnityEngine;
using Aviao.Data;
using Aviao.Flight;

namespace Aviao.Tests
{
    /// <summary>
    /// Simulador de voo no plano vertical (para frente e para cima), passo fixo, so para testes.
    /// Usa AS MESMAS contas do jogo: AeroMath.Coefficients, AeroMath.PropThrustN e HandlingModel
    /// (o AircraftController faz o mesmo em 3D com o Rigidbody). Asas niveladas, sem chao.
    /// </summary>
    public class FlightSim2D
    {
        public AircraftSpecs S;   // trocar durante o voo = mexer nos flaps (FlapSystem.Specs)
        public float X, H, Vx, Vh;      // posicao e velocidade em relacao ao chao (m, m/s)
        public float Theta, Q;          // arfagem (rad, + nariz acima) e taxa (rad/s, + nariz subindo)
        public float WindX, WindH;      // vento (m/s), para onde sopra; +X = mesmo sentido do voo
        public float Throttle;
        public bool EngineFailed, GearDown = true;
        public float Airbrake;
        public float Time;
        public float MaxStallDepth;

        public FlightSim2D(AircraftSpecs s, float speedMs, float heightM)
        {
            S = s;
            H = heightM;
            Vx = speedMs;
            Theta = s.trimAngleDeg * Mathf.Deg2Rad;
        }

        public float Airspeed { get { float ax = Vx - WindX, ah = Vh - WindH; return Mathf.Sqrt(ax * ax + ah * ah); } }
        public float GammaAir { get { return Mathf.Atan2(Vh - WindH, Vx - WindX); } }
        public float AlphaDeg { get { return (Theta - GammaAir) * Mathf.Rad2Deg; } }

        public void Step(float dt, float pitchIn)
        {
            float ax = Vx - WindX, ah = Vh - WindH;
            float v = Mathf.Sqrt(ax * ax + ah * ah);
            float gamma = Mathf.Atan2(ah, ax);
            float alpha = (Theta - gamma) * Mathf.Rad2Deg;
            float cl, cd;
            AeroMath.Coefficients(S, alpha, GearDown, EngineFailed, Airbrake, out cl, out cd);
            float q = AeroMath.DynamicPressure(v);
            float lift = q * S.wingAreaM2 * cl, drag = q * S.wingAreaM2 * cd;
            float thrust = EngineFailed ? 0f : AeroMath.PropThrustN(Throttle, v, S);
            float fx = -lift * Mathf.Sin(gamma) - drag * Mathf.Cos(gamma) + thrust * Mathf.Cos(Theta);
            float fh = lift * Mathf.Cos(gamma) - drag * Mathf.Sin(gamma) + thrust * Mathf.Sin(Theta);

            var st = new HandlingState
            {
                airspeedMs = v, alphaDeg = alpha, betaRad = 0f,
                angularVelocityLocal = new Vector3(-Q, 0f, 0f),
                pitchIn = pitchIn, tail = 1f,
            };
            Vector3 acc = HandlingModel.AngularAcceleration(st, S);
            MaxStallDepth = Mathf.Max(MaxStallDepth, HandlingModel.StallDepth(alpha, S));

            // Euler semi-implicito (como o PhysX): velocidade primeiro, depois posicao.
            Vx += fx / S.massKg * dt;
            Vh += (fh / S.massKg - AeroMath.Gravity) * dt;
            X += Vx * dt;
            H += Vh * dt;
            Q += -acc.x * dt;
            Theta += Q * dt;
            Time += dt;
        }

        public void Run(float seconds, float dt, float pitchIn)
        {
            int n = Mathf.RoundToInt(seconds / dt);
            for (int i = 0; i < n; i++) Step(dt, pitchIn);
        }
    }
}
