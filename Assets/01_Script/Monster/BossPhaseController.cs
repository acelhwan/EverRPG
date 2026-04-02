using UnityEngine;
using EverRPG.Character;
using EverRPG.Data;

namespace EverRPG.Monster
{
    /// <summary>
    /// 보스 페이즈 컨트롤러. HP 비율에 따라 페이즈를 전환하고 패턴을 변경한다.
    /// MonsterFSMController와 함께 보스 몬스터에 부착.
    /// </summary>
    public class BossPhaseController : MonoBehaviour
    {
        /// <summary> 보스 페이즈 정의 </summary>
        [System.Serializable]
        public class BossPhase
        {
            /// <summary> 페이즈 이름 (표시용) </summary>
            public string phaseName;
            /// <summary> 이 페이즈로 전환되는 HP 비율 (0~1). 예: 0.5 = HP 50% 이하일 때 </summary>
            [Range(0f, 1f)] public float hpThreshold;
            /// <summary> 이 페이즈의 공격 쿨다운 배율. 1보다 작으면 더 빠르게 공격 </summary>
            public float attackCooldownMultiplier = 1f;
            /// <summary> 이 페이즈의 이동 속도 배율 </summary>
            public float moveSpeedMultiplier = 1f;
            /// <summary> 이 페이즈의 공격력 배율 </summary>
            public float attackMultiplier = 1f;
            /// <summary> 페이즈 전환 시 재생할 애니메이션 트리거 </summary>
            public string phaseTransitionTrigger;
            /// <summary> 이 페이즈에서 사용하는 특수 공격 패턴 </summary>
            public BossAttackPattern[] attackPatterns;
        }

        /// <summary> 보스 특수 공격 패턴 </summary>
        [System.Serializable]
        public class BossAttackPattern
        {
            /// <summary> 패턴 이름 </summary>
            public string patternName;
            /// <summary> 데미지 배율 </summary>
            public float damageMultiplier = 1.5f;
            /// <summary> 공격 범위 </summary>
            public float range = 3f;
            /// <summary> 이 패턴이 선택될 확률 (가중치) </summary>
            public float weight = 1f;
            /// <summary> 패턴 쿨다운 (초) </summary>
            public float cooldown = 5f;
            /// <summary> 범위 공격 여부 </summary>
            public bool isAreaAttack;
            /// <summary> 범위 공격 반경 </summary>
            public float areaRadius = 2f;
            /// <summary> 애니메이션 트리거 </summary>
            public string animationTrigger;
        }

        [Header("Phases")]
        /// <summary> 보스 페이즈 목록. HP 기준 내림차순 정렬 권장. </summary>
        [SerializeField] private BossPhase[] _phases;

        [Header("References")]
        [SerializeField] private MonsterFSMController _fsmController;

        /// <summary> 현재 페이즈 인덱스 </summary>
        private int _currentPhaseIndex = 0;
        /// <summary> 페이즈별 특수 공격 쿨다운 타이머 </summary>
        private float[] _patternCooldowns;
        /// <summary> DamageReceiver 참조 </summary>
        private DamageReceiver _damageReceiver;
        /// <summary> 원본 MonsterData 값 (페이즈 배율 적용 기준) </summary>
        private float _baseAttackCooldown;
        private float _baseMoveSpeed;
        private int _baseAtk;

        /// <summary> 현재 활성 페이즈 </summary>
        public BossPhase CurrentPhase => _phases != null && _currentPhaseIndex < _phases.Length
            ? _phases[_currentPhaseIndex] : null;
        /// <summary> 현재 페이즈 인덱스 </summary>
        public int CurrentPhaseIndex => _currentPhaseIndex;

        /// <summary> 페이즈 전환 시 발생하는 이벤트 </summary>
        public System.Action<int, BossPhase> OnPhaseChanged;

        private void Awake()
        {
            if (_fsmController == null)
                _fsmController = GetComponent<MonsterFSMController>();
            _damageReceiver = GetComponent<DamageReceiver>();
        }

        private void Start()
        {
            if (_damageReceiver != null)
                _damageReceiver.OnDamageReceived += OnDamaged;

            // 패턴 쿨다운 배열 초기화 — 모든 페이즈 중 최대 패턴 수 기준
            int maxPatterns = 0;
            if (_phases != null)
            {
                foreach (var phase in _phases)
                {
                    if (phase.attackPatterns != null && phase.attackPatterns.Length > maxPatterns)
                        maxPatterns = phase.attackPatterns.Length;
                }
            }
            _patternCooldowns = new float[maxPatterns];
        }

        /// <summary> 초기화. MonsterFSMController.Initialize 이후 호출. </summary>
        public void Initialize(MonsterData data)
        {
            // 원본 MonsterData 스탯 기록 — 페이즈 배율의 기준값으로 사용
            _baseAttackCooldown = data.attackCooldown;
            _baseMoveSpeed = data.moveSpeed;
            _baseAtk = data.atk;
            _currentPhaseIndex = 0;
        }

