using UnityEngine;
using EverRPG.Data;

namespace EverRPG.Character
{
    /// <summary> 레벨 시스템. 경험치 획득, 레벨업 판정, 레벨업 시 스탯 갱신을 처리. </summary>
    public class LevelSystem
    {
        private CharacterStats _stats;
        private int _currentExp;
        private int _totalExp;

        /// <summary> 현재 레벨에서의 경험치 </summary>
        public int CurrentExp => _currentExp;
        /// <summary> 누적 총 경험치 </summary>
        public int TotalExp => _totalExp;
        /// <summary> 현재 레벨에서 다음 레벨까지 필요한 경험치 </summary>
        public int RequiredExp => CalculateRequiredExp(_stats.Level);

        /// <summary> 레벨업 시 호출되는 이벤트 </summary>
        public System.Action<int> OnLevelUp;

        public LevelSystem(CharacterStats stats, int currentExp = 0)
        {
            _stats = stats;
            _currentExp = currentExp;
            _totalExp = currentExp;
        }

        /// <summary> 경험치 획득. 레벨업 조건 충족 시 자동 레벨업. </summary>
        public void AddExp(int amount)
        {
            _currentExp += amount;
            _totalExp += amount;

            // 연속 레벨업 처리
            while (_currentExp >= RequiredExp)
            {
                _currentExp -= RequiredExp;
                int newLevel = _stats.Level + 1;
                _stats.SetLevel(newLevel);
                OnLevelUp?.Invoke(newLevel);
            }
        }

        /// <summary> 레벨별 필요 경험치 계산. 레벨 * 100 기본 공식. </summary>
        private int CalculateRequiredExp(int level)
        {
            return level * 100;
        }

        /// <summary> 세이브 데이터에서 경험치 복원. </summary>
        public void SetExp(int exp)
        {
            _currentExp = exp;
            _totalExp = exp;
        }
    }
}
