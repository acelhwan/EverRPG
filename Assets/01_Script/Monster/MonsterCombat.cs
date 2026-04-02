using UnityEngine;
using EverRPG.Character;

namespace EverRPG.Monster
{
    /// <summary>
    /// 몬스터 전투 실행 컴포넌트. 일반 공격 + 보스 패턴 공격을 처리한다.
    /// MonsterFSMController의 PerformAttack에서 호출.
    /// </summary>
    public class MonsterCombat : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private MonsterFSMController _fsmController;

        /// <summary> 보스 페이즈 컨트롤러 (보스 전용, 없으면 일반 공격만 수행) </summary>
        private BossPhaseController _bossPhase;
        private Animator _animator;
        /// <summary> 공격 대상 플레이어 Transform </summary>
        private Transform _player;

        private void Awake()
        {
            _bossPhase = GetComponent<BossPhaseController>();
            _animator = GetComponentInChildren<Animator>();
        }

        /// <summary> 초기화. 플레이어 참조 설정. MonsterFSMController.Initialize 이후 호출. </summary>
        public void Initialize(Transform player)
        {
            _player = player;
        }

        /// <summary>
        /// 공격 실행. 보스면 패턴 선택 → 패턴 공격, 아니면 일반 공격.
        /// MonsterFSMController에서 호출.
        /// </summary>
        public void PerformAttack(int baseAtk)
        {
            if (_player == null) return;

            var playerReceiver = _player.GetComponent<DamageReceiver>();
            if (playerReceiver == null) return;

            // 보스 패턴 공격 시도 — BossPhaseController가 있을 때만 진입
            if (_bossPhase != null)
            {
                var pattern = _bossPhase.SelectAttackPattern();
                if (pattern != null)
                {
                    ExecutePattern(pattern, playerReceiver, baseAtk);
                    return;
                }
                // 패턴 없음 (모두 쿨다운 중) → 현재 페이즈의 공격력으로 일반 공격 폴백
                baseAtk = _bossPhase.GetCurrentAtk();
            }

            // 일반 공격
            _animator?.SetTrigger("Attack");
            playerReceiver.ReceiveDamage(baseAtk);
        }

        /// <summary> 보스 패턴 공격 실행. 범위 공격이면 OverlapSphere로 주변 전체 타격. </summary>
        private void ExecutePattern(BossPhaseController.BossAttackPattern pattern,
            DamageReceiver target, int baseAtk)
        {
            // 패턴 데미지 = 기본 공격력 × 패턴 배율 (반올림)
            int damage = Mathf.RoundToInt(baseAtk * pattern.damageMultiplier);

            // 패턴 전용 애니메이션 트리거 재생
            if (!string.IsNullOrEmpty(pattern.animationTrigger))
                _animator?.SetTrigger(pattern.animationTrigger);

            if (pattern.isAreaAttack)
            {
                // 범위 공격 — OverlapSphere로 반경 내 모든 DamageReceiver 타격
                // MVP 싱글플레이 기준이므로 실질적으로 플레이어 1명에게 적용
                Collider[] hits = Physics.OverlapSphere(transform.position, pattern.areaRadius);
                foreach (var hit in hits)
                {
                    var receiver = hit.GetComponent<DamageReceiver>();
                    // 자기 자신(몬스터)의 DamageReceiver는 제외
                    if (receiver != null && receiver != GetComponent<DamageReceiver>())
                        receiver.ReceiveDamage(damage);
                }
            }
            else
            {
                // 단일 대상 공격
                target.ReceiveDamage(damage);
            }

            Debug.Log($"[Boss] 패턴 공격: {pattern.patternName} (DMG: {damage})");
        }
    }
}
