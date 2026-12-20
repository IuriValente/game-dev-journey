namespace Aviao.Scoring
{
    /// <summary>Uma penalidade aplicada (para a tela final).</summary>
    public class PenaltyRecord
    {
        public PenaltyType Type;
        public int Points;      // pontos descontados (positivo)
        public float Time;      // relogio do ScoreSystem quando ocorreu
        public float Value;     // valor de entrada (ex.: % de dano)
        public string Description;

        public PenaltyRecord(PenaltyType type, int points, float time, float value, string description)
        {
            Type = type; Points = points; Time = time; Value = value; Description = description;
        }
    }
}
