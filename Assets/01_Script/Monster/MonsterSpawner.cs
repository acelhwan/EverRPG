using UnityEngine;
using AcelRPG.Data;

namespace AcelRPG.Monster
{
    /// <summary> 몬스터 스포너. 지정된 몬스터를 최대 수량까지 스폰하고, 사망 시 리스폰 타이머 관리. </summary>
    public class MonsterSpawner : MonoBehaviour
    {
        [SerializeField] private MonsterData _monsterData;
        // 동시 존재 최대 수
        [SerializeField] private int _maxCount = 3;
        [SerializeField] private Transform _player;

        private int _aliveCount;
        private float _respawnTimer;
        // 리스폰 대기 중인 수
        private int _pendingRespawns;

        private void Start()
        {
            for (int i = 0; i < _maxCount; i++)
                SpawnMonster();
        }

        private void Update()
        {
            if (_pendingRespawns > 0)
            {
                _respawnTimer += Time.deltaTime;
                if (_respawnTimer >= _monsterData.respawnTime)
                {
                    _respawnTimer = 0;
                    _pendingRespawns--;
                    SpawnMonster();
                }
            }
        }

        private void SpawnMonster()
        {
            Vector2 offset = Random.insideUnitCircle * 3f;
            Vector3 spawnPos = transform.position + new Vector3(offset.x, 0, offset.y);

            GameObject monster = Instantiate(_monsterData.prefab, spawnPos, Quaternion.identity);
            var controller = monster.GetComponent<MonsterFSMController>();
            if (controller == null)
                controller = monster.AddComponent<MonsterFSMController>();

            controller.Initialize(_monsterData, _player);
            controller.OnDeath += HandleMonsterDeath;
            _aliveCount++;
        }

        private void HandleMonsterDeath(MonsterFSMController monster)
        {
            _aliveCount--;
            _pendingRespawns++;
            Destroy(monster.gameObject, 3f);
        }
    }
}
