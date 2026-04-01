using UnityEngine;
using EverRPG.Core;
using EverRPG.Data;
using EverRPG.Services;
using EverRPG.Inventory;
using EverRPG.Quest;
using EverRPG.UI.HUD;

namespace EverRPG.Monster
{
    /// <summary> 몬스터 스포너. 지정된 몬스터를 최대 수량까지 스폰하고, 사망 시 리스폰 타이머 관리. </summary>
    public class MonsterSpawner : MonoBehaviour
    {
        [SerializeField] private MonsterData _monsterData;
        // 동시 존재 최대 수
        [SerializeField] private int _maxCount = 3;
        [SerializeField] private Transform _player;
        [SerializeField] private QuestObjectiveTracker _questTracker;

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

            // 보상 처리 (RewardService) + 드롭 아이템 바닥에 스폰
            var rewardService = ServiceLocator.Get<IRewardService>();
            var result = rewardService.ProcessMonsterKill(_monsterData);

            if (result.Items != null)
            {
                foreach (var item in result.Items)
                {
                    SpawnDropItem(monster.transform.position, item);
                }
            }

            // 에플 획득 팝업
            if (result.Eple > 0)
                DamagePopup.CreateEple(monster.transform.position, result.Eple);

            // 퀘스트 킬 목표 보고
            if (_questTracker != null)
                _questTracker.OnMonsterKilled(monster);

            // EXP 지급 — GameManager의 LevelSystem에 전달
            var gameManager = FindObjectOfType<GameManager>();
            if (gameManager != null && gameManager.LevelSystem != null)
                gameManager.LevelSystem.AddExp(result.Exp);

            Destroy(monster.gameObject, 3f);
        }

        /// <summary> 드롭 아이템을 월드에 스폰. 임시 Sphere 오브젝트 + ItemPickup 컴포넌트. </summary>
        private void SpawnDropItem(Vector3 position, ItemInstance item)
        {
            // 간단한 드롭 오브젝트 생성 (큐브 임시 사용)
            var dropObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            dropObj.transform.position = position + new Vector3(
                Random.Range(-0.5f, 0.5f), 0.5f, Random.Range(-0.5f, 0.5f));
            dropObj.transform.localScale = Vector3.one * 0.3f;
            dropObj.name = $"Drop_{item.Data.displayName}";

            // Collider를 trigger로 변경
            var collider = dropObj.GetComponent<Collider>();
            if (collider != null) collider.isTrigger = true;

            // ItemPickup 컴포넌트 추가
            var pickup = dropObj.AddComponent<ItemPickup>();
            pickup.Initialize(item.Data, item.Amount, _player);
        }
    }
}
