using UnityEngine;

namespace AcelRPG.Data
{
    public enum SkillTargetType { SingleTarget, Area }
    public enum DamageType { Physical, Magical }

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
        public float damageMultiplier = 1f;
        public DamageType damageType;
        public SkillTargetType targetType;
        public float areaRadius;

        [Header("Visual")]
        public GameObject effectPrefab;
        public string animationTrigger;
    }
}
