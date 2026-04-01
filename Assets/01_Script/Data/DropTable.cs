using UnityEngine;
using System.Collections.Generic;

namespace EverRPG.Data
{
    /// <summary> 드롭 테이블의 개별 직접 드롭 항목. 아이템, 확률, 수량 범위를 정의. </summary>
    [System.Serializable]
    public class DropEntry
    {
        public ItemData item;
        [Range(0f, 1f)] public float chance;
        public int minAmount = 1;
        public int maxAmount = 1;
    }

    /// <summary> 드롭 풀 참조 항목. 확률과 함께 풀을 참조. </summary>
    [System.Serializable]
    public class DropPoolReference
    {
        /// <summary> 참조할 드롭 풀 (예: "Lv1~10 무기 풀") </summary>
        public DropPool pool;
        /// <summary> 이 풀에서 드롭될 확률 (0~1) </summary>
        [Range(0f, 1f)] public float chance;
    }

    /// <summary> 몬스터 드롭 테이블 SO. 화폐(에플), 직접 드롭, 풀 참조를 관리. </summary>
    [CreateAssetMenu(menuName = "EverRPG/Data/Drop Table")]
    public class DropTable : ScriptableObject
    {
        [Header("Currency (에플)")]
        /// <summary> 에플 최소 드롭량 </summary>
        public int epleMin;
        /// <summary> 에플 최대 드롭량 </summary>
        public int epleMax;

        [Header("Direct Drops (고유 드롭)")]
        /// <summary> 이 몬스터 고유 드롭 아이템 (슬라임젤리 등) </summary>
        public DropEntry[] directDrops;

        [Header("Pool Drops (풀 참조 드롭)")]
        /// <summary> 드롭 풀 참조 목록 (레벨대별 장비 풀 등) </summary>
        public DropPoolReference[] poolDrops;

        /// <summary> 드롭 테이블을 굴려서 에플 수량과 획득 아이템 목록을 반환. </summary>
        public DropResult Roll()
        {
            var result = new DropResult();

            // 에플 드롭
            result.Eple = Random.Range(epleMin, epleMax + 1);

            // 직접 드롭
            if (directDrops != null)
            {
                foreach (var entry in directDrops)
                {
                    if (Random.value <= entry.chance)
                    {
                        int amount = Random.Range(entry.minAmount, entry.maxAmount + 1);
                        if (entry.item.itemType == ItemType.Equipment)
                            result.Items.Add(ItemInstance.CreateEquipment(entry.item));
                        else
                            result.Items.Add(ItemInstance.CreateSimple(entry.item, amount));
                    }
                }
            }

            // 풀 드롭
            if (poolDrops != null)
            {
                foreach (var poolRef in poolDrops)
                {
                    if (poolRef.pool != null && Random.value <= poolRef.chance)
                    {
                        var item = poolRef.pool.Roll();
                        if (item != null)
                            result.Items.Add(item);
                    }
                }
            }

            return result;
        }
    }

    /// <summary> 드롭 결과. 에플 수량 + 아이템 인스턴스 목록. </summary>
    public class DropResult
    {
        /// <summary> 드롭된 에플(화폐) 수량 </summary>
        public int Eple;
        /// <summary> 드롭된 아이템 인스턴스 목록 </summary>
        public List<ItemInstance> Items = new();
    }
}
