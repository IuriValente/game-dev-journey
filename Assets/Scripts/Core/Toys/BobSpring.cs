using UnityEngine;

namespace Aviao.Toys
{
    /// <summary>
    /// Mola amortecida em dois eixos (x = para a direita, y = para a frente), em graus.
    /// E o balanco dos bonecos da cabine. Passos pequenos para nao "explodir" com quadros lentos.
    /// </summary>
    public struct BobSpring
    {
        public Vector2 Angle, Velocity;

        public void Step(Vector2 target, float hz, float damping, float maxDeg, float dt)
        {
            float w = 2f * Mathf.PI * hz;
            dt = Mathf.Min(dt, 0.1f);
            while (dt > 0f)
            {
                float h = Mathf.Min(dt, 1f / 120f);
                Velocity += (-(w * w) * (Angle - target) - 2f * damping * w * Velocity) * h;
                Angle += Velocity * h;
                if (Angle.magnitude > maxDeg) { Angle = Angle.normalized * maxDeg; Velocity *= 0.5f; }
                dt -= h;
            }
        }

        /// <summary>Inclinacao (graus) para onde a "gravidade sentida" na cabine empurra o peso.</summary>
        public static Vector2 Lean(Vector3 feltGravityLocal)
        {
            float down = Mathf.Max(1f, -feltGravityLocal.y);
            return new Vector2(Mathf.Atan2(feltGravityLocal.x, down), Mathf.Atan2(feltGravityLocal.z, down)) * Mathf.Rad2Deg;
        }
    }
}
