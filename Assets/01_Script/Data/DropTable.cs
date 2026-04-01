using UnityEngine;

namespace AcelRPG.Data
{
    [System.Serializable]
    public class DropEntry
    {
        public ItemData item;
        [Range(0f, 1f)] public float chance;
        public int minAmount = 1;
        public int maxAmount = 1;
    }

    [CreateAssetMenu(menuName = "AcelRPG/Data/Drop Table")]
    public class DropTable : ScriptableObject
    {
        public DropEntry[] entries;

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
