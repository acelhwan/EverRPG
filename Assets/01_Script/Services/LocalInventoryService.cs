using System.Collections.Generic;
using System.Linq;
using EverRPG.Data;
using EverRPG.Save;

namespace EverRPG.Services
{
    /// <summary> 로컬 인벤토리 서비스 구현. MVP용. 메모리에서 인벤토리를 관리한다. </summary>
    public class LocalInventoryService : IInventoryService
    {
        private readonly List<ItemInstance> _items = new();
        private readonly Dictionary<EquipSlot, ItemInstance> _equipped = new();
        private readonly int _maxSlots;
        private int _eple;

        public int MaxSlots => _maxSlots;
        public int Eple => _eple;

        public LocalInventoryService(int maxSlots = 50)
        {
            _maxSlots = maxSlots;
        }

        public bool AddItem(ItemInstance item)
        {
            // 스택 가능 아이템은 기존 슬롯에 합산
            if (item.Data.stackable)
            {
                var existing = _items.FirstOrDefault(i => i.Data == item.Data);
                if (existing != null)
                {
                    existing.Amount += item.Amount;
                    return true;
                }
            }

            if (_items.Count >= _maxSlots) return false;
            _items.Add(item);
            return true;
        }

        public bool RemoveItem(ItemInstance item, int amount = 1)
        {
            if (item.Data.stackable)
            {
                var existing = _items.FirstOrDefault(i => i.Data == item.Data);
                if (existing == null || existing.Amount < amount) return false;
                existing.Amount -= amount;
                if (existing.Amount <= 0) _items.Remove(existing);
                return true;
            }
            else
            {
                // 비스택 아이템은 UniqueId로 찾아서 제거
                var target = _items.FirstOrDefault(i => i.UniqueId == item.UniqueId);
                if (target == null) return false;
                _items.Remove(target);
                return true;
            }
        }

        public int GetItemCount(ItemData data)
        {
            return _items.Where(i => i.Data == data).Sum(i => i.Amount);
        }

        public List<ItemInstance> GetAllItems() => new(_items);
        public bool HasSpace() => _items.Count < _maxSlots;

        public ItemInstance GetEquipped(EquipSlot slot)
        {
            return _equipped.TryGetValue(slot, out var item) ? item : null;
        }

        public bool Equip(ItemInstance item)
        {
            if (item.Data.itemType != ItemType.Equipment) return false;
            if (item.Data.equipSlot == EquipSlot.None) return false;

            // 기존 장비 해제 → 가방으로
            if (_equipped.TryGetValue(item.Data.equipSlot, out var current))
                AddItem(current);

            // 가방에서 제거 → 장착
            RemoveItem(item);
            _equipped[item.Data.equipSlot] = item;
            return true;
        }

        public ItemInstance Unequip(EquipSlot slot)
        {
            if (!_equipped.TryGetValue(slot, out var item)) return null;
            if (!HasSpace()) return null;
            _equipped.Remove(slot);
            AddItem(item);
            return item;
        }

        public bool UseItem(ItemInstance item)
        {
            if (item.Data.itemType != ItemType.Consumable) return false;
            return RemoveItem(item);
        }

        // Currency
        public void AddEple(int amount)
        {
            _eple += amount;
        }

        public bool SpendEple(int amount)
        {
            if (_eple < amount) return false;
            _eple -= amount;
            return true;
        }

        /// <summary> SaveData에서 인벤토리를 복원한다. 게임 로드 시 호출. </summary>
        public void LoadFromSave(System.Collections.Generic.List<Save.SavedItem> savedItems,
            System.Collections.Generic.List<Save.SavedEquipment> savedEquipment,
            int savedEple,
            System.Func<string, ItemData> itemLookup)
        {
            _items.Clear();
            _equipped.Clear();
            _eple = savedEple;

            if (savedItems != null)
            {
                foreach (var saved in savedItems)
                {
                    var itemData = itemLookup(saved.itemId);
                    if (itemData == null) continue;

                    if (itemData.itemType == ItemType.Equipment)
                        _items.Add(ItemInstance.CreateEquipment(itemData));
                    else
                        _items.Add(ItemInstance.CreateSimple(itemData, saved.amount));
                }
            }

            if (savedEquipment != null)
            {
                foreach (var saved in savedEquipment)
                {
                    var itemData = itemLookup(saved.itemId);
                    if (itemData == null) continue;

                    if (System.Enum.TryParse<EquipSlot>(saved.slotName, out var slot))
                    {
                        _equipped[slot] = ItemInstance.CreateEquipment(itemData);
                    }
                }
            }
        }

        /// <summary> 현재 인벤토리 상태를 SaveData 형식으로 내보낸다. </summary>
        public (System.Collections.Generic.List<Save.SavedItem> items,
                System.Collections.Generic.List<Save.SavedEquipment> equipment) ExportToSave()
        {
            var savedItems = new System.Collections.Generic.List<Save.SavedItem>();
            foreach (var item in _items)
            {
                savedItems.Add(new Save.SavedItem
                {
                    itemId = item.Data.itemId,
                    amount = item.Amount
                });
            }

            var savedEquipment = new System.Collections.Generic.List<Save.SavedEquipment>();
            foreach (var kvp in _equipped)
            {
                savedEquipment.Add(new Save.SavedEquipment
                {
                    slotName = kvp.Key.ToString(),
                    itemId = kvp.Value.Data.itemId
                });
            }

            return (savedItems, savedEquipment);
        }
    }
}
