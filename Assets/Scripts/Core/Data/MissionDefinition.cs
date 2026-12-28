using UnityEngine;

namespace Aviao.Data
{
    /// <summary>
    /// Arquivo de dados de uma fase (ScriptableObject): aviao, ponto de partida, falha,
    /// pista e tolerancias de pouso. Crie pelo menu "Aviao/Criar dados padrao".
    /// </summary>
    [CreateAssetMenu(fileName = "Missao", menuName = "Aviao/Definicao de Missao")]
    public class MissionDefinition : ScriptableObject
    {
        [Tooltip("Identificador unico (usado no salvamento). Nao mude depois de publicar.")]
        public string missionId = "fase01_falha_motor";
        public string displayName = "Falha de motor";
        [TextArea(3, 8)]
        public string briefing = "Voce esta a 250 m de altura, em aproximacao para a pista. "
            + "O motor vai falhar durante o voo. Mantenha a calma, planeie e pouse com seguranca.";

        [Tooltip("Aviao da fase. Vazio = usa o aviao ligado no AircraftController (ou o padrao).")]
        public AircraftDefinition aircraft;

        [Header("Ponto de partida")]
        public Vector3 startPosition = new Vector3(0f, 250f, -2600f);
        public Vector3 startEulerAngles = Vector3.zero;
        public float startSpeedKmh = 140f;
        [Range(0f, 1f)] public float startThrottle = 0.4f;

        [Header("Emergencia")]
        public FailureSpec failure = new FailureSpec();

        [Header("Pista e pouso")]
        public RunwaySpec runway = new RunwaySpec();
        public LandingTolerances landing = new LandingTolerances();
        [Tooltip("Area alternativa de pouso (desligada por padrao).")]
        public AlternateArea alternate = new AlternateArea();

        /// <summary>Rotacao inicial como Quaternion.</summary>
        public Quaternion StartRotation { get { return Quaternion.Euler(startEulerAngles); } }

        /// <summary>Corrige valores invalidos (chamado no Inspector e pelo MissionManager).</summary>
        public void Sanitize()
        {
            if (failure == null) failure = new FailureSpec();
            if (runway == null) runway = new RunwaySpec();
            if (landing == null) landing = new LandingTolerances();
            if (alternate == null) alternate = new AlternateArea();
            failure.Sanitize();
            runway.Sanitize();
            landing.Sanitize();
            if (startSpeedKmh < 0f) startSpeedKmh = 0f;
        }

        void OnValidate()
        {
            Sanitize();
        }

        /// <summary>Cria uma fase em memoria com os valores padrao (iguais aos do protótipo).</summary>
        public static MissionDefinition CreateDefault()
        {
            var m = CreateInstance<MissionDefinition>();
            m.hideFlags = HideFlags.DontSave;
            return m;
        }
    }
}
