using System;

namespace Aviao.Flow
{
    /// <summary>Estados do jogo (do menu ate a tela de resultado).</summary>
    public enum GameState
    {
        Menu,
        Briefing,
        Flying,
        Paused,
        Result
    }

    /// <summary>
    /// Maquina de estados do jogo (C# puro): Menu -> Briefing -> Voando -> Pausado -> Resultado.
    /// Transicoes validas:
    ///   Menu -> Briefing | Briefing -> Flying, Menu | Flying -> Paused, Result
    ///   Paused -> Flying, Menu | Result -> Menu, Briefing
    /// Reiniciar (Restart) vale em Flying, Paused e Result e leva sempre a Flying.
    /// Transicao invalida nao muda nada e devolve false.
    /// </summary>
    public class GameFlow
    {
        /// <summary>Estado atual.</summary>
        public GameState State { get; private set; }

        /// <summary>Disparado depois de cada mudanca de estado: (estado anterior, novo estado).</summary>
        public event Action<GameState, GameState> StateChanged;

        /// <summary>Disparado quando a fase e reiniciada (antes do StateChanged, se houver).</summary>
        public event Action Restarted;

        /// <summary>Comeca no Menu (ou no estado indicado, ex.: Flying na cena de teste atual).</summary>
        public GameFlow(GameState initial = GameState.Menu)
        {
            State = initial;
        }

        /// <summary>Diz se a mudanca de <paramref name="from"/> para <paramref name="to"/> e permitida.</summary>
        public static bool CanTransition(GameState from, GameState to)
        {
            switch (from)
            {
                case GameState.Menu: return to == GameState.Briefing;
                case GameState.Briefing: return to == GameState.Flying || to == GameState.Menu;
                case GameState.Flying: return to == GameState.Paused || to == GameState.Result;
                case GameState.Paused: return to == GameState.Flying || to == GameState.Menu;
                case GameState.Result: return to == GameState.Menu || to == GameState.Briefing;
                default: return false;
            }
        }

        /// <summary>Tenta mudar de estado. Devolve false (sem mudar nada) se a transicao for invalida.</summary>
        public bool TryTransitionTo(GameState to)
        {
            if (!CanTransition(State, to)) return false;
            Change(to);
            return true;
        }

        public bool OpenBriefing() { return TryTransitionTo(GameState.Briefing); }
        public bool StartFlying() { return TryTransitionTo(GameState.Flying); }
        public bool Pause() { return TryTransitionTo(GameState.Paused); }
        public bool Resume() { return State == GameState.Paused && TryTransitionTo(GameState.Flying); }
        public bool Finish() { return TryTransitionTo(GameState.Result); }
        public bool BackToMenu() { return TryTransitionTo(GameState.Menu); }

        /// <summary>Reinicia a fase: so vale voando, pausado ou no resultado; termina em Flying.</summary>
        public bool Restart()
        {
            if (State != GameState.Flying && State != GameState.Paused && State != GameState.Result) return false;
            var h = Restarted;
            if (h != null) h();
            if (State != GameState.Flying) Change(GameState.Flying);
            return true;
        }

        void Change(GameState to)
        {
            GameState from = State;
            State = to;
            var h = StateChanged;
            if (h != null) h(from, to);
        }
    }
}
