using UnityEngine;
using Aviao.Damage;
using Aviao.Flight;

namespace Aviao.Audio
{
    /// <summary>
    /// Sons do aviao, todos GERADOS POR CODIGO (nenhum arquivo de terceiros): motor, vento, alarme de estol,
    /// alarme de falha de motor, rolagem na pista, toque, pedaco quebrando e explosao.
    /// </summary>
    public class AircraftAudio : MonoBehaviour
    {
        const int Rate = 44100;
        [Range(0f, 1f)] public float Volume = 0.8f;

        AircraftController _ac;
        DamageSystem _dmg;
        AudioSource _engine, _wind, _stall, _roll, _fx;
        AudioClip _failAlarm, _touch, _crack, _boom;
        bool _wasFailed, _turbine;

        void Start()
        {
            _ac = GetComponent<AircraftController>();
            _dmg = GetComponent<DamageSystem>();
            var rng = new System.Random(3);

            _turbine = _ac != null && _ac.Specs.turbine;
            _engine = Loop("Motor", _turbine ? Turbine(rng) : Engine(rng));
            _wind = Loop("Vento", Hiss(rng, 2f));
            _roll = Loop("Rolagem", Noise(rng, 1f, 0.03f));
            _stall = Loop("AlarmeEstol", Beeps(1f, 4, 720f, 0.5f));
            _fx = NewSource("Efeitos", null);

            _failAlarm = Beeps(1.5f, 3, 520f, 0.55f);
            _touch = Burst("Toque", rng, 0.45f, 0.06f, 70f, 9f);
            _crack = Burst("Quebra", rng, 0.5f, 0.45f, 140f, 8f);
            _boom = Burst("Explosao", rng, 2.5f, 0.08f, 42f, 2f);

            if (_ac != null) _ac.Touchdown += OnTouchdown;
            if (_dmg != null) { _dmg.PartDetached += OnPartDetached; _dmg.Destroyed += OnDestroyed; }
        }

        void OnDestroy()
        {
            if (_ac != null) _ac.Touchdown -= OnTouchdown;
            if (_dmg != null) { _dmg.PartDetached -= OnPartDetached; _dmg.Destroyed -= OnDestroyed; }
            AudioListener.pause = false;
        }

        void Update()
        {
            AudioListener.pause = Time.timeScale == 0f; // silencio com o menu aberto
            if (_ac == null || _engine == null) return;
            float k = 1f - Mathf.Exp(-6f * Time.deltaTime);
            bool destroyed = _dmg != null && _dmg.IsDestroyed;
            float speed = destroyed ? 0f : _ac.AirspeedKmh;

            // motor: tom e volume seguem a potencia; na falha ele "morre" em cerca de 1 s e fica mudo
            if (destroyed || _ac.EngineFailed)
            {
                // a turbina "desce o assobio" mais devagar que o motor a pistao
                _engine.pitch = Mathf.MoveTowards(_engine.pitch, 0.25f, Time.deltaTime * (_turbine ? 0.45f : 0.9f));
                _engine.volume = Mathf.MoveTowards(_engine.volume, 0f, Time.deltaTime * (destroyed ? 5f : _turbine ? 0.3f : 0.5f));
            }
            else
            {
                // turbina + helice de velocidade constante: o tom quase nao muda, o volume sim
                float pitch = _turbine ? 0.85f + 0.25f * _ac.Throttle : 0.7f + 0.65f * _ac.Throttle;
                _engine.pitch = Mathf.Lerp(_engine.pitch, pitch, k * 0.5f);
                _engine.volume = Mathf.Lerp(_engine.volume, (0.22f + 0.33f * _ac.Throttle) * Volume, k);
            }

            _wind.volume = Mathf.Lerp(_wind.volume, Mathf.Pow(Mathf.Clamp01(speed / 260f), 1.6f) * 0.32f * Volume, k);
            _wind.pitch = 0.8f + Mathf.Clamp01(speed / 260f) * 0.6f;

            bool rolling = !destroyed && _ac.IsGrounded && speed > 3f;
            _roll.volume = Mathf.Lerp(_roll.volume, rolling ? Mathf.Clamp01(speed / 120f) * 0.9f * Volume : 0f, k);

            bool stall = !destroyed && _ac.StallWarning; // buzina ANTES do estol, como a real
            _stall.volume = stall ? 0.35f * Volume : 0f;

            if (_ac.EngineFailed && !_wasFailed)
            {
                _fx.PlayOneShot(_failAlarm, 0.6f * Volume);
                if (!_turbine) StartCoroutine(Cough()); // turbina nao "engasga": so apaga
            }
            _wasFailed = _ac.EngineFailed;
        }

        // o motor "engasga" algumas vezes antes de morrer: deixa claro que parou
        System.Collections.IEnumerator Cough()
        {
            float wait = 0.05f;
            for (int i = 0; i < 4; i++)
            {
                yield return new WaitForSeconds(wait);
                _fx.PlayOneShot(_crack, (0.7f - i * 0.13f) * Volume);
                wait = 0.16f + i * 0.14f;
            }
        }

        void OnTouchdown(float sinkRate)
        {
            _fx.PlayOneShot(_touch, Mathf.Clamp(0.3f + sinkRate * 0.15f, 0.3f, 1f) * Volume);
        }

        void OnPartDetached(string part) { _fx.PlayOneShot(_crack, 0.8f * Volume); }

