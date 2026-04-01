using UnityEngine;

namespace AcelRPG.Data
{
    public enum MonsterGrade { Normal, Elite, Boss }

    [CreateAssetMenu(menuName = "AcelRPG/Data/Monster")]
    public class MonsterData : ScriptableObject
    {
        [Header("Basic Info")]
        public string monsterId;
        public string displayName;
        public int level;
        public MonsterGrade grade;

        [Header("Stats")]
        public int maxHp;
        public int atk;
        public int def;
        public float moveSpeed;

        [Header("AI")]
        public float aggroRange = 8f;
        public float attackRange = 1.5f;
        public float leashRange = 15f;
        public float patrolRadius = 5f;
        public float attackCooldown = 2f;

        [Header("Rewards")]
        public DropTable dropTable;
        public int expReward;
        public int minGold;
        public int maxGold;

        [Header("Spawn")]
        public float respawnTime = 30f;

        [Header("Visual")]
        public GameObject prefab;
    }
}
