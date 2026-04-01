using UnityEngine;

namespace EverRPG.Data
{
    public enum ItemType
    {
        Equipment,  // 장비 아이템
        Consumable, // 소비 아이템
        Quest,      // 퀘스트 아이템
        Material    // 재료 아이템
    }

    public enum ItemGrade
    {
        Common,    // 일반 (흰색)
        Uncommon,  // 고급 (초록)
        Rare,      // 희귀 (파랑)
        Epic,      // 영웅 (보라)
        Legendary  // 전설 (주황)
    }

    public enum EquipSlot
    {
        None,       // 장착 불가
        Weapon,     // 무기
        Helmet,     // 투구
        Chest,      // 상의
        Pants,      // 하의
        Gloves,     // 장갑
        Boots,      // 신발
        Accessory   // 악세서리
    }

    /// <summary> 아이템 데이터 SO. 장비/소비/퀘스트/재료 아이템의 공통 데이터 정의. </summary>
    [CreateAssetMenu(menuName = "EverRPG/Data/Item")]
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

        [Header("Equipment Random Bonus Range (드롭 시 랜덤 결정)")]
        public int bonusAtkMin;
        public int bonusAtkMax;
        public int bonusDefMin;
        public int bonusDefMax;
        public int bonusHpMin;
        public int bonusHpMax;
        public int bonusMpMin;
        public int bonusMpMax;

        [Header("Consumable Effect")]
        public int healHp;
        public int healMp;
        public float buffDuration;

        [Header("Economy")]
        public int buyPrice;
        public int sellPrice;
    }
}
