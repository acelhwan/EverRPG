using System.Collections.Generic;
using AcelRPG.Data;

namespace AcelRPG.Services
{
    /// <summary> 인벤토리 슬롯. 아이템과 수량을 묶는 단위. </summary>
    public class InventorySlot
    {
        public ItemData Item;
        public int Amount;
    }

    /// <summary> 인벤토리 서비스 인터페이스. MVP는 로컬, 이후 서버 구현체로 교체. </summary>
    public interface IInventoryService
    {
        /// <summary> 아이템을 인벤토리에 추가. 스택 가능 아이템은 기존 슬롯에 합산. </summary>
        bool AddItem(ItemData item, int amount = 1);

        /// <summary> 아이템을 인벤토리에서 제거. 수량 부족 시 false 반환. </summary>
        bool RemoveItem(ItemData item, int amount = 1);

        /// <summary> 특정 아이템의 보유 수량 조회. </summary>
        int GetItemCount(ItemData item);

        /// <summary> 전체 인벤토리 슬롯 목록 반환. </summary>
        List<InventorySlot> GetAllItems();

        /// <summary> 빈 슬롯이 있는지 확인. </summary>
        bool HasSpace();

        int MaxSlots { get; }

        /// <summary> 특정 장비 슬롯에 장착된 아이템 조회. </summary>
        ItemData GetEquipped(EquipSlot slot);

        /// <summary> 아이템을 장비 슬롯에 장착. 기존 장비는 가방으로 이동. </summary>
        bool Equip(ItemData item);

        /// <summary> 장비 슬롯에서 해제하여 가방으로 이동. </summary>
        ItemData Unequip(EquipSlot slot);

        /// <summary> 소비 아이템 사용. 수량 1 차감. </summary>
        bool UseItem(ItemData item);
    }
}
