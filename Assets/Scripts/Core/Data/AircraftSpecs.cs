using System;
using UnityEngine;

namespace Aviao.Data
{
    /// <summary>
    /// Todos os numeros de voo de um aviao (C# puro, sem cena). Os valores iniciais abaixo
    /// sao os do Guarani G-180, calibrados pela ficha docs/arte/avioes/aviao-01.md (secao 6).
    /// As fichas dos outros avioes (asa alta e Carcara X-9) ficam em AircraftCatalog.cs.
    /// A origem de cada numero (manual, calculo ou estimativa) esta em docs/fisica-voo.md.
    /// Unidades: metros, quilogramas, segundos, graus. Comandos em graus/s.
    ///
    /// AJUSTE DOS COMANDOS: tudo fica nas secoes "Comandos em voo", "Estol" e "Freio aereo" abaixo.
    /// </summary>
    [Serializable]
    public class AircraftSpecs
    {
        [Header("Massa e geometria")]
        [Tooltip("Massa do aviao (kg). Ficha: 1.000 kg (vazio + 2 pessoas + meio tanque).")]
        public float massKg = 1000f;
        [Tooltip("Area total das asas (m2). Mais area = mais sustentacao. Manual: 15,8.")]
        public float wingAreaM2 = 15.8f;
        [Tooltip("Distancia do centro de cada asa ao eixo do aviao (m).")]
        public float wingCenterOffset = 2.7f;
        [Tooltip("Area lateral do leme/deriva (m2).")]
        public float sideForceArea = 3f;
        public Vector3 centerOfMass = Vector3.zero;
        [Tooltip("Inercia (kg.m2): x = arfagem, y = guinada, z = rolagem. Ficha (EST.): 1.800 / 2.700 / 1.300.")]
        public Vector3 inertia = new Vector3(1800f, 2700f, 1300f);

        [Header("Aerodinamica")]
        [Tooltip("Sustentacao maxima da asa (CL). Define a velocidade de estol. Ficha: 1,6 (flaps recolhidos).")]
        public float maxLiftCoefficient = 1.6f;
        [Tooltip("Angulo de ataque do estol (graus).")]
        public float stallAngleDeg = 15f;
        [Tooltip("Arrasto basico com o trem recolhido. Com trem: 0,027 + 0,007 = 0,034 (ficha).")]
        public float parasiteDrag = 0.027f;
        [Tooltip("Arrasto extra com o trem de pouso baixado.")]
        public float gearDragIncrement = 0.007f;
        [Tooltip("Arrasto extra da helice em molinete (motor falhou). Ficha: +0,012.")]
        public float windmillDragIncrement = 0.012f;
        [Tooltip("Quanto a sustentacao aumenta o arrasto: k = 1/(pi x e x AR). Ficha: 0,057.")]
        public float inducedDragFactor = 0.057f;
        [Tooltip("Angulo de ataque com o manche solto (graus). 7,1 = o aviao 'fica sozinho' no melhor planeio (36,5 m/s).")]
        public float trimAngleDeg = 7.1f;
        [Tooltip("Velocidade de referencia dos comandos (m/s). 51,4 m/s = 100 kt, onde a ficha da a taxa de rolagem.")]
        public float referenceSpeedMs = 51.4f;

        [Header("Motor e helice (passo fixo)")]
        [Tooltip("Potencia maxima do motor (W). Manual: 180 hp = 134 kW.")]
        public float maxEnginePowerW = 134000f;
        [Tooltip("Empuxo maximo com o aviao parado (N). Ficha (EST.): 2.900.")]
        public float maxStaticThrustN = 2900f;
        [Tooltip("Velocidade com que a manete sobe/desce (1/s).")]
        public float throttleRate = 0.5f;
        [Tooltip("Eficiencia da helice em baixa velocidade (0 a 1).")]
        public float propEfficiencyLow = 0.58f;
        [Tooltip("Velocidade (m/s) da eficiencia baixa.")]
        public float propEfficiencyLowSpeedMs = 38f;
        [Tooltip("Eficiencia da helice em cruzeiro (0 a 1).")]
        public float propEfficiencyHigh = 0.8f;
        [Tooltip("Velocidade (m/s) da eficiencia de cruzeiro.")]
        public float propEfficiencyHighSpeedMs = 60f;

