using UnityEngine;

namespace AcelRPG.Data
{
    [CreateAssetMenu(menuName = "AcelRPG/Data/Class")]
    public class ClassData : ScriptableObject
    {
        [Header("Basic Info")]
        public string classId;
        public string displayName;
        [TextArea] public string description;
        public Sprite icon;

        [Header("Base Stats (Lv.1)")]
        public int baseHp;
        public int baseMp;
        public int baseAtk;
        public int baseDef;
        public float moveSpeed;
        public float attackRange;

        [Header("Growth Per Level")]
        public int hpPerLevel;
        public int mpPerLevel;
        public int atkPerLevel;
        public int defPerLevel;

        [Header("Skills")]
        public SkillData[] availableSkills;
        public SkillData[] defaultSkills;

        [Header("Visual")]
        public GameObject characterPrefab;
    }
}
