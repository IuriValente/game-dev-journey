using System.Collections.Generic;
using UnityEngine;

namespace Aviao.Data
{
    /// <summary>
    /// Dados de uma fase (um arquivo em Assets/Resources/Fases por fase). Todas rodam na mesma cena:
    /// o FaseDirector le este arquivo e monta a missao, a pista e o vento ao comecar o voo.
    /// </summary>
    [CreateAssetMenu(fileName = "Fase", menuName = "Aviao/Fase")]
    public class FaseConfig : ScriptableObject
    {
        [Tooltip("Posicao na sequencia (1 = primeira).")]
        public int order = 1;
        [Tooltip("Identificador usado no salvamento. Nao mude depois de publicar.")]
        public string id = "fase-1";
        public string displayName = "Fase";
        [TextArea(2, 4)] public string description = "";
        [Tooltip("0 = Guarani, 1 = Alvorada, 2 = Carcara (AircraftCatalog).")]
        [Range(0, 2)] public int aircraftModel = AircraftCatalog.HighWing;

        [Header("Ponto de partida")]
        public float startAltitude = 250f;
        public float startZ = -2600f;
        public float startSpeedKmh = 140f;
        [Range(0f, 1f)] public float startThrottle = 0.4f;

        [Header("Pane")]
        [Tooltip("Segundos de voo ate o motor falhar (antes disso a helice gira).")]
        public float failureSeconds = 10f;

        [Header("Pista")]
        public float runwayCenterZ = 0f;
        public float runwayLength = 1200f;
        public float runwayHalfWidth = 15f;

        [Header("Area alternativa")]
        public bool hasAlternate;
        public float alternateCenterX = 50f;
        public float alternateCenterZ = 0f;
        public float alternateLength = 900f;
        public float alternateHalfWidth = 15f;

        [Header("Vento e meta")]
        [Tooltip("Vento medio a 6 m (m/s). 0 = sem vento.")]
        public float windMs;
        [Tooltip("Nota minima, pousando, para liberar a proxima fase.")]
        public int passScore = 5000;

        /// <summary>Lista os valores invalidos (vazia = fase boa). Usada nos testes.</summary>
        public List<string> Problems()
        {
            var p = new List<string>();
            if (order < 1) p.Add("ordem menor que 1");
            if (string.IsNullOrEmpty(id)) p.Add("sem id");
            if (string.IsNullOrEmpty(displayName)) p.Add("sem nome");
            if (string.IsNullOrEmpty(description)) p.Add("sem descricao");
            if (aircraftModel < 0 || aircraftModel >= AircraftCatalog.Count) p.Add("aviao inexistente");
            else if (!(startSpeedKmh > AircraftCatalog.Create(aircraftModel).StallSpeedKmh)) p.Add("velocidade inicial abaixo do estol");
            if (!(startAltitude > 0f)) p.Add("altitude inicial");
            if (!(failureSeconds > 0f)) p.Add("tempo ate a pane deve ser maior que zero");
            if (!(runwayLength > 0f) || !(runwayHalfWidth > 0f)) p.Add("pista sem tamanho");
            if (!(startZ < runwayCenterZ - runwayLength / 2f)) p.Add("comeca depois do inicio da pista");
            if (hasAlternate && (!(alternateLength > 0f) || !(alternateHalfWidth > 0f))) p.Add("area alternativa sem tamanho");
            if (hasAlternate && Mathf.Abs(alternateCenterX) - alternateHalfWidth <= runwayHalfWidth) p.Add("area alternativa em cima da pista");
            if (!(windMs >= 0f)) p.Add("vento negativo");
            if (passScore < 0 || passScore > 10000) p.Add("meta fora de 0 a 10000");
            return p;
        }

        /// <summary>Monta a missao desta fase em memoria (o MissionManager ja sabe jogar uma missao).</summary>
        public MissionDefinition ToMission()
        {
            var m = MissionDefinition.CreateDefault();
            m.missionId = id;
            m.displayName = displayName;
            m.briefing = description;
            m.startPosition = new Vector3(0f, startAltitude, startZ);
            m.startSpeedKmh = startSpeedKmh;
            m.startThrottle = startThrottle;
            m.failure.type = FailureType.EngineFailure;
            m.failure.timing = FailureTiming.AfterSeconds;
            m.failure.seconds = failureSeconds;
            m.runway.halfWidth = runwayHalfWidth;
            m.runway.startZ = runwayCenterZ - runwayLength / 2f;
            m.runway.endZ = runwayCenterZ + runwayLength / 2f;
            m.alternate.enabled = hasAlternate;
            m.alternate.centerX = alternateCenterX;
            m.alternate.halfWidth = alternateHalfWidth;
            m.alternate.startZ = alternateCenterZ - alternateLength / 2f;
            m.alternate.endZ = alternateCenterZ + alternateLength / 2f;
            return m;
        }
    }
}
