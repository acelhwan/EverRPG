using NUnit.Framework;
using UnityEngine;
using AcelRPG.Data;
using AcelRPG.Services;

namespace AcelRPG.Tests.Services
{
    public class InventoryServiceTests
    {
        private LocalInventoryService _service;
        private ItemData _sword;
        private ItemData _potion;

        [SetUp]
        public void SetUp()
        {
            _service = new LocalInventoryService(maxSlots: 10);

            _sword = ScriptableObject.CreateInstance<ItemData>();
            _sword.itemId = "weapon_sword";
            _sword.itemType = ItemType.Equipment;
            _sword.equipSlot = EquipSlot.Weapon;
            _sword.stackable = false;

            _potion = ScriptableObject.CreateInstance<ItemData>();
            _potion.itemId = "consumable_hp_potion";
            _potion.itemType = ItemType.Consumable;
            _potion.stackable = true;
            _potion.maxStack = 99;
            _potion.healHp = 50;
        }

        [Test]
        public void AddItem_NonStackable_OccupiesSlot()
        {
            bool result = _service.AddItem(_sword);
            Assert.IsTrue(result);
            Assert.AreEqual(1, _service.GetItemCount(_sword));
        }

        [Test]
        public void AddItem_Stackable_IncrementsAmount()
        {
            _service.AddItem(_potion, 5);
            _service.AddItem(_potion, 3);
            Assert.AreEqual(8, _service.GetItemCount(_potion));
        }

        [Test]
        public void RemoveItem_DecreasesCount()
        {
            _service.AddItem(_potion, 10);
            _service.RemoveItem(_potion, 3);
            Assert.AreEqual(7, _service.GetItemCount(_potion));
        }

        [Test]
        public void RemoveItem_AllStack_RemovesSlot()
        {
            _service.AddItem(_potion, 5);
            _service.RemoveItem(_potion, 5);
            Assert.AreEqual(0, _service.GetItemCount(_potion));
            Assert.AreEqual(0, _service.GetAllItems().Count);
        }

        [Test]
        public void AddItem_FullInventory_ReturnsFalse()
        {
            for (int i = 0; i < 10; i++)
            {
                var item = ScriptableObject.CreateInstance<ItemData>();
                item.itemId = $"item_{i}";
                item.stackable = false;
                _service.AddItem(item);
            }
            Assert.IsFalse(_service.AddItem(_sword));
        }

        [Test]
        public void Equip_MovesItemFromBagToSlot()
        {
            _service.AddItem(_sword);
            _service.Equip(_sword);
            Assert.AreEqual(_sword, _service.GetEquipped(EquipSlot.Weapon));
            Assert.AreEqual(0, _service.GetItemCount(_sword));
        }

        [Test]
        public void Unequip_MovesItemBackToBag()
        {
            _service.AddItem(_sword);
            _service.Equip(_sword);
            var unequipped = _service.Unequip(EquipSlot.Weapon);
            Assert.AreEqual(_sword, unequipped);
            Assert.IsNull(_service.GetEquipped(EquipSlot.Weapon));
            Assert.AreEqual(1, _service.GetItemCount(_sword));
        }
    }
}
