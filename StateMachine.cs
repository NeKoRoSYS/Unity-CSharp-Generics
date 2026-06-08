namespace NeKoRoSYS.Generic {
    public interface IState {
        StateMachine Owner { get; set; }
        void OnStateEnter(); void OnStateExit(); void Tick();
        bool IsRelevant();
    }

    public class StateMachine : System.IDisposable {
        private bool isDisposed, isDynamic, isTransitioning;
        protected System.Collections.Generic.List<IState> states;
        protected IState currentState;
        
        protected IState CurrentState
        {
            get => currentState;
            set
            {
                if (currentState == value) return;
                if (isTransitioning) return;
                isTransitioning = true;
                currentState?.OnStateExit();
                currentState = value;
                currentState?.OnStateEnter();
                isTransitioning = false;
            }
        }
        public IState TargetState
        {
            get
            {
                if (isDisposed) return null;
                var target = GetState();
                return target ?? currentState;
            }

            set
            {
                if (isDisposed || currentState == value) return;
                if (isDynamic) 
                {
                    UnityEngine.Debug.LogWarning("[State Machine] Tried to manually set TargetState on a Dynamic StateMachine. Ignored.");
                    return;
                }
                if (value != null && value.Owner != this) 
                {
                    UnityEngine.Debug.LogWarning("[State Machine] Tried to transition to a State not owned by this Machine. Ignored.");
                    return; 
                }
                CurrentState = value;
            }
        }

        public StateMachine(System.Collections.Generic.List<IState> _states, bool _dynamic) {
            states = _states ?? new System.Collections.Generic.List<IState>(); 
            isDynamic = _dynamic;
            if (states != null)
            {
                int count = states.Count;
                for (int i = 0; i < count; i++)
                {
                    if (states[i] != null) states[i].Owner = this;
                }
            }
            CurrentState = GetState();
        }

        protected IState GetState() {
            var localStates = states; 
            int length = localStates.Count;
            for (int i = 0; i < length; i++) 
            {
                var state = localStates[i];
                if (state != null && state.IsRelevant()) return state;
            }
            return null;
        }

        public void EventStateCycle() {
            if (isDisposed) return;
            CycleStateMachine();
        }

        protected void CycleStateMachine() {
            if (isDisposed) return;
            var nextState = GetState();
            if (nextState == currentState) return;
            CurrentState = nextState;
        }

        public void UpdateStateMachine() {
            if (isDisposed || !isDynamic) return;
            CycleStateMachine(); currentState?.Tick();
        }

        public virtual void Dispose() {
            if (isDisposed) return;
            currentState = null;
            if (states != null)
            {
                int count = states.Count;
                for (int i = 0; i < count; i++)
                {
                    if (states[i] != null) states[i].Owner = null;
                }
                states.Clear(); states = null;
            }
            isDisposed = true;
        }
    }
}
