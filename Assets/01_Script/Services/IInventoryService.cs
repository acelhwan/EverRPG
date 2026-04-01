using System.Collections.Generic;
using EverRPG.Data;

namespace EverRPG.Services
{
    /// <summary> 인벤토리 서비스 인터페이스. MVP는 로컬, 이후 서버 구현체로 교체. </summary>
    public interface IInventoryService
    {
        /// <summary> 아이템 인스턴스를 인벤토리에 추가. 스택 가능 아이템은 기존 슬롯에 합산. </summary>
        bool AddItem(ItemInstance item);
        /// <summary> 아이템 인스턴스를 인벤토리에서 제거. </summary>
        bool RemoveItem(ItemInstance item, int amount = 1);
        /// <summary> 특정 ItemData의 보유 수량 조회. </summary>
        int GetItemCount(ItemData data);
        /// <summary> 전체 인벤토리 아이템 목록 반환. </summary>
        List<ItemInstance> GetAllItems();
        /// <summary> 빈 슬롯이 있는지 확인. </summary>
        bool HasSpace();
        /// <summary> 최대 슬롯 수 </summary>
        int MaxSlots { get; }

        // Equipment
        /// <summary> 특정 장비 슬롯에 장착된 아이템 조회. </summary>
        ItemInstance GetEquipped(EquipSlot slot);
        /// <summary> 아이템을 장비 슬롯에 장착. 기존 장비는 가방으로 이동. </summary>
        bool Equip(ItemInstance item);
        /// <summary> 장비 슬롯에서 해제하여 가방으로 이동. </summary>
        ItemInstance Unequip(EquipSlot slot);
        /// <summary> 소비 아이템 사용. 수량 1 차감. </summary>
        bool UseItem(ItemInstance item);

        // Currency
        /// <summary> 현재 에플(화폐) 보유량 </summary>
        int Eple { get; }
        /// <summary> 에플 추가 </summary>
        void AddEple(int amount);
        /// <summary> 에플 차감. 부족하면 false. </summary>
        bool SpendEple(int amount);
    }
}
