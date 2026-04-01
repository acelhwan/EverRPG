using UnityEngine;
using AcelRPG.Core;
using AcelRPG.Data;
using AcelRPG.Services;

namespace AcelRPG.Inventory
{
    public class ItemPickup : MonoBehaviour
    {
        [SerializeField] private float _pickupRange = 1.5f;
        [SerializeField] private bool _autoPickup = true;

        private ItemData _item;
        private int _amount;
        private Transform _player;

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

        public void Pickup()
        {
            var inventory = ServiceLocator.Get<IInventoryService>();
            if (inventory.AddItem(_item, _amount))
            {
                Destroy(gameObject);
            }
        }
    }
}