        // ---------------- COMANDOS: o lugar unico de ajuste ----------------
        [Header("Comandos em voo (ajuste aqui)")]
        [Tooltip("Taxa de rolagem (graus/s) com aileron todo, na velocidade de referencia. Ficha: 25 a 30 a 100 kt. Cresce/diminui junto com a velocidade.")]
        public float maxRollRate = 28f;
        [Tooltip("Rapidez com que a rolagem chega na taxa pedida (1/s), na velocidade de referencia. 3,3 = ~0,3 s. Menor = mais 'pesado'.")]
        public float rollResponse = 3.3f;
        [Tooltip("Angulo de ataque pedido com o manche TODO para tras (graus). Bem acima do estol: em baixa velocidade, puxar tudo estola o aviao. Em alta velocidade vale o limite de 'Protecao de estol'.")]
        public float stickMaxAlphaDeg = 22f;
        [Tooltip("Angulo de ataque pedido com o manche TODO para frente (graus).")]
        public float stickMinAlphaDeg = -6f;
        [Tooltip("Rigidez do nariz (1/s2) na velocidade de referencia: quanto o aviao 'quer' voltar ao angulo pedido. Cresce com o quadrado da velocidade. 25 = oscilacao curta de ~5 rad/s a 100 kt (tipico de monomotor leve).")]
        public float pitchStability = 25f;
        [Tooltip("Amortecimento do nariz (1/s) na velocidade de referencia. Somado ao da propria asa, assenta em ~1 s.")]
        public float pitchDamping = 4.5f;
        [Tooltip("Rigidez de cata-vento (1/s2): o nariz se alinha com o vento relativo.")]
        public float yawStability = 6f;
        [Tooltip("Amortecimento da guinada (1/s) na velocidade de referencia.")]
        public float yawDamping = 2.5f;
        [Tooltip("Derrapagem (graus) com o leme todo, em equilibrio. Leme pede derrapagem, nao giro.")]
        public float rudderMaxSideslipDeg = 11f;
        [Tooltip("Efeito diedro (1/s2 por rad de derrapagem): a asa baixa so volta se o aviao derrapar. Nao nivela sozinho.")]
        public float dihedralEffect = 1.5f;
        [Tooltip("Ajuda ARTIFICIAL para nivelar as asas. 0 = real (aviao nao nivela sozinho). O protótipo usava 0,6.")]
        public float autoLevel = 0f;

        [Header("Estol")]
        [Tooltip("Quantos graus acima do angulo de estol o estol fica 'completo' (efeitos em 100%).")]
        public float stallDepthRangeDeg = 5f;
        [Tooltip("Queda do nariz no estol (rad/s2 com estol completo).")]
        public float stallPitchBreak = 2f;
        [Tooltip("Aileron no estol completo: 1 = normal, 0 = nao faz nada, negativo = REVERTE (tentar levantar a asa com aileron aprofunda o estol). Guarani: 0,1.")]
        public float stallAileronFactor = 0.1f;
        [Tooltip("Queda de asa no estol (rad/s2, 2 graus depois do estol). Lado: o da derrapagem/leme, da rajada ou do torque da helice.")]
        public float wingDropAccel = 2.0f;
        [Tooltip("Lado preferido da queda de asa sem derrapagem nem rajada (-1 a 1). Negativo = asa esquerda (torque da helice).")]
        public float stallWingDropBias = -0.3f;
        [Tooltip("Aviso de estol (buzina/luz) quantos graus ANTES do angulo de estol. 3 graus ~ 5 a 8 kt antes, como a buzina real.")]
        public float stallWarningMarginDeg = 3f;
        [Tooltip("Quanto do amortecimento de rolagem some com a asa estolada (0 a 1). A asa que desce estola mais e 'puxa' o giro.")]
        public float stallRollDampingLoss = 0.8f;

