using UnityEngine;

namespace Aviao.Data
{
    /// <summary>
    /// As fichas de voo dos tres avioes do jogo (C# puro). Cada uma vem de dados publicados pelo
    /// fabricante do aviao real de referencia (manual/POH, site oficial) e, quando nao ha dado oficial,
    /// de fonte secundaria ou estimativa. Origem e confianca de cada numero: docs/fisica-voo.md, secao 6.
    /// Os nomes do jogo sao originais; os avioes reais so servem de referencia de numeros.
    /// Indices iguais aos do menu (PlaneSelector): 0 = Guarani, 1 = asa alta, 2 = Carcara.
    /// </summary>
    public static class AircraftCatalog
    {
        public const int Guarani = 0;
        public const int HighWing = 1;
        public const int Carcara = 2;
        public const int Count = 3;

        /// <summary>Nomes mostrados no jogo (originais, sem marcas).</summary>
        public static readonly string[] DisplayNames = { "Guarani G-180", "Alvorada A-160", "Carcará X-9" };

        /// <summary>Nome do aviao do indice (indices fora da faixa viram o mais proximo).</summary>
        public static string DisplayName(int model)
        {
            return DisplayNames[Mathf.Clamp(model, 0, Count - 1)];
        }

        /// <summary>Ficha nova (copia propria, pode ser alterada sem afetar as outras) ja conferida por Sanitize.</summary>
        public static AircraftSpecs Create(int model)
        {
            AircraftSpecs s;
            switch (Mathf.Clamp(model, 0, Count - 1))
            {
                case HighWing: s = CreateHighWing(); break;
                case Carcara: s = CreateCarcara(); break;
                default: s = CreateGuarani(); break;
            }
            s.Sanitize();
            return s;
        }

        // ------------------------------------------------------------------------------------------------
        // 0) Guarani G-180. Referencia: Piper PA-28-181 Archer (Embraer EMB-712 Tupi). Os valores padrao de
        //    AircraftSpecs ja sao os dele (ficha docs/arte/avioes/aviao-01.md); aqui so as velocidades informativas.
        // ------------------------------------------------------------------------------------------------
        static AircraftSpecs CreateGuarani()
        {
            var s = new AircraftSpecs();
            s.vsoKmh = 81f;    // CALC (45 KIAS no peso maximo)
            s.vs1Kmh = 90f;    // CALC (50 KIAS no peso maximo)
            s.vxKmh = 115f;    // MAN 64 KIAS x 0,93
            s.vyKmh = 131f;    // MAN 76 KIAS x 0,93
            s.vfeKmh = 189f;   // MAN 102 KIAS
            s.vnoKmh = 232f;   // MAN 125 KIAS
            s.vneKmh = 285f;   // MAN 154 KIAS
            s.vrefKmh = 119f;  // EST.
            s.approachSpeedKmh = 130f;
            s.bestGlideSpeedKmh = 131f;
            s.airbrakeDragIncrement = 0.18f;  // escolha de jogo (mais forte que o valor de catalogo, 0,07)

            // Flaps: alavanca MANUAL entre os bancos (rapida: o aviao "pula"), 4 posicoes, um limite so de velocidade.
            // Angulos, 102 KIAS: MAN. CL e arrasto: ficha 6.2 (o CL 2,0 vem do estol de 45 KIAS). Angulo de estol e trimagem: EST.
            s.flaps = new[]
            {
                new FlapStage(10f, 1.75f, 0.008f, 0.5f, -0.3f, 189f),
                new FlapStage(25f, 1.90f, 0.025f, 1.2f, -0.9f, 189f),
                new FlapStage(40f, 2.00f, 0.055f, 2.0f, -1.7f, 189f),
            };
            s.flapTravelSeconds = 1.5f;       // EST. (puxada de mao)
            return s;
        }

