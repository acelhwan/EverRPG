using UnityEngine;

namespace AcelRPG.Data
{
    public enum ItemType { Equipment, Consumable, Quest, Material }
    public enum ItemGrade { Common, Uncommon, Rare, Epic, Legendary }
    public enum EquipSlot { None, Weapon, Helmet, Chest, Pants, Gloves, Boots, Accessory }

    [CreateAssetMenu(menuName = "AcelRPG/Data/Item")]
    public class ItemData : ScriptableObject
    {
        [Header("Basic Info")]
        public string itemId;
        public string displayName;
        [TextArea] public string description;
        public Sprite icon;

        [Header("Classification")]
        public ItemType itemType;
        public ItemGrade grade;
        public EquipSlot equipSlot;

        [Header("Stack")]
        public bool stackable;
        public int maxStack = 99;

        [Header("Equipment Stats")]
        public int bonusAtk;
        public int bonusDef;
        public int bonusHp;
        public int bonusMp;

        [Header("Consumable Effect")]
        public int healHp;
        public int healMp;
        public float buffDuration;

        [Header("Economy")]
        public int buyPrice;
        public int sellPrice;
    }
}
