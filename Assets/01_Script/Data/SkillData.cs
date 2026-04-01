using UnityEngine;

namespace AcelRPG.Data
{
    public enum SkillTargetType
    {
        SingleTarget, // 단일 대상 공격
        Area          // 범위 공격
    }

    public enum DamageType
    {
        Physical, // 물리 데미지
        Magical   // 마법 데미지
    }

    /// <summary> 스킬 데이터 SO. 각 직업이 보유하는 개별 스킬의 속성 정의. </summary>
    [CreateAssetMenu(menuName = "AcelRPG/Data/Skill")]
    public class SkillData : ScriptableObject
    {
        [Header("Basic Info")]
        public string skillId;
        public string displayName;
        [TextArea] public string description;
        public Sprite icon;

        [Header("Requirements")]
        public int requiredLevel;
        public int mpCost;

        [Header("Combat")]
        public float cooldown;
        public float range;
        // 기본 ATK 대비 데미지 배율 (1.0 = 100%)
        public float damageMultiplier = 1f;
        public DamageType damageType;
        public SkillTargetType targetType;
        public float areaRadius;

        [Header("Visual")]
        public GameObject effectPrefab;
        public string animationTrigger;
    }
}