        // ------------------------------------------------------------------------------------------------
        // 1) Alvorada A-160 (asa alta). Referencia da classe: Cessna 172S Skyhawk (Textron Aviation).
        //    FAB = site do fabricante (cessna.txtav.com); POH = manual 172S; EST. = estimativa.
        // ------------------------------------------------------------------------------------------------
        static AircraftSpecs CreateHighWing()
        {
            var s = new AircraftSpecs();
            // Massa e geometria
            s.massKg = 1050f;                 // EST.: vazio 762 (FAB) + 2 pessoas 160 + ~128 kg de gasolina (~178 L)
            s.wingAreaM2 = 16.17f;            // FAB 174 sq ft
            s.aspectRatio = 7.48f;            // CALC 11,00^2 / 16,17 (envergadura FAB 36 ft 1 in)
            s.wingCenterOffset = 2.75f;       // CALC envergadura / 4
            s.sideForceArea = 3.3f;           // EST. (deriva maior que a do Guarani)
            s.inertia = new Vector3(1825f, 2667f, 1285f); // literatura (Roskam, C172): Iyy, Izz, Ixx em kg.m2

            // Aerodinamica
            s.maxLiftCoefficient = 1.54f;     // CALC: POH estol flaps em cima 53 KCAS a 1.157 kg
            s.stallAngleDeg = 16f;            // EST.
            s.parasiteDrag = 0.032f;          // CALC: com o trem (fixo) da 0,039, ajustado a velocidade maxima e ao planeio
            s.gearDragIncrement = 0.007f;     // EST. (trem fixo com carenagens)
            s.windmillDragIncrement = 0.012f; // EST. (helice de passo fixo em molinete, igual a do Guarani)
            s.inducedDragFactor = 0.0586f;    // CALC do planeio do POH (L/D 9,1 a 68 KIAS): e = 0,73
            s.oswaldEfficiency = 0.73f;       // CALC (informativo)
            s.trimAngleDeg = 9.7f;            // CALC: manche solto = 68 KIAS (melhor planeio POH) no peso maximo
            s.referenceSpeedMs = 51.4f;       // 100 kt

            // Motor e helice (Lycoming IO-360-L2A, 180 hp; helice McCauley bipa de passo fixo: FAB)
            s.maxEnginePowerW = 134000f;      // FAB 180 hp
            s.maxStaticThrustN = 2800f;       // EST. (helice de 76 pol)
            s.propEfficiencyLow = 0.60f;      // EST., calibrado com a subida do fabricante (730 ft/min)
            s.propEfficiencyLowSpeedMs = 38f;
            s.propEfficiencyHigh = 0.80f;     // EST.
            s.propEfficiencyHighSpeedMs = 62f;

            // Comandos (EST.: asa alta = mais estavel em rolagem; rolagem um pouco mais lenta que a do Guarani)
            s.maxRollRate = 25f;
            s.rollResponse = 3.0f;
            s.stickMaxAlphaDeg = 21f;           // EST.: profundor limitado, o mais manso dos tres
            s.stickMinAlphaDeg = -6f;
            s.pitchStability = 22f;
            s.pitchDamping = 4.5f;
            s.yawStability = 6f;
            s.yawDamping = 2.5f;
            s.rudderMaxSideslipDeg = 11f;
            s.dihedralEffect = 2.5f;          // EST.: asa alta + diedro = mais "efeito diedro" que asa baixa
            s.stallPitchBreak = 2f;
            s.stallAileronFactor = 0.4f;      // EST.: aileron ainda ajuda um pouco no estol
            s.wingDropAccel = 1.0f;           // EST.: estol manso (classe de avioes de escola)
            // Estol e parafuso: o MAIS PERDOADOR. Soltando o manche ele sai do parafuso incipiente sozinho;
            // com comandos a favor do giro mantidos, o parafuso vira espiral (comportamento conhecido da classe).
            s.stallWingDropBias = -0.2f;
            s.stallWarningMarginDeg = 4f;     // POH: buzina de estol 5 a 10 kt antes do estol
            s.spinRateDegS = 130f;            // EST.
            s.spinAutorotation = 3f;
            s.spinElevatorBlanking = 0.6f;
            s.spinAlphaDeg = 35f;
            s.spinRudderPower = 2.0f;

            // Freio aereo (o aviao real NAO tem; escolha de jogo: bem forte, para sentir na mao)
            s.airbrakeDragIncrement = 0.18f;
            s.airbrakeLiftFactor = 0.97f;

            // Flaps: ELETRICOS (devagar), grandes. O 1o estagio pode baixar rapido (110 KIAS); 20 e 30 so abaixo de 85 KIAS.
            // Angulos e limites: POH. CL: CALC dos estois do POH a 1.157 kg (53 limpo, 50 com 10, 48 KCAS com 30; 20 = 49, interpolado).
            // Arrasto, angulo de estol, trimagem e tempo: EST.
            s.flaps = new[]
            {
                new FlapStage(10f, 1.73f, 0.012f, 0.5f, -1.6f, 204f),
                new FlapStage(20f, 1.80f, 0.035f, 1.2f, -2.6f, 157f),
                new FlapStage(30f, 1.88f, 0.065f, 2.0f, -3.4f, 157f),
            };
            s.flapTravelSeconds = 7f;

            // Rodas e efeito solo
            s.retractableGear = false;        // FAB: trem fixo
            s.rollingFrictionCoefficient = 0.02f;
            s.brakeFrictionCoefficient = 0.15f; // CALC: corrida de pouso FAB 575 ft (175 m) a 1.157 kg
            s.wingHeightAboveCgM = 0.8f;      // EST. do modelo voxel: asa ~2,0 m acima do chao, rodas 1,2 m abaixo do centro

            // Velocidades informativas (km/h)
            s.vsoKmh = 89f;    // POH/FAB 48 KCAS (flaps baixados)
            s.vs1Kmh = 98f;    // POH 53 KCAS
            s.vxKmh = 115f;    // POH 62 KIAS
            s.vyKmh = 137f;    // POH 74 KIAS
            s.vfeKmh = 204f;   // POH 110 KIAS (flaps 10; 85 KIAS com flaps cheios)
            s.vnoKmh = 239f;   // POH 129 KIAS
            s.vneKmh = 302f;   // FAB 163 KIAS
            s.vrefKmh = 120f;  // POH ~65 KIAS (aproximacao normal)
            s.approachSpeedKmh = 125f;   // EST. ~1,3 x estol limpo no peso do jogo sem flaps
            s.bestGlideSpeedKmh = 120f;  // CALC: 68 KIAS corrigido para 1.050 kg
            return s;
        }