        [Header("Protecao de estol em alta velocidade (AJUDA ao jogador)")]
        [Tooltip("1 = ligada: rapido, o manche todo atras para um pouco antes do estol. 0 = desligada (como no aviao real: puxar tudo estola em qualquer velocidade).")]
        [Range(0f, 1f)] public float stallLimiterStrength = 1f;
        [Tooltip("Quantos graus antes do angulo de estol o manche para. Menor que stallWarningMarginDeg = a buzina ainda toca.")]
        public float stallLimiterMarginDeg = 1.5f;
        [Tooltip("Ate esta velocidade (x velocidade de estol) nao ha protecao: puxar tudo estola.")]
        public float stallLimiterOffSpeedRatio = 1.1f;
        [Tooltip("A partir desta velocidade (x velocidade de estol) a protecao vale inteira. Entre as duas, transicao suave.")]
        public float stallLimiterFullSpeedRatio = 1.3f;

        [Header("Parafuso (spin)")]
        [Tooltip("Taxa de giro do parafuso desenvolvido (graus/s). 150 = uma volta a cada 2,4 s.")]
        public float spinRateDegS = 150f;
        [Tooltip("Forca da autorrotacao (1/s): estolado, o giro se alimenta sozinho. Maior = entra mais facil e sai mais dificil.")]
        public float spinAutorotation = 5f;
        [Tooltip("Quanto o profundor perde no parafuso (0 a 1). 0,85 = soltar o manche nao tira o aviao do parafuso; precisa do leme contrario antes.")]
        public float spinElevatorBlanking = 0.85f;
        [Tooltip("Angulo de ataque que o giro segura no parafuso desenvolvido (graus).")]
        public float spinAlphaDeg = 45f;
        [Tooltip("Forca do leme contra (ou a favor) do giro no parafuso (rad/s2). E o comando que tira o aviao do parafuso.")]
        public float spinRudderPower = 1.8f;
        [Tooltip("Rapidez com que o giro passa a ser em torno da trajetoria no parafuso (1/s).")]
        public float spinAxisLock = 4f;

        [Header("Freio aereo (botao F / L1)")]
        [Tooltip("Arrasto extra com o freio aereo todo aberto. 0,07 ~ dobra a razao de descida no planeio.")]
        public float airbrakeDragIncrement = 0.07f;
        [Tooltip("Sustentacao que sobra com o freio aberto (0,97 = perde 3%, estol ~1,5% mais rapido).")]
        public float airbrakeLiftFactor = 0.97f;
        [Tooltip("Tempo (s) para o freio aereo abrir ou fechar por completo.")]
        public float airbrakeDeployTime = 1.5f;

        [Header("Solo (roda do nariz e rotacao: como no protótipo)")]
        [Tooltip("Taxa maxima de arfagem no chao (graus/s).")]
        public float maxPitchRate = 40f;
        [Tooltip("Taxa maxima de curva no chao (roda do nariz) (graus/s).")]
        public float maxYawRate = 25f;
        [Tooltip("Rapidez de resposta dos comandos no chao (1/s).")]
        public float rateResponse = 3.5f;
        [Tooltip("Velocidade (m/s) em que os comandos no chao respondem 100% (valor do protótipo).")]
        public float groundControlReferenceSpeedMs = 40f;
        public float lateralGrip = 4f;
        public float maxLateralAccel = 10f;

        [Header("Rodas, freios e trem")]
        [Tooltip("Atrito de rolagem (sem freio). 0,02 = asfalto (valor classico de livro-texto).")]
        public float rollingFrictionCoefficient = 0.02f;
        [Tooltip("Atrito EFETIVO do freio todo apertado, somado ao de rolagem. Multiplica o peso que esta nas rodas " +
                 "(peso - sustentacao): logo apos o toque a asa ainda sustenta e o freio 'pega' pouco. " +
                 "Guarani: 0,07, calibrado para a corrida de pouso do manual (280 m).")]
        public float brakeFrictionCoefficient = 0.07f;
        [Tooltip("Reforco de JOGO no freio de roda. 1 = igual ao manual; 1,7 = freia 70% mais forte que o aviao real.")]
        public float brakeGameBoost = 1.7f;
        [Tooltip("Trem recolhivel? Falso = trem fixo (o botao do trem nao faz nada, como no aviao real).")]
        public bool retractableGear = false;

