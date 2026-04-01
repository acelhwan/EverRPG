using System.Collections.Generic;
using AcelRPG.Data;

namespace AcelRPG.Services
{
    public class InventorySlot
    {
        public ItemData Item;
        public int Amount;
    }

    public interface IInventoryService
    {
        bool AddItem(ItemData item, int amount = 1);
        bool RemoveItem(ItemData item, int amount = 1);
        int GetItemCount(ItemData item);
        List<InventorySlot> GetAllItems();
        bool HasSpace();
        int MaxSlots { get; }
        ItemData GetEquipped(EquipSlot slot);
        bool Equip(ItemData item);
        ItemData Unequip(EquipSlot slot);
        bool UseItem(ItemData item);
    }
}
