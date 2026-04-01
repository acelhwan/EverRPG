namespace EverRPG.Monster
{
    public enum MonsterState
    {
        Idle,   // 대기
        Patrol, // 배회
        Chase,  // 추적
        Attack, // 공격
        Return, // 스폰 지점 복귀
        Death   // 사망
    }

    /// <summary> 몬스터 상태 머신. 상태 전환과 이벤트 알림을 관리하는 순수 C# 클래스. </summary>
    public class MonsterStateMachine
    {
        public MonsterState CurrentState { get; private set; } = MonsterState.Idle;
        public System.Action<MonsterState, MonsterState> OnStateChanged;

        /// <summary> 새 상태로 전환. 같은 상태면 무시. 전환 시 OnStateChanged 이벤트 발생. </summary>
        public void TransitionTo(MonsterState newState)
        {
            if (CurrentState == newState) return;
            var oldState = CurrentState;
            CurrentState = newState;
            OnStateChanged?.Invoke(oldState, newState);
        }
    }
}