        void OnDestroyed() { _fx.PlayOneShot(_boom, Volume); }

        // ---------------------------------------------------------------- fontes e geracao

        AudioSource NewSource(string name, AudioClip clip)
        {
            var go = new GameObject("Som " + name);
            go.transform.SetParent(transform, false);
            var s = go.AddComponent<AudioSource>();
            s.clip = clip;
            s.playOnAwake = false;
            s.spatialBlend = 0f;
            return s;
        }

        AudioSource Loop(string name, AudioClip clip)
        {
            var s = NewSource(name, clip);
            s.loop = true;
            s.volume = 0f;
            s.Play();
            return s;
        }

        static AudioClip Clip(string name, float[] data)
        {
            var clip = AudioClip.Create(name, data.Length, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        // Motor a pistao: harmonicos de 70 Hz (numeros inteiros, o laco emenda sem estalo) + "batida".
        static AudioClip Engine(System.Random rng)
        {
            var d = new float[Rate];
            float low = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)Rate;
                float w = 2f * Mathf.PI * t;
                low += ((float)rng.NextDouble() * 2f - 1f - low) * 0.08f;
                float tone = 0.45f * Mathf.Sin(w * 70f) + 0.28f * Mathf.Sin(w * 140f + 1f)
                             + 0.16f * Mathf.Sin(w * 210f + 2f) + 0.10f * Mathf.Sin(w * 35f);
                float beat = 0.75f + 0.25f * Mathf.Sin(w * 23f);
                d[i] = Mathf.Clamp((tone + low * 0.8f) * beat * 0.7f, -1f, 1f);
            }
            return Clip("Motor", d);
        }

        // Turboelice: assobio agudo da turbina + zumbido das 5 pas (~165 Hz). Frequencias inteiras: o laco emenda.
        static AudioClip Turbine(System.Random rng)
        {
            var d = new float[Rate];
            float low = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)Rate;
                float w = 2f * Mathf.PI * t;
                low += ((float)rng.NextDouble() * 2f - 1f - low) * 0.05f;
                float prop = 0.34f * Mathf.Sin(w * 165f) + 0.22f * Mathf.Sin(w * 330f + 1f) + 0.12f * Mathf.Sin(w * 495f + 2f);
                float whine = 0.13f * Mathf.Sin(w * 1870f) + 0.07f * Mathf.Sin(w * 2630f + 1f) + 0.04f * Mathf.Sin(w * 3910f);
                d[i] = Mathf.Clamp((prop + whine + low * 0.7f) * 0.8f, -1f, 1f);
            }
            return Clip("Turbina", d);
        }

        // Ruido suavizado (vento e pneus); o fim e misturado com o comeco para emendar.
        static AudioClip Noise(System.Random rng, float seconds, float smooth)
        {
            int n = (int)(Rate * seconds), fade = Rate / 10;
            var raw = new float[n + fade];
            float low = 0f;
            for (int i = 0; i < raw.Length; i++)
            {
                low += ((float)rng.NextDouble() * 2f - 1f - low) * smooth;
                raw[i] = Mathf.Clamp(low * 2.5f, -1f, 1f);
            }
            var d = new float[n];
            System.Array.Copy(raw, d, n);
            for (int i = 0; i < fade; i++) d[i] = Mathf.Lerp(raw[n + i], raw[i], i / (float)fade);
            return Clip("Ruido", d);
        }

        // Vento em volta da cabine: so o "chiado" (sem graves, para nao parecer motor).
        static AudioClip Hiss(System.Random rng, float seconds)
        {
            int n = (int)(Rate * seconds);
            var d = new float[n];
            float low = 0f, soft = 0f;
            for (int i = 0; i < n; i++)
            {
                float white = (float)rng.NextDouble() * 2f - 1f;
                low += (white - low) * 0.12f;            // parte grave
                soft += (white - low - soft) * 0.45f;    // o resto, suavizado
                d[i] = Mathf.Clamp(soft * 0.9f, -1f, 1f);
            }
            return Clip("Vento", d);
        }

        static AudioClip Beeps(float seconds, int count, float hz, float duty)
        {
            var d = new float[(int)(Rate * seconds)];
            float period = seconds / count;
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)Rate, p = t % period;
                if (p >= period * duty) continue;
                float edge = Mathf.Clamp01(Mathf.Min(p, period * duty - p) * 200f);
                d[i] = (Mathf.Sin(2f * Mathf.PI * hz * t) * 0.7f + Mathf.Sin(2f * Mathf.PI * hz * 2f * t) * 0.2f) * edge;
            }
            return Clip("Alarme", d);
        }

        // Pancada: ruido + grave que caem rapido.
        static AudioClip Burst(string name, System.Random rng, float seconds, float smooth, float hz, float decay)
        {
            var d = new float[(int)(Rate * seconds)];
            float low = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)Rate;
                low += ((float)rng.NextDouble() * 2f - 1f - low) * smooth;
                float env = Mathf.Exp(-decay * t) * Mathf.Clamp01(t * 300f) * Mathf.Clamp01((seconds - t) * 20f);
                d[i] = Mathf.Clamp((low * 2.2f + Mathf.Sin(2f * Mathf.PI * hz * t) * 0.6f) * env, -1f, 1f);
            }
            return Clip(name, d);
        }
    }
}