        // ------------------------------------------------------------------------------------------------
        // 2) Carcara X-9. Referencia: Embraer EMB-314 / A-29 Super Tucano (turboelice, trem retratil).
        //    FAB = dado publicado pela Embraer (via Jane's/Wikipedia e parceiro SNC: o site da Embraer
        //    bloqueia leitura automatica); ENSAIO = ensaio em voo da Flight International (2002);
        //    EST. = estimativa. Configuracao de treino, sem armas nem tanques externos.
        // ------------------------------------------------------------------------------------------------
        static AircraftSpecs CreateCarcara()
        {
            var s = new AircraftSpecs();
            // Massa e geometria
            s.massKg = 4000f;                 // EST.: vazio 3.200 (FAB) + 2 tripulantes com equipamento ~200 + ~600 kg de querosene
            s.wingAreaM2 = 19.4f;             // FAB
            s.aspectRatio = 6.40f;            // CALC 11,14^2 / 19,4 (envergadura FAB)
            s.wingCenterOffset = 2.8f;        // CALC envergadura / 4
            s.sideForceArea = 4.5f;           // EST.
            s.inertia = new Vector3(17500f, 22000f, 5500f); // EST. (escalado do Guarani por massa x tamanho^2)

            // Aerodinamica
            s.maxLiftCoefficient = 1.43f;     // CALC: ENSAIO estol limpo 94 kt a 4.065 kg
            s.stallAngleDeg = 16f;            // EST.
            s.parasiteDrag = 0.020f;          // EST., calibrado para a velocidade maxima FAB (590 km/h)
            s.gearDragIncrement = 0.018f;     // EST. (trem retratil baixado, faixa tipica 0,015 a 0,025)
            s.windmillDragIncrement = 0.002f; // EST.: helice embandeirada (FAB: helice de passo variavel "fully feathering")
            s.inducedDragFactor = 0.0622f;    // CALC 1/(pi x 0,80 x 6,40)
            s.oswaldEfficiency = 0.80f;       // EST.
            s.trimAngleDeg = 6.7f;            // CALC: manche solto = melhor planeio limpo (~145 kt a 4.000 kg)
            s.referenceSpeedMs = 102.9f;      // 200 kt: onde o ENSAIO mediu a rolagem

            // Motor (P&WC PT6A-68C, 1.196 kW: FAB) e helice Hartzell de 5 pas, 2,39 m, velocidade constante (FAB)
            s.maxEnginePowerW = 1196000f;
            // Na subida (~72 m/s) o empuxo e limitado pela POTENCIA (cai com a velocidade), como numa helice de
            // velocidade constante. Isso tambem amortece a oscilacao lenta (fugoide) na subida forte; com empuxo
            // constante ela crescia sem parar (testado). O teto so vale abaixo de ~60 m/s (decolagem).
            s.maxStaticThrustN = 12500f;      // EST. (teto de empuxo na decolagem)
            s.propEfficiencyLow = 0.63f;      // EST., calibrado na subida FAB (16,4 m/s)
            s.propEfficiencyLowSpeedMs = 50f;
            s.propEfficiencyHigh = 0.85f;     // EST., calibrado na velocidade maxima FAB (590 km/h)
            s.propEfficiencyHighSpeedMs = 160f;

            // Comandos: agil e preciso (ENSAIO: giro completo de aileron a 200 kt em menos de 3 s)
            s.maxRollRate = 140f;             // EST. a partir do ENSAIO (360 graus em < 3 s, contando a aceleracao)
            s.rollResponse = 5f;
            s.stickMaxAlphaDeg = 24f;
            s.stickMinAlphaDeg = -6f;
            s.pitchStability = 30f;
            s.pitchDamping = 5f;
            s.yawStability = 7f;
            s.yawDamping = 3f;
            s.rudderMaxSideslipDeg = 10f;
            s.dihedralEffect = 1.5f;
            s.stallPitchBreak = 2.5f;
            s.stallAileronFactor = -0.3f;     // EST.: aileron REVERTE no estol (levantar a asa com aileron piora)
            s.wingDropAccel = 2.0f;           // EST. (ENSAIO: balanco de asa de +-10 graus no estol limpo)
            // Estol e parafuso: o MAIS TRAICOEIRO. Aviso so ~6 kt antes (ENSAIO: buffet a 100 kt, estol a 94 kt);
            // soltar os comandos nao tira do parafuso; o leme contrario demora ~1 volta para parar o giro.
            // (No ensaio real o parafuso para a esquerda parou soltando os comandos: aqui o jogo e mais severo de proposito.)
            s.stallWingDropBias = -0.4f;
            s.stallWarningMarginDeg = 2f;
            s.spinRateDegS = 180f;            // EST.
            s.spinAutorotation = 7f;
            s.spinElevatorBlanking = 0.9f;
            s.spinAlphaDeg = 50f;
            s.spinRudderPower = 1.0f;

            // Freio aereo ventral (o aviao real tem; numeros EST.)
            s.airbrakeDragIncrement = 0.10f;
            s.airbrakeLiftFactor = 0.99f;
            s.airbrakeDeployTime = 1.0f;

            // Flaps: eletricos de DUAS posicoes (recolhido ou baixado: ENSAIO), sem meio-termo. CL: CALC do estol de pouso do
            // ENSAIO (84 kt x 94 kt limpo). Angulo do flap, arrasto, limite (150 kt, comum em treinadores turboelice) e tempo: EST.
            s.flaps = new[] { new FlapStage(35f, 1.79f, 0.055f, 2.0f, -2.1f, 278f) };
            s.flapTravelSeconds = 5f;

            // Rodas e efeito solo
            s.retractableGear = true;         // FAB
            s.turbine = true;                 // FAB: turboelice PT6A-68C
            s.gLimitPositive = 7f;            // FAB (via fontes secundarias): +7 / -3,5 g
            s.gLimitNegative = 3.5f;
            s.rollingFrictionCoefficient = 0.02f;
            s.brakeFrictionCoefficient = 0.25f; // EST. (freios de aviao militar); coerente com ~860 m de pouso (fonte secundaria)
            s.wingHeightAboveCgM = -0.1f;     // EST. do modelo voxel

            // Velocidades informativas (km/h)
            s.vsoKmh = 154f;   // FAB/SNC 83 KCAS (configuracao de pouso)
            s.vs1Kmh = 173f;   // CALC do ENSAIO (94 kt a 4.065 kg) no peso do jogo
            s.vyKmh = 259f;    // ENSAIO: subida a 140 kt
            s.vneKmh = 593f;   // FAB 320 KIAS (velocidade maxima de operacao)
            s.vrefKmh = 185f;  // ENSAIO: 100 kt na cabeceira (com flaps)
            s.approachSpeedKmh = 225f;   // EST. ~1,3 x estol limpo sem flaps
            s.bestGlideSpeedKmh = 268f;  // CALC (ver docs/fisica-voo.md)
            return s;
        }
    }
}
