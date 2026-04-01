using UnityEngine;
using EverRPG.Data;
using EverRPG.Services;

namespace EverRPG.Core
{
    /// <summary> 상점 매니저. NPC 상점에서 아이템 구매/판매를 처리. </summary>
    public class ShopManager : MonoBehaviour
    {
        private IInventoryService _inventory;

        public System.Action OnTransactionComplete;

        private void Awake()
        {
            _inventory = ServiceLocator.Get<IInventoryService>();
        }

        /// <summary> 아이템 구매. 에플 차감 → 인벤토리에 추가. </summary>
        public bool BuyItem(ItemData item, int amount = 1)
        {
            int totalCost = item.buyPrice * amount;
            if (!_inventory.SpendEple(totalCost)) return false;

            var instance = ItemInstance.CreateSimple(item, amount);
            if (!_inventory.AddItem(instance))
            {
                // 인벤토리 꽉 참 — 에플 환불
                _inventory.AddEple(totalCost);
                return false;
            }

            OnTransactionComplete?.Invoke();
            return true;
        }

        /// <summary> 아이템 판매. 인벤토리에서 제거 → 에플 획득. </summary>
        public bool SellItem(ItemInstance item, int amount = 1)
        {
            int totalPrice = item.Data.sellPrice * amount;

            if (!_inventory.RemoveItem(item, amount)) return false;

            _inventory.AddEple(totalPrice);
            OnTransactionComplete?.Invoke();
            return true;
        }
    }
}
