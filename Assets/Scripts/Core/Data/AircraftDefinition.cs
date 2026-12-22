using UnityEngine;

namespace Aviao.Data
{
    /// <summary>
    /// Arquivo de dados de um aviao (ScriptableObject). Crie em Assets/Data pelo menu
    /// "Aviao/Criar dados padrao" e ajuste os numeros no Inspector, sem programar.
    /// </summary>
    [CreateAssetMenu(fileName = "Aviao", menuName = "Aviao/Definicao de Aviao")]
    public class AircraftDefinition : ScriptableObject
    {
        [Tooltip("Nome mostrado no briefing e no HUD.")]
        public string displayName = "Monomotor Leve";

        [Tooltip("Parametros de voo.")]
        public AircraftSpecs specs = new AircraftSpecs();

        void OnValidate()
        {
            if (specs == null) specs = new AircraftSpecs();
            specs.Sanitize();
        }

        /// <summary>Cria um aviao em memoria com os valores padrao (iguais aos do protótipo).</summary>
        public static AircraftDefinition CreateDefault()
        {
            var d = CreateInstance<AircraftDefinition>();
            d.hideFlags = HideFlags.DontSave;
            return d;
        }
    }
}