        [Header("Velocidades de referencia (km/h) para HUD e briefing")]
        [Tooltip("Velocidade de aproximacao para o pouso.")]
        public float approachSpeedKmh = 130f;
        [Tooltip("Velocidade de melhor planeio (motor parado).")]
        public float bestGlideSpeedKmh = 140f;

        // ------------------------------------------------------------------
        // CAMPOS DE DADOS REAIS (SI). Corda e Oswald sao so informativos;
        // flaps, efeito solo e molinete sao usados no voo.
        // ------------------------------------------------------------------
        [Header("Asa - dados reais")]
        [Tooltip("Corda media da asa (m). 0 = nao informado.")]
        public float wingChordM = 0f;
        [Tooltip("Alongamento da asa (envergadura^2 / area). Ficha: 7,4. Usado para a envergadura (filtro de rajadas).")]
        public float aspectRatio = 7.4f;
        [Tooltip("Fator de eficiencia de Oswald (0 a 1). 0 = nao informado; o voo atual usa 'inducedDragFactor'.")]
        public float oswaldEfficiency = 0f;

        [Header("Flaps")]
        [Tooltip("Estagios de flap, do menor para o maior, sem contar 'recolhido'. Vazio = aviao sem flaps. Contas em FlapSystem.cs.")]
        public FlapStage[] flaps = new FlapStage[0];
        [Tooltip("Tempo (s) para o flap ir de recolhido ao ultimo estagio.")]
        public float flapTravelSeconds = 5f;
        /// <summary>Sustentacao (CL) que o flap soma com angulo de ataque zero. Calculado por FlapModel; 0 na ficha limpa.</summary>
        [NonSerialized] public float flapLiftOffset;

        [Header("Helice em molinete - ajuste fino")]
        [Tooltip("Arrasto extra da helice em molinete com motor parado, como multiplicador de 'windmillDragIncrement'. 1 = neutro.")]
        public float windmillDragMultiplier = 1f;

        [Header("Velocidades de referencia reais (km/h) - informativas, 0 = nao informado")]
        public float vsoKmh = 0f;   // estol com flaps e trem abaixados
        public float vs1Kmh = 0f;   // estol limpo
        public float vxKmh = 0f;    // melhor angulo de subida
        public float vyKmh = 0f;    // melhor razao de subida
        public float vfeKmh = 0f;   // maxima com flaps estendidos (1o estagio)
        public float vnoKmh = 0f;   // maxima em ar turbulento (estrutural normal)
        public float vneKmh = 0f;   // nunca exceder
        public float vrefKmh = 0f;  // velocidade de referencia no pouso

        [Header("Motor e estrutura")]
        public bool turbine = false;          // turboelice (muda o som)
        [Tooltip("Fator de carga maximo (g) positivo e negativo. 0 = sem limite no jogo.")]
        public float gLimitPositive = 0f;
        public float gLimitNegative = 0f;     // em modulo: 3,5 = -3,5 g

        [Header("Efeito solo (formula de McCormick)")]
        [Tooltip("Quanto da formula de McCormick vale: 1 = fisica completa (o aviao 'flutua' perto do chao), 0 = desligado.")]
        [Range(0f, 1f)] public float groundEffectStrength = 1f;
        [Tooltip("Altura (em envergaduras) a partir da qual o efeito solo e ignorado (la ele ja e < 0,5%).")]
        public float groundEffectHeightSpans = 1f;
        [Tooltip("Altura da asa em relacao ao centro de massa (m). Asa baixa: negativo; asa alta: positivo. " +
                 "Guarani: asa a 0,9 m do chao com as rodas a 1,12 m abaixo do centro = -0,22.")]
        public float wingHeightAboveCgM = -0.22f;

