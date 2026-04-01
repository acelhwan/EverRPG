using UnityEngine;

namespace AcelRPG.Data
{
    /// <summary> 드롭 테이블의 개별 항목. 아이템, 확률, 수량 범위를 정의. </summary>
    [System.Serializable]
    public class DropEntry
    {
        public ItemData item;
        [Range(0f, 1f)] public float chance;
        public int minAmount = 1;
        public int maxAmount = 1;
    }

    /// <summary> 몬스터 사망 시 드롭할 아이템 목록과 확률을 관리하는 SO. </summary>
    [CreateAssetMenu(menuName = "AcelRPG/Data/Drop Table")]
    public class DropTable : ScriptableObject
    {
        public DropEntry[] entries;

        /// <summary> 드롭 테이블을 굴려서 획득할 아이템 목록을 반환한다. 확률 기반 랜덤. </summary>
        public (ItemData item, int amount)[] Roll()
        {
            var results = new System.Collections.Generic.List<(ItemData, int)>();
            foreach (var entry in entries)
            {
                if (Random.value <= entry.chance)
                {
                    int amount = Random.Range(entry.minAmount, entry.maxAmount + 1);
                    results.Add((entry.item, amount));
                }
            }
            return results.ToArray();
        }
    }
}
