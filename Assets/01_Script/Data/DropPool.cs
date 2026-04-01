using UnityEngine;

namespace EverRPG.Data
{
    /// <summary> 드롭 풀. 레벨대/등급별 아이템 그룹. 여러 몬스터가 공유하여 사용. </summary>
    [CreateAssetMenu(menuName = "EverRPG/Data/Drop Pool")]
    public class DropPool : ScriptableObject
    {
        [Header("Pool Info")]
        /// <summary> 풀 이름 (예: "Lv1~10 일반 무기 풀") </summary>
        public string poolName;

        [Header("Items")]
        /// <summary> 풀에 포함된 아이템 목록. 동일 확률 또는 가중치 기반 선택. </summary>
        public DropPoolEntry[] entries;

        /// <summary> 풀에서 아이템 하나를 랜덤 선택하여 ItemInstance로 생성. </summary>
        public ItemInstance Roll()
        {
            if (entries == null || entries.Length == 0) return null;

            // 가중치 합산
            float totalWeight = 0f;
            foreach (var entry in entries)
                totalWeight += entry.weight;

            // 가중치 기반 랜덤 선택
            float roll = Random.Range(0f, totalWeight);
            float cumulative = 0f;

            foreach (var entry in entries)
            {
                cumulative += entry.weight;
                if (roll <= cumulative)
                {
                    // 장비 아이템이면 랜덤 스탯 생성, 아니면 단순 생성
                    if (entry.item.itemType == ItemType.Equipment)
                        return ItemInstance.CreateEquipment(entry.item);
                    else
                        return ItemInstance.CreateSimple(entry.item, Random.Range(entry.minAmount, entry.maxAmount + 1));
                }
            }

            return null;
        }
    }

    /// <summary> 드롭 풀 개별 항목. 아이템과 가중치. </summary>
    [System.Serializable]
    public class DropPoolEntry
    {
        public ItemData item;
        /// <summary> 선택 가중치. 높을수록 잘 나옴. </summary>
        public float weight = 1f;
        /// <summary> 비장비 아이템 최소 수량 </summary>
        public int minAmount = 1;
        /// <summary> 비장비 아이템 최대 수량 </summary>
        public int maxAmount = 1;
    }
}