        private void Update()
        {
            // 매 프레임 패턴 쿨다운 감소
            for (int i = 0; i < _patternCooldowns.Length; i++)
            {
                if (_patternCooldowns[i] > 0)
                    _patternCooldowns[i] -= Time.deltaTime;
            }
        }

        /// <summary> 피격 시 호출. HP 비율 체크 → 페이즈 전환 판정. </summary>
        private void OnDamaged(int damage)
        {
            if (_phases == null || _damageReceiver.Stats == null) return;

            float hpRatio = (float)_damageReceiver.Stats.CurrentHp / _damageReceiver.Stats.MaxHp;

            // 현재 페이즈보다 높은 인덱스의 페이즈 중 조건을 만족하는 것 탐색
            // hpThreshold를 내림차순으로 정렬했다고 가정하므로 순서대로 검사
            for (int i = _currentPhaseIndex + 1; i < _phases.Length; i++)
            {
                if (hpRatio <= _phases[i].hpThreshold)
                {
                    TransitionToPhase(i);
                }
            }
        }

        /// <summary> 지정 페이즈로 전환. </summary>
        private void TransitionToPhase(int phaseIndex)
        {
            if (phaseIndex == _currentPhaseIndex) return;
            if (phaseIndex < 0 || phaseIndex >= _phases.Length) return;

            _currentPhaseIndex = phaseIndex;
            var phase = _phases[phaseIndex];

            Debug.Log($"[Boss] 페이즈 전환: {phase.phaseName} (HP {phase.hpThreshold * 100}% 이하)");

            // 페이즈 전환 애니메이션 트리거 재생
            if (!string.IsNullOrEmpty(phase.phaseTransitionTrigger))
            {
                var animator = GetComponentInChildren<Animator>();
                if (animator != null)
                    animator.SetTrigger(phase.phaseTransitionTrigger);
            }

            // 새 페이즈 진입 시 모든 패턴 쿨다운 리셋 — 즉시 특수 패턴 사용 가능
            for (int i = 0; i < _patternCooldowns.Length; i++)
                _patternCooldowns[i] = 0;

            OnPhaseChanged?.Invoke(phaseIndex, phase);
        }

        /// <summary>
        /// 현재 페이즈의 특수 공격 패턴 중 하나를 선택한다.
        /// 쿨다운이 끝난 패턴 중 가중치 기반 랜덤 선택.
        /// 사용 가능한 패턴이 없으면 null 반환 → 일반 공격 수행.
        /// </summary>
        public BossAttackPattern SelectAttackPattern()
        {
            var phase = CurrentPhase;
            if (phase?.attackPatterns == null || phase.attackPatterns.Length == 0)
                return null;

            // 쿨다운이 끝난 패턴만 가중치 합산
            float totalWeight = 0f;
            foreach (var pattern in phase.attackPatterns)
            {
                int idx = System.Array.IndexOf(phase.attackPatterns, pattern);
                if (idx < _patternCooldowns.Length && _patternCooldowns[idx] <= 0)
                    totalWeight += pattern.weight;
            }

            // 사용 가능한 패턴 없음 → 일반 공격 폴백 신호
            if (totalWeight <= 0) return null;

            // 가중치 기반 랜덤 선택
            float roll = Random.Range(0f, totalWeight);
            float cumulative = 0f;

            for (int i = 0; i < phase.attackPatterns.Length; i++)
            {
                // 쿨다운 중인 패턴은 건너뜀
                if (i < _patternCooldowns.Length && _patternCooldowns[i] > 0)
                    continue;

                cumulative += phase.attackPatterns[i].weight;
                if (roll <= cumulative)
                {
                    // 선택된 패턴의 쿨다운 시작
                    if (i < _patternCooldowns.Length)
                        _patternCooldowns[i] = phase.attackPatterns[i].cooldown;
                    return phase.attackPatterns[i];
                }
            }

            return null;
        }

        /// <summary> 현재 페이즈의 공격 쿨다운 (원본 × 배율). </summary>
        public float GetCurrentAttackCooldown()
        {
            var phase = CurrentPhase;
            return phase != null ? _baseAttackCooldown * phase.attackCooldownMultiplier : _baseAttackCooldown;
        }

        /// <summary> 현재 페이즈의 이동 속도 (원본 × 배율). </summary>
        public float GetCurrentMoveSpeed()
        {
            var phase = CurrentPhase;
            return phase != null ? _baseMoveSpeed * phase.moveSpeedMultiplier : _baseMoveSpeed;
        }

        /// <summary> 현재 페이즈의 공격력 (원본 × 배율, 반올림). </summary>
        public int GetCurrentAtk()
        {
            var phase = CurrentPhase;
            return phase != null ? Mathf.RoundToInt(_baseAtk * phase.attackMultiplier) : _baseAtk;
        }

        private void OnDestroy()
        {
            // 이벤트 구독 해제 — 메모리 누수 방지
            if (_damageReceiver != null)
                _damageReceiver.OnDamageReceived -= OnDamaged;
        }
    }
}
