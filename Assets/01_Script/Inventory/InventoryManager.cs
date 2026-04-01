using UnityEngine;
using EverRPG.Core;
using EverRPG.Data;
using EverRPG.Services;

namespace EverRPG.Inventory
{
    /// <summary> 인벤토리 매니저. IInventoryService의 MonoBehaviour 래퍼. UI 갱신 이벤트를 발생시킨다. </summary>
    public class InventoryManager : MonoBehaviour
    {
        public System.Action OnInventoryChanged;

        private IInventoryService _service;

        private void Awake()
        {
            _service = ServiceLocator.Get<IInventoryService>();
        }

        /// <summary> 아이템 인스턴스를 인벤토리에 추가. 성공 시 OnInventoryChanged 이벤트 발생. </summary>
        public bool AddItem(ItemInstance item)
        {
            bool result = _service.AddItem(item);
            if (result) OnInventoryChanged?.Invoke();
            return result;
        }

        /// <summary> 아이템 인스턴스를 인벤토리에서 제거. 성공 시 OnInventoryChanged 이벤트 발생. </summary>
        public bool RemoveItem(ItemInstance item, int amount = 1)
        {
            bool result = _service.RemoveItem(item, amount);
            if (result) OnInventoryChanged?.Invoke();
            return result;
        }

        /// <summary> 소비 아이템 사용. 성공 시 OnInventoryChanged 이벤트 발생. </summary>
        public bool UseItem(ItemInstance item)
        {
            bool result = _service.UseItem(item);
            if (result) OnInventoryChanged?.Invoke();
            return result;
        }
    }
}
