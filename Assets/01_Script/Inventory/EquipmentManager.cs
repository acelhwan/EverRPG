using UnityEngine;
using EverRPG.Core;
using EverRPG.Character;
using EverRPG.Data;
using EverRPG.Services;

namespace EverRPG.Inventory
{
    /// <summary> 장비 관리자. 장비 장착/해제 시 스탯 재계산을 담당. </summary>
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

        /// <summary> 아이템 장착. 성공 시 전체 장비 보너스 재계산. </summary>
        public bool Equip(ItemInstance item)
        {
            bool result = _service.Equip(item);
            if (result)
            {
                RecalculateStats();
                OnEquipmentChanged?.Invoke();
            }
            return result;
        }

        /// <summary> 장비 해제. 가방에 공간 없으면 null 반환. </summary>
        public ItemInstance Unequip(EquipSlot slot)
        {
            var item = _service.Unequip(slot);
            if (item != null)
            {
                RecalculateStats();
                OnEquipmentChanged?.Invoke();
            }
            return item;
        }

        // 모든 장비 슬롯의 보너스를 합산하여 CharacterStats에 반영
        private void RecalculateStats()
        {
            int totalAtk = 0, totalDef = 0, totalHp = 0, totalMp = 0;
            foreach (EquipSlot slot in System.Enum.GetValues(typeof(EquipSlot)))
            {
                if (slot == EquipSlot.None) continue;
                var equipped = _service.GetEquipped(slot);
                if (equipped == null) continue;
                // 기본 스탯 + 랜덤 보너스 합산
                totalAtk += equipped.TotalAtk;
                totalDef += equipped.TotalDef;
                totalHp += equipped.TotalHp;
                totalMp += equipped.TotalMp;
            }
            _stats.SetEquipmentBonus(totalAtk, totalDef, totalHp, totalMp);
        }
    }
}