        /// <summary>
        /// Corrige valores que quebrariam a fisica (divisao por zero = NaN e o aviao "explode").
        /// Valores validos (inclusive os padroes) nao sao alterados. Chamado pelo OnValidate do
        /// AircraftDefinition e pelo AircraftController ao aplicar os dados.
        /// </summary>
        public void Sanitize()
        {
            massKg = AtLeast(massKg, 1f);
            wingAreaM2 = AtLeast(wingAreaM2, 0.1f);
            maxLiftCoefficient = AtLeast(maxLiftCoefficient, 0.1f);
            // Entre 1 e 24 graus: a curva de sustentacao divide por stallAngle e por (25 - stallAngle).
            stallAngleDeg = AtLeast(stallAngleDeg, 1f);
            if (stallAngleDeg > 24f) stallAngleDeg = 24f;
            referenceSpeedMs = AtLeast(referenceSpeedMs, 1f);
            groundControlReferenceSpeedMs = AtLeast(groundControlReferenceSpeedMs, 1f);
            inertia = new Vector3(AtLeast(inertia.x, 1f), AtLeast(inertia.y, 1f), AtLeast(inertia.z, 1f));
            stallDepthRangeDeg = AtLeast(stallDepthRangeDeg, 0.5f);
            airbrakeDeployTime = AtLeast(airbrakeDeployTime, 0.05f);
            airbrakeLiftFactor = Mathf.Clamp(float.IsNaN(airbrakeLiftFactor) ? 1f : airbrakeLiftFactor, 0.1f, 1f);
            airbrakeDragIncrement = AtLeast(airbrakeDragIncrement, 0f);
            stallAileronFactor = Mathf.Clamp(float.IsNaN(stallAileronFactor) ? 1f : stallAileronFactor, -1f, 1f);
            stallWingDropBias = Mathf.Clamp(float.IsNaN(stallWingDropBias) ? 0f : stallWingDropBias, -1f, 1f);
            stallWarningMarginDeg = Mathf.Clamp(float.IsNaN(stallWarningMarginDeg) ? 0f : stallWarningMarginDeg, 0f, 10f);
            stallRollDampingLoss = Mathf.Clamp01(float.IsNaN(stallRollDampingLoss) ? 0f : stallRollDampingLoss);
            stallLimiterStrength = Mathf.Clamp01(float.IsNaN(stallLimiterStrength) ? 0f : stallLimiterStrength);
            stallLimiterMarginDeg = Mathf.Clamp(float.IsNaN(stallLimiterMarginDeg) ? 0f : stallLimiterMarginDeg, 0f, 10f);
            stallLimiterOffSpeedRatio = AtLeast(stallLimiterOffSpeedRatio, 0f);
            stallLimiterFullSpeedRatio = AtLeast(stallLimiterFullSpeedRatio, stallLimiterOffSpeedRatio + 0.01f);
            spinRateDegS = AtLeast(spinRateDegS, 10f);
            spinAutorotation = AtLeast(spinAutorotation, 0f);
            spinElevatorBlanking = Mathf.Clamp01(float.IsNaN(spinElevatorBlanking) ? 0f : spinElevatorBlanking);
            spinAlphaDeg = Mathf.Clamp(float.IsNaN(spinAlphaDeg) ? 30f : spinAlphaDeg, 0f, 80f);
            spinRudderPower = AtLeast(spinRudderPower, 0f);
            spinAxisLock = AtLeast(spinAxisLock, 0f);
            wingDropAccel = AtLeast(wingDropAccel, 0f);
            propEfficiencyLow = Mathf.Clamp01(float.IsNaN(propEfficiencyLow) ? 0f : propEfficiencyLow);
            propEfficiencyHigh = Mathf.Clamp01(float.IsNaN(propEfficiencyHigh) ? 0f : propEfficiencyHigh);
            if (stickMaxAlphaDeg < stickMinAlphaDeg) stickMaxAlphaDeg = stickMinAlphaDeg;
            SanitizeFlaps();
            rollingFrictionCoefficient = Mathf.Clamp(float.IsNaN(rollingFrictionCoefficient) ? 0f : rollingFrictionCoefficient, 0f, 1f);
            brakeGameBoost = Mathf.Clamp(float.IsNaN(brakeGameBoost) ? 1f : brakeGameBoost, 0f, 3f);
            brakeFrictionCoefficient = Mathf.Clamp(float.IsNaN(brakeFrictionCoefficient) ? 0f : brakeFrictionCoefficient, 0f, 1f);
            groundEffectStrength = Mathf.Clamp01(float.IsNaN(groundEffectStrength) ? 0f : groundEffectStrength);
            groundEffectHeightSpans = AtLeast(groundEffectHeightSpans, 0.1f);
            if (float.IsNaN(wingHeightAboveCgM)) wingHeightAboveCgM = 0f;
            maxEnginePowerW = AtLeast(maxEnginePowerW, 0f);
            maxStaticThrustN = AtLeast(maxStaticThrustN, 0f);
        }

