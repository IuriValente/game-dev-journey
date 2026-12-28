using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Aviao.Gameplay
{
    /// <summary>
    /// Visual de dia claro (imagem de referencia em docs/arte/referencia): sol alto, ceu azul, nuvens em
    /// blocos grandes e pouca neblina. Aplicado ao iniciar o jogo, sem mexer na cena nem nos materiais salvos:
    /// para voltar ao fim de tarde, basta desativar este componente.
    /// </summary>
    public class DayLook : MonoBehaviour
    {
        Material _sky;
        VolumeProfile _profile;

        void Start()
        {
            var sun = RenderSettings.sun;
            if (sun != null)
            {
                sun.transform.rotation = Quaternion.Euler(42f, -40f, 0f);
                sun.color = new Color(1f, 0.95f, 0.85f);
                sun.intensity = 1.8f;
                sun.shadowStrength = 0.75f;
            }

            if (RenderSettings.skybox != null)
            {
                _sky = new Material(RenderSettings.skybox); // copia: o arquivo do material nao muda
                _sky.SetColor("_Zenite", new Color(0.24f, 0.52f, 0.86f));
                _sky.SetColor("_Horizonte", new Color(0.82f, 0.90f, 0.95f));
                _sky.SetColor("_Solo", new Color(0.55f, 0.66f, 0.55f));
                _sky.SetColor("_CorSol", new Color(1f, 0.92f, 0.70f));
                _sky.SetColor("_CorNuvem", new Color(1f, 0.98f, 0.95f));
                _sky.SetFloat("_Cobertura", 0.46f);
                _sky.SetFloat("_Bloco", 8f);
                if (sun != null)
                {
                    Vector3 d = new Vector3(0.75f, 0.45f, 0.45f).normalized;
                    _sky.SetVector("_DirSol", new Vector4(d.x, d.y, d.z, 0f));
                }
                RenderSettings.skybox = _sky;
            }

            RenderSettings.ambientSkyColor = new Color(0.62f, 0.74f, 0.92f);
            RenderSettings.ambientEquatorColor = new Color(0.68f, 0.72f, 0.70f);
            RenderSettings.ambientGroundColor = new Color(0.34f, 0.36f, 0.24f);
            RenderSettings.fogColor = new Color(0.74f, 0.84f, 0.90f);
            RenderSettings.fogDensity = 0.00020f;

            // Volume com prioridade acima do global: tira o tom alaranjado sem alterar o perfil salvo.
            var volume = gameObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 10f;
            _profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var wb = _profile.Add<WhiteBalance>();
            wb.temperature.Override(0f);
            var color = _profile.Add<ColorAdjustments>();
            color.postExposure.Override(0.2f);
            color.contrast.Override(8f);
            color.saturation.Override(18f);
            var vignette = _profile.Add<Vignette>();
            vignette.intensity.Override(0.12f);
            volume.sharedProfile = _profile;
        }

        void OnDestroy()
        {
            if (_sky != null) Destroy(_sky);
            if (_profile != null) Destroy(_profile);
        }
    }
}
