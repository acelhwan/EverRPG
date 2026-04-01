using UnityEngine;
using AcelRPG.Core;
using AcelRPG.Character;
using AcelRPG.Data;
using AcelRPG.Services;

namespace AcelRPG.Inventory
{
    public class EquipmentManager : MonoBehaviour
    {
        private IInventoryService _service;
        private CharacterStats _stats;

        public System.Action OnEquipmentChanged;

        public void Initialize(CharacterStats stats)
        {
            _service = ServiceLocator.Get<IInventoryService>();
            _stats = stats;
        }

        public bool Equip(ItemData item)
        {
            bool result = _service.Equip(item);
            if (result)
            {
                RecalculateStats();
                OnEquipmentChanged?.Invoke();
            }
            return result;
        }

        public ItemData Unequip(EquipSlot slot)
        {
            var item = _service.Unequip(slot);
            if (item != null)
            {
                RecalculateStats();
                OnEquipmentChanged?.Invoke();
            }
            return item;
        }

        private void RecalculateStats()
        {
            int totalAtk = 0, totalDef = 0, totalHp = 0, totalMp = 0;
            foreach (EquipSlot slot in System.Enum.GetValues(typeof(EquipSlot)))
            {
                if (slot == EquipSlot.None) continue;
                var equipped = _service.GetEquipped(slot);
                if (equipped == null) continue;
                totalAtk += equipped.bonusAtk;
                totalDef += equipped.bonusDef;
                totalHp += equipped.bonusHp;
                totalMp += equipped.bonusMp;
            }
            _stats.SetEquipmentBonus(totalAtk, totalDef, totalHp, totalMp);
        }
    }
}
