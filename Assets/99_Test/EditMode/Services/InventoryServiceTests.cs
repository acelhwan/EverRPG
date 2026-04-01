using NUnit.Framework;
using UnityEngine;
using EverRPG.Data;
using EverRPG.Services;

namespace EverRPG.Tests.Services
{
    /// <summary> LocalInventoryService 단위 테스트. ItemInstance 기반 인벤토리 동작 검증. </summary>
    public class InventoryServiceTests
    {
        private LocalInventoryService _service;
        private ItemData _swordData;
        private ItemData _potionData;

        [SetUp]
        public void SetUp()
        {
            _service = new LocalInventoryService(maxSlots: 10);

            // 장비 아이템 템플릿
            _swordData = ScriptableObject.CreateInstance<ItemData>();
            _swordData.itemId = "weapon_sword";
            _swordData.itemType = ItemType.Equipment;
            _swordData.equipSlot = EquipSlot.Weapon;
            _swordData.stackable = false;
            _swordData.bonusAtk = 10;

            // 소비 아이템 템플릿
            _potionData = ScriptableObject.CreateInstance<ItemData>();
            _potionData.itemId = "consumable_hp_potion";
            _potionData.itemType = ItemType.Consumable;
            _potionData.stackable = true;
            _potionData.maxStack = 99;
            _potionData.healHp = 50;
        }

        [Test]
        public void AddItem_NonStackable_OccupiesSlot()
        {
            // 장비 아이템 추가 → 슬롯 1개 차지
            var sword = ItemInstance.CreateEquipment(_swordData);
            bool result = _service.AddItem(sword);
            Assert.IsTrue(result);
            Assert.AreEqual(1, _service.GetItemCount(_swordData));
        }

        [Test]
        public void AddItem_Stackable_IncrementsAmount()
        {
            // 스택 가능 아이템 → 같은 슬롯에 수량 합산
            var potion1 = ItemInstance.CreateSimple(_potionData, 5);
            var potion2 = ItemInstance.CreateSimple(_potionData, 3);
            _service.AddItem(potion1);
            _service.AddItem(potion2);
            Assert.AreEqual(8, _service.GetItemCount(_potionData));
        }

        [Test]
        public void RemoveItem_DecreasesCount()
        {
            // 수량 차감
            var potion = ItemInstance.CreateSimple(_potionData, 10);
            _service.AddItem(potion);
            _service.RemoveItem(potion, 3);
            Assert.AreEqual(7, _service.GetItemCount(_potionData));
        }

        [Test]
        public void RemoveItem_AllStack_RemovesSlot()
        {
            // 전체 수량 제거 → 슬롯 제거
            var potion = ItemInstance.CreateSimple(_potionData, 5);
            _service.AddItem(potion);
            _service.RemoveItem(potion, 5);
            Assert.AreEqual(0, _service.GetItemCount(_potionData));
            Assert.AreEqual(0, _service.GetAllItems().Count);
        }

        [Test]
        public void AddItem_FullInventory_ReturnsFalse()
        {
            // 인벤토리 가득 참 → 추가 실패
            for (int i = 0; i < 10; i++)
            {
                var itemData = ScriptableObject.CreateInstance<ItemData>();
                itemData.itemId = $"item_{i}";
                itemData.stackable = false;
                _service.AddItem(ItemInstance.CreateSimple(itemData));
            }
            var extraSword = ItemInstance.CreateEquipment(_swordData);
            Assert.IsFalse(_service.AddItem(extraSword));
        }

        [Test]
        public void Equip_MovesItemFromBagToSlot()
        {
            // 장착 → 가방에서 제거, 장비 슬롯에 등록
            var sword = ItemInstance.CreateEquipment(_swordData);
            _service.AddItem(sword);
            _service.Equip(sword);
            Assert.AreEqual(sword, _service.GetEquipped(EquipSlot.Weapon));
            Assert.AreEqual(0, _service.GetItemCount(_swordData));
        }

        [Test]
        public void Unequip_MovesItemBackToBag()
        {
            // 해제 → 장비 슬롯에서 제거, 가방으로 이동
            var sword = ItemInstance.CreateEquipment(_swordData);
            _service.AddItem(sword);
            _service.Equip(sword);
            var unequipped = _service.Unequip(EquipSlot.Weapon);
            Assert.AreEqual(sword, unequipped);
            Assert.IsNull(_service.GetEquipped(EquipSlot.Weapon));
            Assert.AreEqual(1, _service.GetItemCount(_swordData));
        }

        [Test]
        public void Eple_AddAndSpend()
        {
            // 에플 화폐 추가/차감
            _service.AddEple(100);
            Assert.AreEqual(100, _service.Eple);
            bool spent = _service.SpendEple(30);
            Assert.IsTrue(spent);
            Assert.AreEqual(70, _service.Eple);
        }

        [Test]
        public void Eple_SpendMoreThanBalance_ReturnsFalse()
        {
            // 에플 부족 시 차감 실패
            _service.AddEple(50);
            bool spent = _service.SpendEple(100);
            Assert.IsFalse(spent);
            Assert.AreEqual(50, _service.Eple);
        }
    }
}
