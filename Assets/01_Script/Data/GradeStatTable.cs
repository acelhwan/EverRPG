using UnityEngine;

namespace AcelRPG.Data
{
    /// <summary> 등급별 랜덤 스탯 규칙 테이블. 등급에 따라 부여되는 랜덤 스탯 개수와 배율을 정의. </summary>
    [CreateAssetMenu(menuName = "AcelRPG/Data/Grade Stat Table")]
    public class GradeStatTable : ScriptableObject
    {
        public GradeStatRule[] rules;

        /// <summary> 등급에 해당하는 규칙 조회. 없으면 null. </summary>
        public GradeStatRule GetRule(ItemGrade grade)
        {
            foreach (var rule in rules)
            {
                if (rule.grade == grade)
                    return rule;
            }
            return null;
        }
    }

    /// <summary> 등급별 스탯 규칙. 랜덤 스탯 슬롯 수와 범위 배율. </summary>
    [System.Serializable]
    public class GradeStatRule
    {
        /// <summary> 대상 등급 </summary>
        public ItemGrade grade;
        /// <summary> 부여되는 랜덤 스탯 개수 (Common=0, Rare=2, Epic=3 등) </summary>
        public int randomStatCount;
        /// <summary> 랜덤 범위 배율 (Legendary=1.5배 등) </summary>
        public float rangeMultiplier = 1f;
    }
}