        void SanitizeFlaps()
        {
            if (flaps == null) flaps = new FlapStage[0];
            flapTravelSeconds = AtLeast(flapTravelSeconds, 0.05f);
            float lastAngle = 0f;
            for (int i = 0; i < flaps.Length; i++)
            {
                FlapStage f = flaps[i];
                f.angleDeg = AtLeast(f.angleDeg, lastAngle + 0.1f); // sempre crescente
                f.maxLiftCoefficient = AtLeast(f.maxLiftCoefficient, maxLiftCoefficient);
                f.dragIncrement = AtLeast(f.dragIncrement, 0f);
                f.stallAngleDropDeg = AtLeast(f.stallAngleDropDeg, 0f);
                if (float.IsNaN(f.trimShiftDeg)) f.trimShiftDeg = 0f;
                f.maxSpeedKmh = AtLeast(f.maxSpeedKmh, 0f);
                flaps[i] = f;
                lastAngle = f.angleDeg;
            }
        }

        /// <summary>Copia desta ficha (a lista de estagios de flap e compartilhada).</summary>
        public AircraftSpecs Clone() { return (AircraftSpecs)MemberwiseClone(); }

        static float AtLeast(float v, float min)
        {
            return float.IsNaN(v) || v < min ? min : v;
        }

        /// <summary>Velocidade de estol (m/s) calculada com a massa, a area e o CL maximo.</summary>
        public float StallSpeedMs
        {
            get { return Flight.AeroMath.StallSpeedFor(massKg * Flight.AeroMath.Gravity, wingAreaM2, maxLiftCoefficient); }
        }

        /// <summary>Envergadura (m): raiz(alongamento x area). Sem alongamento, estima pelo braco da asa.</summary>
        public float WingSpanM
        {
            get { return aspectRatio > 0f ? Mathf.Sqrt(aspectRatio * wingAreaM2) : 4f * Mathf.Max(wingCenterOffset, 0.5f); }
        }

        /// <summary>Velocidade de estol em km/h (para mostrar ao jogador).</summary>
        public float StallSpeedKmh { get { return Flight.AeroMath.MsToKmh(StallSpeedMs); } }

        /// <summary>
        /// Velocidade (m/s) em que o aviao "fica sozinho" com o manche solto (angulo de trimagem), em voo nivelado
        /// ou planeio raso. Cada ficha escolhe a trimagem para ser a velocidade de melhor planeio.
        /// </summary>
        public float TrimSpeedMs
        {
            get
            {
                float cl = Mathf.Max(Flight.AeroMath.LiftCoefficient(trimAngleDeg, this), 0.05f);
                return Flight.AeroMath.StallSpeedFor(massKg * Flight.AeroMath.Gravity, wingAreaM2, cl);
            }
        }
    }
}
