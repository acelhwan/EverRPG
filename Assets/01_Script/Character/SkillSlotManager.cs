using AcelRPG.Data;

namespace AcelRPG.Character
{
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

        public bool IsOnCooldown(int slotIndex)
        {
            return _cooldownTimers[slotIndex] > 0f;
        }

        public float GetCooldownRemaining(int slotIndex)
        {
            return _cooldownTimers[slotIndex];
        }

        public void StartCooldown(int slotIndex)
        {
            var skill = _slots[slotIndex];
            if (skill != null)
                _cooldownTimers[slotIndex] = skill.cooldown;
        }

        public void UpdateCooldowns(float deltaTime)
        {
            for (int i = 0; i < MaxSlots; i++)
            {
                if (_cooldownTimers[i] > 0f)
                    _cooldownTimers[i] = System.Math.Max(0f, _cooldownTimers[i] - deltaTime);
            }
        }

        public void SetDefaultSkills(SkillData[] defaults)
        {
            for (int i = 0; i < System.Math.Min(defaults.Length, MaxSlots); i++)
                _slots[i] = defaults[i];
        }
    }
}
