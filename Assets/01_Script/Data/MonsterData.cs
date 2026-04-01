using UnityEngine;

namespace AcelRPG.Data
{
    public enum MonsterGrade
    {
        Normal, // 일반 몬스터
        Elite,  // 엘리트 (강화 스탯)
        Boss    // 보스 (페이즈 패턴)
    }

    /// <summary> 몬스터 데이터 SO. 스탯, AI 파라미터, 보상, 스폰 설정을 정의. </summary>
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
        // 플레이어 감지 거리
        public float aggroRange = 8f;
        // 공격 사거리
        public float attackRange = 1.5f;
        // 스폰 지점으로부터 최대 추적 거리
        public float leashRange = 15f;
        // 배회 반경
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
