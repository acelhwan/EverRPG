namespace AcelRPG.Monster
{
    public enum MonsterState { Idle, Patrol, Chase, Attack, Return, Death }

    public class MonsterStateMachine
    {
        public MonsterState CurrentState { get; private set; } = MonsterState.Idle;
        public System.Action<MonsterState, MonsterState> OnStateChanged;

        public void TransitionTo(MonsterState newState)
        {
            if (CurrentState == newState) return;
            var oldState = CurrentState;
            CurrentState = newState;
            OnStateChanged?.Invoke(oldState, newState);
        }
    }
}
