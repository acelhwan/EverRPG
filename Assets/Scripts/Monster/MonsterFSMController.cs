using UnityEngine;
using UnityEngine.AI;
using AcelRPG.Character;
using AcelRPG.Data;

namespace AcelRPG.Monster
{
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
        private float _attackTimer;
        private float _patrolTimer;
        private Vector3 _patrolTarget;

        public MonsterData Data => _data;
        public MonsterStateMachine FSM => _fsm;
        public CharacterStats Stats => _stats;

        public System.Action<MonsterFSMController> OnDeath;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _damageReceiver = GetComponent<DamageReceiver>();
        }

        public void Initialize(MonsterData data, Transform player)
        {
            _data = data;
            _player = player;
            _spawnPosition = transform.position;

            var classProxy = ScriptableObject.CreateInstance<ClassData>();
            classProxy.baseHp = data.maxHp;
            classProxy.baseMp = 0;
            classProxy.baseAtk = data.atk;
            classProxy.baseDef = data.def;
            _stats = new CharacterStats(classProxy, 1);

            _damageReceiver.Initialize(_stats);
            _damageReceiver.OnDeath += HandleDeath;

            _agent.speed = data.moveSpeed;

            _fsm = new MonsterStateMachine();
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
            if (_attackTimer >= _data.attackCooldown)
            {
                _attackTimer = 0;
                PerformAttack();
            }
        }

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

        private void FacePlayer()
        {
            Vector3 dir = (_player.position - transform.position).normalized;
            dir.y = 0;
            if (dir != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(dir);
        }
    }
}
