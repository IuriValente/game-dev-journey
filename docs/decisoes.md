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
