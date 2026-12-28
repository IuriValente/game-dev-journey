# Registro de Decisões

| Data | Decisão | Motivo | Quem decidiu |
|---|---|---|---|
| 2026-12-20 | Modelo de desenvolvimento: Ágil iterativo com MVP (ciclos de 1 semana) | Primeiro projeto: entregas pequenas e testáveis reduzem risco e facilitam aprender | Recomendação do Claude (aguardando confirmação do dono) |
| 2026-12-20 | Equipe: requisitos, frontend, backend, qa-testes | Separar responsabilidades desde o início | Dono + Claude |
| 2026-12-20 | Documentar todo o desenvolvimento em `docs/diario.md` | Pedido do dono | Dono |
| 2026-12-20 | Jogo 3D de avião (simulação + arcade), fases de pouso de emergência | Ideia do dono | Dono |
| 2026-12-20 | Plataforma inicial: só PC | Foco em destruição realista e qualidade gráfica | Dono |
| 2026-12-20 | Estilo visual: ~~pixel art 3D~~ → **voxel art com iluminação realista** (inspiração: Teardown) | Referências enviadas pelo dono mostram voxels, não pixel art | Dono |
| 2026-12-20 | Vários tipos de avião (monomotor, jato regional, cargueiro militar, jumbo) | Pedido do dono | Dono |
| 2026-12-20 | Aviões originais inspirados em modelos reais, sem nomes ou logos de fabricantes (proposta, a confirmar) | Evitar problemas com marcas registradas se o jogo for publicado | Recomendação do Claude |
| 2026-12-20 | Pontuação: começa em 10.000 e perde pontos por erros e avarias; 3 estrelas a partir de 9.000 | Ideia do dono | Dono |
| 2026-12-20 | Jogo totalmente offline | Simplifica o projeto (sem servidor, sem contas, sem dados pessoais) | Dono |
| 2026-12-20 | Possível venda futura: usar só engine, plugins e assets com licença que permita uso comercial | Evitar retrabalho se o jogo for publicado | Dono + Claude |
| 2026-12-20 | Requisitos escritos (`01-requisitos.md`), independentes de engine: RF-01 a RF-66, RNF-01 a RNF-18 | Base para escolher a engine e planejar o MVP | Requisitos (aguardando revisão do dono) |
| 2026-12-20 | Metas de desempenho: 60 FPS no recomendado (a máquina do dono deve ficar pelo menos aí), 30 FPS no mínimo (valores a validar) | Estimativas até haver protótipo | Requisitos (aguardando revisão do dono) |
| 2026-12-20 | MVP: 1 monomotor original, 1 cenário com pista, 1-2 fases (motor e bird strike), pontuação/estrelas, destruição básica em voxels, câmera externa, teclado + controle PS4, tela de resultado | Entregar algo jogável cedo e reduzir o risco da destruição | Requisitos (aguardando revisão do dono) |
| 2026-12-20 | Estrelas sugeridas: 3 >= 9.000; 2 >= 7.000; 1 >= 5.000 (ajustáveis, ficam em arquivo de configuração) | Faixa de 3 estrelas veio do dono; as demais são sugestão | Dono (3 estrelas) + Requisitos |
| 2026-12-20 | Salvamento seguro (arquivo temporário + cópia de segurança) e zero coleta de dados pessoais | Evitar perda de progresso e problemas de privacidade | Requisitos (aguardando revisão do dono) |
| 2026-12-20 | **Engine: Unity 6** (C#) | Melhor nota na avaliação (61/70): agentes conseguem programar, DualShock 4 nativo, muitos tutoriais, grátis até US$ 200 mil | Dono |
| 2026-12-20 | **Teste rápido aprovado:** Unity 6 confirmada (DS4 Bluetooth ok, ~119 FPS, destruição por partes ok) | Os 3 riscos foram provados jogando | Dono |
| 2026-12-20 | Render pipeline: URP | Leve no RTX 3050, visual bom, é a base que a Unity prioriza | Claude (a revisar pelo agente `iluminacao`) |
| 2026-12-20 | Projeto movido para `D:\\Projetos\\game-dev-journey` | O caminho antigo era longo demais para a Unity no Windows | Dono |
| 2026-12-20 | **Plano do MVP** em 4 sprints de 1 semana (`docs/04-mvp-plano.md`), com padrão de qualidade (0 avisos, lógica testada, dados em ScriptableObjects, 60 FPS) | Dono pediu "altíssimo nível"; sprints curtos e sempre jogáveis | Dono |
| 2026-12-20 | **1º avião original:** monomotor de **asa baixa, 4 lugares**, inspirado no Embraer/Piper Tupi (sem nome nem marcas reais) | Escolha do dono; ligação com a Embraer | Dono |
| 2026-12-20 | **Fase 1:** falha de motor **surpresa no meio do voo** (como no protótipo) | Escolha do dono | Dono |
| 2026-12-20 | **Sons:** somente pacotes **100% gratuitos** e **CC0** (domínio público), com gratuidade e licença conferidas na página oficial antes de usar; cada um registrado em `docs/licencas.md` (fonte, licença, data da checagem) | Escolha do dono; CC0 permite vender sem atribuição | Dono |
| 2026-12-20 | **Ferramenta `tools/compile_check.py`:** compila todo o código com o compilador da Unity sem fechar o editor | Agentes conferem o código mesmo com a Unity aberta | Claude |
| 2026-12-20 | **Nome do 1º avião: Guarani** (com código de modelo próprio). Checagem: existiu o FMA IA-50 Guaraní II (bimotor argentino, aposentado em 2007, tipo diferente); não achei marca "Guarani" para avião ou jogo. **Antes de vender**, fazer busca oficial no INPI (classes 9 e 41) | Escolha do dono; nome brasileiro, de origem indígena (usar com respeito) | Dono |
| 2026-12-20 | **Níveis de agentes:** sênior (Opus) para arquitetura, física e revisão; pleno (Sonnet) para implementação; júnior (Haiku) para tarefas simples. Agentes novos: `tech-lead`, `fisica-voo`, `audio`, `dev-junior` | Qualidade alta onde importa e custo menor no que é simples | Dono autorizou; Claude definiu |
| 2026-12-20 | **Dados em ScriptableObjects** com classes C# puras (`AircraftSpecs`, `ScoringRules`, `RunwaySpec`...) dentro; os SO só embrulham. Sem asset ligado, o jogo usa os padrões iguais aos do protótipo | Lógica testável sem Unity e nada quebra se o dono não ligar os arquivos | Claude (backend) |
| 2026-12-20 | **Salvamento:** JSON (JsonUtility) dentro de um envelope com checksum SHA-256, gravação por arquivo temporário + `.bak` (só de arquivo válido), acesso a disco por interface `IFileStore` | Resistir a corrompimento (RNF-11) e testar sem disco | Claude (backend) |
| 2026-12-20 | **Campos reais do Guarani preparados no `AircraftSpecs`** (flaps, Oswald, V-speeds, efeito solo...) com padrão neutro e sem efeito no voo; calibração é passo separado | Dono quer realismo; evita mudar o voo antes de ter os números | Dono + Claude |
| 2026-12-20 | **Guarani G-180** (fabricante fictício "Aeronáutica Ipê"): voxel de **0,08 m** no avião (protótipo usava 0,12 m) e **trem de pouso fixo** como o real (sem botão de trem neste avião) | Mais detalhe visual e mais realismo; trem retrátil fica para aviões maiores | Dono |

| 2026-12-20 | **Dados validados (`Sanitize`)**: cada classe de dados corrige valores que quebrariam o jogo (ângulo de estol 0, velocidade de referência 0, massa 0, faixas de estrelas/pouso fora de ordem, penalidade negativa). Roda no Inspector (`OnValidate`) e ao aplicar os dados no jogo; valores válidos nunca mudam | Os arquivos são feitos para o dono ajustar; um zero errado virava NaN na física e o avião "explodia" | Claude (tech-lead) |
| 2026-12-20 | **Só pouso grava recorde**: queda/destruição não entra no save e nunca mostra "novo recorde"; falha ao gravar no disco vira aviso no Console (só o tipo do erro, sem caminho, que contém o nome do usuário do Windows) | Antes, a 1ª tentativa com queda (nota 0) virava "novo recorde"; erro de disco era silencioso | Claude (tech-lead) |
| 2026-12-20 | **Guarani G-180 usa voxel de 0,08 m** (o protótipo antigo segue com 0,12 m). Tamanho do voxel e altura das rodas agora são valores POR AVIÃO (`PlaneParts.VoxelSizeM`/`GroundOffsetM` e o componente `VoxelPlaneInfo`) | Com 0,12 m a cabine tinha ~9 voxels de largura e janelas não cabiam; a 0,08 m ficam legíveis (janelas, portas, hélice de 3 pás). Custo medido: ~5,3 mil triângulos, muito abaixo da meta de 40 mil | Dono (0,08 m) + voxel-art |
| 2026-12-20 | **Malha gulosa (greedy meshing) e poucas caixas de colisão** nos modelos novos: `VoxelMeshBuilder.BuildGreedy` junta faces vizinhas da mesma cor; `VoxelColliderPlanner` divide cada parte em poucas caixas justas (máx. 2 a 8 por parte) | Menos triângulos (5,3 mil contra ~26 mil sem juntar) e física mais leve; o modelo antigo não foi tocado | voxel-art |
| 2026-12-20 | **Trem de pouso fixo no modelo do Guarani:** as 3 rodas existem sempre, com carenagens ("calças") laranja; o modelo não tem animação de recolher. Remover o botão/efeito de recolher é com o agente de física | Decisão do dono: igual ao avião real (trem fixo) | Dono |
| 2026-12-20 | O modelo do Guarani é **gerado por código** (`GuaraniVoxelGenerator`); o `.vox` na pasta de arte é só uma exportação para ver no MagicaVoxel (editar nele NÃO muda o jogo) | Código é revisável e reproduzível pelos agentes; o dono pode abrir o `.vox` para olhar | voxel-art |
| 2026-12-20 | **Codinome do jogo: Mayday Voxel**; o avião continua sendo o Guarani G-180 | O repo ainda não tinha nome para o jogo | Dono |
| 2026-12-20 | **MVP redefinido** (ver `00-ideia.md`): 1 pane (perda total de motor), corredor aberto com pista no limite e clareira alternativa, câmera externa, teclado, 3 desfechos (pontuação e estrelas continuam). Bird strike, cabine, destruição visual e controle PS4 não são exigidos; o que já existe fica no código | Ciclo curto, decisão sob pressão e física legível | Dono |
| 2026-12-20 | Builds jogáveis fora do Git, publicados por GitHub Releases; Git LFS para modelos, imagens PNG e áudio; Unity Smart Merge para cenas e assets | Manter o repositório leve e evitar conflitos em cenas | Dono |
| 2026-12-20 | Espaço de cor **Linear** e visual padrão de **fim de tarde** | Iluminação realista precisa de Linear; o dono pediu o jogo bonito | Claude (a confirmar pelo dono) |
| 2026-12-20 | **Menu de escolha de avião** (Guarani e asa alta), trocando só o modelo | Pedido do dono; a física por avião fica para depois | Dono |
| 2026-12-20 | **Sons gerados por código** nesta fase | Nenhuma licença a controlar; dá para trocar por pacotes CC0 depois | Claude (a confirmar pelo dono) |
| 2026-12-20 | Física de voo com **prioridade no realismo**, mantendo poucos botões | O dono pediu bastante realismo e fidelidade; o agente `fisica-voo` foi reforçado | Dono |
| 2026-12-20 | Física padrão = **Guarani G-180 calibrado pela ficha** (antes: números do protótipo); tabela "manual × jogo" em `docs/fisica-voo.md` | Pedido de realismo; os números vêm do manual do avião de estudo | `fisica-voo` (a confirmar jogando) |
| 2026-12-20 | Comandos: **manche pede ângulo de ataque**, aileron pede taxa de rolagem proporcional à velocidade, **sem nivelamento automático** | É como um avião real se comporta; deixa o voo mais exigente sem botões novos | `fisica-voo` |
| 2026-12-20 | **Freio aéreo alterna** (F / L1), em vez de segurar | Polegares e gatilhos já estão ocupados na aproximação; a alavanca real também fica onde foi posta; o HUD mostra o estado | `fisica-voo` (pedido do dono: o botão) |
| 2026-12-20 | **Vento e turbulência já no MVP** (o plano dizia "ar calmo" até a Fase 5), modelo **Dryden** com semente fixa | Pedido do dono; a semente fixa deixa os testes e os replays repetíveis | Dono |
| 2026-12-20 | Terceiro avião **Carcará X-9**, com nome e desenho próprios, sem armas nem emblemas | Pedido do dono (inspirado num turboélice militar); reduzir risco de marca | Dono (nome sugerido pelo Claude, a confirmar) |
| 2026-12-20 | Enfeites da cabine comprados só com **pontos de pouso** | Sem dinheiro de verdade nesta fase | Claude (a confirmar pelo dono) |
| 2026-12-20 | Colisão de prédios e árvores ligada só a **200 m** | Pedido do dono | Dono |
| 2026-12-20 | Pouso fora da pista tira 2.500 pontos e toque ruim quebra roda | O dono achou pousar fácil demais |
| 2026-12-20 | **Cada avião com a sua física**, fichas em `Core/Data/AircraftCatalog.cs` aplicadas pelo menu de aviões. Referências: Guarani = Piper Archer (Tupi); asa alta = **Cessna 172S** (dados do site e do POH da Textron); Carcará = **Embraer A-29 Super Tucano** (Jane's, SNC e ensaio em voo da Flight; o site da Embraer bloqueia leitura automática) | Pedido do dono: física por modelo com dados do fabricante; nomes no jogo continuam originais | Dono (pedido) / `fisica-voo` |
| 2026-12-20 | **Sem flaps** no jogo por enquanto: estol e pouso em configuração limpa (chega-se mais rápido que no real) | Manter poucos botões; deixa o pouso mais difícil, nunca mais fácil | `fisica-voo` (a confirmar pelo dono) |
| 2026-12-20 | **Efeito solo** (McCormick) e **freio/atrito proporcionais ao peso nas rodas**, com o freio calibrado pela corrida de pouso do manual de cada avião; trem **fixo** no Guarani e no asa alta | Realismo pedido pelo dono; o pouso fica menos "colado" e o freio fraco logo após o toque | `fisica-voo` |
| 2026-12-20 | Carcará: empuxo limitado pela **potência** (cai com a velocidade) na subida | Com empuxo constante a oscilação lenta (fugoide) crescia sem parar em subida forte | `fisica-voo` |
| 2026-12-20 | Limite de G só no Carcará (+7 / -3,5; asa quebra em 1,5x) | Completar a ficha do avião, pedido do dono | Claude (a confirmar pelo dono) |
| 2026-12-20 | **Parafuso (spin)** nos três aviões: queda de asa, autorrotação, profundor sem força no parafuso e saída só com leme contrário; aviso de estol antes do estol. Asa alta sai sozinho, Guarani e Carcará não; o Carcará é mais severo que o A-29 real de propósito | Pedido do dono: estol fácil demais de recuperar; ordem de dificuldade pedida por ele | Dono (pedido) / `fisica-voo` |
| 2026-12-22 | **Nome oficial do monomotor de asa alta: Alvorada A-160** (antes "Monomotor de asa alta"). Nome original; referência de categoria Cessna 172 | Pedido do dono | Dono |
| 2026-12-22 | **Nome Alvorada A-160 mantido** após a checagem (risco médio: projeto Avibras A-90 Alvorada). Consultar INPI e ANAC antes de vender o jogo | Decisão do dono | Dono |
| 2026-12-22 | **Fases como dados** (`FaseConfig`, um arquivo por fase) na mesma cena; regras de desbloqueio em C# puro | Ajustar fase sem mexer em código nem duplicar cena | Dono |
| 2026-12-22 | **Pouso Seguro** = sem toque forte e sem avarias; **Brusco** = o resto dos pousos. A próxima fase abre pela **nota** (meta da fase), seja Seguro ou Brusco. Área alternativa custa 1.000 pontos; a fase decide o vento (o jogador pode desligar) | Plano aprovado pelo dono; valores a ajustar jogando | Claude (proposta) / Dono |
| 2026-12-22 | **Freios reforçados para o jogo:** freio de roda 1,7x o real (`brakeGameBoost`, o valor do manual continua guardado e testado) e freio aéreo com bem mais arrasto | O dono achou fraco; sentir o efeito pesa mais que copiar o manual aqui | Dono (pedido) / Claude (valores) |
| 2026-12-22 | Na cabine, a hélice em molinete aparece como disco (por fora continuam as pás) | As pás passando na frente do vidro pareciam piscar | Dono (aprovou a correção) / Claude |
| 2026-12-22 | **Proteção de estol em alta velocidade** (ajuda ao jogador): acima de 1,3 x a velocidade de estol o manche para 1,5° antes do estol; abaixo de 1,1 x não age; não tira o avião de um parafuso já iniciado. Desliga com `stallLimiterStrength = 0` | O dono quer estol só em baixa velocidade; o avião real também estola rápido se puxar forte, então fica separado e ajustável | Dono (pedido) / `fisica-voo` (valores) |

## 2026-12-22 — Visual de dia claro e detalhes por cima dos voxels
- A imagem `docs/arte/referencia/conceito-visual.jpg` é a referência do visual final, para os três aviões.
- A luz de dia é aplicada por código (`DayLook`), sem mudar a cena: desativando o componente volta o fim de tarde.
- Piloto, matrícula e montantes usam voxels menores (`PlaneDecals`), sem colisor, sem mudar a física.
- Flaps serão adicionados aos três aviões, cada um com suas características (pedido do dono).

## 2026-12-22 — Flaps
- Substitui a decisão de 2026-12-20 "Sem flaps no jogo por enquanto" (pedido do dono).
- Estágios como no avião real de referência: Guarani 3 (manual), Alvorada 3 (elétrico), Carcará 1 (elétrico, duas posições).
- Acima da velocidade máxima do flap o vento o empurra de volta, **sem dano**. No real pode danificar; aqui seria punir o jogador por um limite fácil de esquecer (`fisica-voo`, a confirmar pelo dono).
- Nenhuma fase exige flap e a pontuação não mudou.
