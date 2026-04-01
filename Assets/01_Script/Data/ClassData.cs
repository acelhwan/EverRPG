using UnityEngine;

namespace AcelRPG.Data
{
    /// <summary> 직업 데이터 SO. 전사/궁수/마법사 등 직업별 기본 스탯과 스킬 풀 정의. </summary>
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
        // 이 직업이 배울 수 있는 전체 스킬 목록
        public SkillData[] availableSkills;
        // 캐릭터 생성 시 기본 장착되는 스킬 (최대 4개)
        public SkillData[] defaultSkills;

        [Header("Visual")]
        public GameObject characterPrefab;
    }
}
