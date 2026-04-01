using UnityEngine;

namespace AcelRPG.Data
{
    /// <summary> 런타임 아이템 인스턴스. ItemData(템플릿)를 참조하며 개별 랜덤 스탯을 보유. </summary>
    [System.Serializable]
    public class ItemInstance
    {
        /// <summary> 아이템 템플릿 참조 </summary>
        public ItemData Data;

        /// <summary> 수량 (스택 가능 아이템용) </summary>
        public int Amount;

        /// <summary> 고유 ID (장비 아이템 구분용, GUID) </summary>
        public string UniqueId;

        // === 장비 랜덤 보너스 스탯 (드롭 시 결정, 비장비는 0) ===
        /// <summary> 랜덤 추가 공격력 </summary>
        public int RandomBonusAtk;
        /// <summary> 랜덤 추가 방어력 </summary>
        public int RandomBonusDef;
        /// <summary> 랜덤 추가 HP </summary>
        public int RandomBonusHp;
        /// <summary> 랜덤 추가 MP </summary>
        public int RandomBonusMp;

        // === 최종 스탯 (기본 + 랜덤) ===
        /// <summary> 최종 공격력 = ItemData.bonusAtk + RandomBonusAtk </summary>
        public int TotalAtk => Data.bonusAtk + RandomBonusAtk;
        /// <summary> 최종 방어력 = ItemData.bonusDef + RandomBonusDef </summary>
        public int TotalDef => Data.bonusDef + RandomBonusDef;
        /// <summary> 최종 HP = ItemData.bonusHp + RandomBonusHp </summary>
        public int TotalHp => Data.bonusHp + RandomBonusHp;
        /// <summary> 최종 MP = ItemData.bonusMp + RandomBonusMp </summary>
        public int TotalMp => Data.bonusMp + RandomBonusMp;

        /// <summary> 비장비/소비 아이템용 간편 생성 </summary>
        public static ItemInstance CreateSimple(ItemData data, int amount = 1)
        {
            return new ItemInstance
            {
                Data = data,
                Amount = amount,
                UniqueId = System.Guid.NewGuid().ToString()
            };
        }

        /// <summary> 장비 아이템 생성. ItemData의 랜덤 범위에서 보너스 스탯 결정. </summary>
        public static ItemInstance CreateEquipment(ItemData data)
        {
            return new ItemInstance
            {
                Data = data,
                Amount = 1,
                UniqueId = System.Guid.NewGuid().ToString(),
                RandomBonusAtk = Random.Range(data.bonusAtkMin, data.bonusAtkMax + 1),
                RandomBonusDef = Random.Range(data.bonusDefMin, data.bonusDefMax + 1),
                RandomBonusHp = Random.Range(data.bonusHpMin, data.bonusHpMax + 1),
                RandomBonusMp = Random.Range(data.bonusMpMin, data.bonusMpMax + 1),
            };
        }
    }
}
