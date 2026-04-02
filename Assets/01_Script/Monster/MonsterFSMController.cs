using UnityEngine;
using UnityEngine.AI;
using EverRPG.Character;
using EverRPG.Data;

namespace EverRPG.Monster
{
    /// <summary> 몬스터 AI 컨트롤러. FSM 기반으로 Idle/Patrol/Chase/Attack/Return/Death 상태를 관리. NavMeshAgent로 이동. </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(DamageReceiver))]
    public class MonsterFSMController : MonoBehaviour
    {
        [SerializeField] private MonsterData _data;

        private MonsterStateMachine _fsm;
        private NavMeshAgent _agent;
        private DamageReceiver _damageReceiver;
        private CharacterStats _stats;
        private Transform _player;
        private Vector3 _spawnPosition;
        // 몬스터용 임시 ClassData SO (메모리 누수 방지를 위해 OnDestroy에서 해제)
        private ClassData _classProxy;
        private float _attackTimer;
        private float _patrolTimer;
        private Vector3 _patrolTarget;
        /// <summary> 전투 실행 컴포넌트 (보스 포함 공용). 없으면 직접 공격 처리. </summary>
        private MonsterCombat _combat;
        /// <summary> 보스 페이즈 컨트롤러. 보스 등급일 때만 유효. </summary>
        private BossPhaseController _bossPhase;

        public MonsterData Data => _data;
        public MonsterStateMachine FSM => _fsm;
        public CharacterStats Stats => _stats;

        public System.Action<MonsterFSMController> OnDeath;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _damageReceiver = GetComponent<DamageReceiver>();
            // 선택적 컴포넌트 — 보스 전용이므로 없어도 정상 동작
            _combat = GetComponent<MonsterCombat>();
            _bossPhase = GetComponent<BossPhaseController>();
        }

        /// <summary> 몬스터 초기화. MonsterData로 스탯/AI 설정, 플레이어 참조 연결. MonsterSpawner에서 호출. </summary>
        public void Initialize(MonsterData data, Transform player)
        {
            _data = data;
            _player = player;
            _spawnPosition = transform.position;

            _classProxy = ScriptableObject.CreateInstance<ClassData>();
            _classProxy.baseHp = data.maxHp;
            _classProxy.baseMp = 0;
            _classProxy.baseAtk = data.atk;
            _classProxy.baseDef = data.def;
            _stats = new CharacterStats(_classProxy, 1);

            _damageReceiver.Initialize(_stats);
            _damageReceiver.OnDeath += HandleDeath;

            _agent.speed = data.moveSpeed;

            _fsm = new MonsterStateMachine();

            // MonsterCombat 초기화 — 플레이어 참조 전달
            if (_combat != null)
                _combat.Initialize(player);

            // 보스 등급이면 BossPhaseController도 초기화
            if (data.grade == MonsterGrade.Boss && _bossPhase != null)
                _bossPhase.Initialize(data);
        }

        private void Update()
        {
            if (_fsm == null) return;

            switch (_fsm.CurrentState)
            {
                case MonsterState.Idle: UpdateIdle(); break;
                case MonsterState.Patrol: UpdatePatrol(); break;
                case MonsterState.Chase: UpdateChase(); break;
                case MonsterState.Attack: UpdateAttack(); break;
                case MonsterState.Return: UpdateReturn(); break;
            }
        }

        // 대기 → 일정 시간 후 배회, 플레이어 감지 시 추적
        private void UpdateIdle()
        {
            _patrolTimer += Time.deltaTime;
            if (_patrolTimer > 3f)
            {
                _patrolTimer = 0;
                PickPatrolTarget();
                _fsm.TransitionTo(MonsterState.Patrol);
                return;
            }
            if (IsPlayerInRange(_data.aggroRange))
                _fsm.TransitionTo(MonsterState.Chase);
        }

        // 랜덤 지점 배회, 플레이어 감지 시 추적, 도착 시 대기
        private void UpdatePatrol()
        {
            _agent.SetDestination(_patrolTarget);
            if (IsPlayerInRange(_data.aggroRange))
            {
                _fsm.TransitionTo(MonsterState.Chase);
                return;
            }
            if (_agent.remainingDistance < 0.5f)
                _fsm.TransitionTo(MonsterState.Idle);
        }

        // 플레이어 추적, 리쉬 범위 초과 시 복귀, 공격 범위 진입 시 공격
        private void UpdateChase()
        {
            if (!IsPlayerInRange(_data.leashRange) || IsOutOfLeash())
            {
                _fsm.TransitionTo(MonsterState.Return);
                return;
            }
            _agent.SetDestination(_player.position);
            if (IsPlayerInRange(_data.attackRange))
                _fsm.TransitionTo(MonsterState.Attack);
        }

        // 공격 쿨다운 기반 공격 실행, 범위 이탈 시 추적 전환
        private void UpdateAttack()
        {
            _agent.ResetPath();
            FacePlayer();
            if (!IsPlayerInRange(_data.attackRange * 1.2f))
            {
                _fsm.TransitionTo(MonsterState.Chase);
                return;
            }

            _attackTimer += Time.deltaTime;

            // 보스 페이즈가 있으면 현재 페이즈의 쿨다운 배율을 적용
            float cooldown = _bossPhase != null
                ? _bossPhase.GetCurrentAttackCooldown()
                : _data.attackCooldown;

            if (_attackTimer >= cooldown)
            {
                _attackTimer = 0;
                PerformAttack();
            }
        }

        // 스폰 지점으로 복귀, 도착 시 체력 회복 + 대기 전환
        private void UpdateReturn()
        {
            _agent.SetDestination(_spawnPosition);
            if (Vector3.Distance(transform.position, _spawnPosition) < 1f)
            {
                _stats.Heal(_stats.MaxHp);
                _fsm.TransitionTo(MonsterState.Idle);
            }
        }

        private void PerformAttack()
        {
            // MonsterCombat이 있으면 위임 — 보스 패턴 포함 처리
            if (_combat != null)
            {
                _combat.PerformAttack(_stats.Atk);
                return;
            }

            // MonsterCombat 없음 (일반/엘리트 몬스터 폴백) — 직접 데미지 적용
            var playerReceiver = _player.GetComponent<DamageReceiver>();
            if (playerReceiver != null)
                playerReceiver.ReceiveDamage(_stats.Atk);
        }

        private void HandleDeath()
        {
            _fsm.TransitionTo(MonsterState.Death);
            _agent.ResetPath();
            _agent.enabled = false;
            OnDeath?.Invoke(this);
        }

        private bool IsPlayerInRange(float range)
        {
            return Vector3.Distance(transform.position, _player.position) <= range;
        }

        private bool IsOutOfLeash()
        {
            return Vector3.Distance(transform.position, _spawnPosition) > _data.leashRange;
        }

        private void PickPatrolTarget()
        {
            Vector2 random = Random.insideUnitCircle * _data.patrolRadius;
            _patrolTarget = _spawnPosition + new Vector3(random.x, 0, random.y);
        }

        // ClassData SO 메모리 누수 방지
        private void OnDestroy()
        {
            if (_classProxy != null)
                Destroy(_classProxy);
        }

        private void FacePlayer()
        {
            Vector3 dir = (_player.position - transform.position).normalized;
            dir.y = 0;
            if (dir != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(dir);
        }
    }
}
