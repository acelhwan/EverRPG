using UnityEngine;
using EverRPG.Core;
using EverRPG.Data;
using EverRPG.Services;
using EverRPG.Quest;

namespace EverRPG.Inventory
{
    /// <summary> 필드 드롭 아이템 오브젝트. 플레이어 접근 시 자동 획득하여 인벤토리에 추가. </summary>
    public class ItemPickup : MonoBehaviour
    {
        [SerializeField] private float _pickupRange = 1.5f;
        [SerializeField] private bool _autoPickup = true;

        private ItemData _item;
        private int _amount;
        private Transform _player;

        /// <summary> 드롭 아이템 초기화. MonsterSpawner에서 사망 시 생성하여 호출. </summary>
        public void Initialize(ItemData item, int amount, Transform player)
        {
            _item = item;
            _amount = amount;
            _player = player;
        }

        private void Update()
        {
            if (_player == null || _item == null) return;
            if (!_autoPickup) return;

            float dist = Vector3.Distance(transform.position, _player.position);
            if (dist <= _pickupRange)
                Pickup();
        }

        /// <summary> 아이템 획득 실행. ItemInstance를 생성하여 인벤토리에 추가, 성공 시 오브젝트 파괴. </summary>
        public void Pickup()
        {
            var inventory = ServiceLocator.Get<IInventoryService>();
            var instance = ItemInstance.CreateSimple(_item, _amount);
            if (inventory.AddItem(instance))
            {
                // 퀘스트 수집 목표 보고
                var questTracker = FindObjectOfType<QuestObjectiveTracker>();
                if (questTracker != null)
                    questTracker.OnItemCollected(_item.itemId);

                Destroy(gameObject);
            }
        }
    }
}
