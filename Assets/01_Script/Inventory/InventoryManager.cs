using UnityEngine;
using AcelRPG.Core;
using AcelRPG.Data;
using AcelRPG.Services;

namespace AcelRPG.Inventory
{
    public class InventoryManager : MonoBehaviour
    {
        public System.Action OnInventoryChanged;

        private IInventoryService _service;

        private void Awake()
        {
            _service = ServiceLocator.Get<IInventoryService>();
        }

        public bool AddItem(ItemData item, int amount = 1)
        {
            bool result = _service.AddItem(item, amount);
            if (result) OnInventoryChanged?.Invoke();
            return result;
        }

        public bool RemoveItem(ItemData item, int amount = 1)
        {
            bool result = _service.RemoveItem(item, amount);
            if (result) OnInventoryChanged?.Invoke();
            return result;
        }

        public bool UseItem(ItemData item)
        {
            bool result = _service.UseItem(item);
            if (result) OnInventoryChanged?.Invoke();
            return result;
        }
    }
}
