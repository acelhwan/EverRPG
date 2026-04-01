using AcelRPG.Data;

namespace AcelRPG.Character
{
    /// <summary> 스킬 슬롯 관리자. 4개 슬롯에 스킬 장착/해제, 쿨다운 타이머 관리. </summary>
    public class SkillSlotManager
    {
        public const int MaxSlots = 4;
        private readonly SkillData[] _slots = new SkillData[MaxSlots];
        private readonly float[] _cooldownTimers = new float[MaxSlots];

        public SkillData GetSkill(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= MaxSlots) return null;
            return _slots[slotIndex];
        }

        /// <summary> 지정 슬롯에 스킬 장착. 쿨다운 초기화. </summary>
        public void EquipSkill(int slotIndex, SkillData skill)
        {
            if (slotIndex < 0 || slotIndex >= MaxSlots) return;
            _slots[slotIndex] = skill;
            _cooldownTimers[slotIndex] = 0f;
        }

        public void UnequipSkill(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= MaxSlots) return;
            _slots[slotIndex] = null;
            _cooldownTimers[slotIndex] = 0f;
        }

        /// <summary> 해당 슬롯의 스킬이 쿨다운 중인지 확인. </summary>
        public bool IsOnCooldown(int slotIndex)
        {
            return _cooldownTimers[slotIndex] > 0f;
        }

        public float GetCooldownRemaining(int slotIndex)
        {
            return _cooldownTimers[slotIndex];
        }

        /// <summary> 스킬 사용 후 쿨다운 시작. </summary>
        public void StartCooldown(int slotIndex)
        {
            var skill = _slots[slotIndex];
            if (skill != null)
                _cooldownTimers[slotIndex] = skill.cooldown;
        }

        /// <summary> 매 프레임 호출하여 쿨다운 타이머 감소. </summary>
        public void UpdateCooldowns(float deltaTime)
        {
            for (int i = 0; i < MaxSlots; i++)
            {
                if (_cooldownTimers[i] > 0f)
                    _cooldownTimers[i] = System.Math.Max(0f, _cooldownTimers[i] - deltaTime);
            }
        }

        /// <summary> 캐릭터 생성 시 기본 스킬 장착. ClassData.defaultSkills에서 호출. </summary>
        public void SetDefaultSkills(SkillData[] defaults)
        {
            for (int i = 0; i < System.Math.Min(defaults.Length, MaxSlots); i++)
                _slots[i] = defaults[i];
        }
    }
}
