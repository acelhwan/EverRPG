using System.Collections.Generic;
using System.Linq;
using AcelRPG.Data;

namespace AcelRPG.Services
{
    /// <summary> 로컬 인벤토리 서비스 구현. MVP용. 메모리에서 인벤토리를 관리한다. </summary>
    public class LocalInventoryService : IInventoryService
    {
        private readonly List<InventorySlot> _slots = new();
        private readonly Dictionary<EquipSlot, ItemData> _equipped = new();
        private readonly int _maxSlots;

        public int MaxSlots => _maxSlots;

        public LocalInventoryService(int maxSlots = 50)
        {
            _maxSlots = maxSlots;
        }

        public bool AddItem(ItemData item, int amount = 1)
        {
            if (item.stackable)
            {
                var existing = _slots.FirstOrDefault(s => s.Item == item);
                if (existing != null)
                {
                    existing.Amount += amount;
                    return true;
                }
            }
            if (_slots.Count >= _maxSlots) return false;
            _slots.Add(new InventorySlot { Item = item, Amount = amount });
            return true;
        }

        public bool RemoveItem(ItemData item, int amount = 1)
        {
            var slot = _slots.FirstOrDefault(s => s.Item == item);
            if (slot == null || slot.Amount < amount) return false;
            slot.Amount -= amount;
            if (slot.Amount <= 0) _slots.Remove(slot);
            return true;
        }

        public int GetItemCount(ItemData item)
        {
            var slot = _slots.FirstOrDefault(s => s.Item == item);
            return slot?.Amount ?? 0;
        }

        public List<InventorySlot> GetAllItems() => new(_slots);
        public bool HasSpace() => _slots.Count < _maxSlots;

        public ItemData GetEquipped(EquipSlot slot)
        {
            return _equipped.TryGetValue(slot, out var item) ? item : null;
        }

        public bool Equip(ItemData item)
        {
            if (item.itemType != ItemType.Equipment) return false;
            if (item.equipSlot == EquipSlot.None) return false;
            if (_equipped.TryGetValue(item.equipSlot, out var current))
                AddItem(current);
            RemoveItem(item);
            _equipped[item.equipSlot] = item;
            return true;
        }

        public ItemData Unequip(EquipSlot slot)
        {
            if (!_equipped.TryGetValue(slot, out var item)) return null;
            if (!HasSpace()) return null;
            _equipped.Remove(slot);
            AddItem(item);
            return item;
        }

        public bool UseItem(ItemData item)
        {
            if (item.itemType != ItemType.Consumable) return false;
            return RemoveItem(item);
        }
    }
}
