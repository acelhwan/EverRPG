using EverRPG.Data;

namespace EverRPG.Character
{
    /// <summary> 캐릭터 스탯 관리. 레벨/장비에 따른 HP/MP/ATK/DEF 계산, 데미지/힐 처리. </summary>
    public class CharacterStats
    {
        private readonly ClassData _classData;
        private int _level;
        private int _equipAtk, _equipDef, _equipHp, _equipMp;

        // 기본 스탯 + 레벨 성장 + 장비 보너스
        public int MaxHp => _classData.baseHp + _classData.hpPerLevel * (_level - 1) + _equipHp;
        // 기본 스탯 + 레벨 성장 + 장비 보너스
        public int MaxMp => _classData.baseMp + _classData.mpPerLevel * (_level - 1) + _equipMp;
        // 기본 스탯 + 레벨 성장 + 장비 보너스
        public int Atk => _classData.baseAtk + _classData.atkPerLevel * (_level - 1) + _equipAtk;
        // 기본 스탯 + 레벨 성장 + 장비 보너스
        public int Def => _classData.baseDef + _classData.defPerLevel * (_level - 1) + _equipDef;

        public int CurrentHp { get; private set; }
        public int CurrentMp { get; private set; }
        public int Level => _level;
        public bool IsDead => CurrentHp <= 0;

        public CharacterStats(ClassData classData, int level = 1)
        {
            _classData = classData;
            _level = level;
            CurrentHp = MaxHp;
            CurrentMp = MaxMp;
        }

        /// <summary> 레벨 설정. HP/MP를 최대치로 회복. </summary>
        public void SetLevel(int level)
        {
            _level = level;
            CurrentHp = MaxHp;
            CurrentMp = MaxMp;
        }

        /// <summary> 데미지를 받는다. HP가 0 아래로 내려가지 않음. </summary>
        public void TakeDamage(int damage)
        {
            CurrentHp = System.Math.Max(0, CurrentHp - damage);
        }

        /// <summary> HP를 회복한다. 최대 HP를 초과하지 않음. </summary>
        public void Heal(int amount)
        {
            CurrentHp = System.Math.Min(MaxHp, CurrentHp + amount);
        }

        /// <summary> MP를 소모한다. 부족하면 false 반환하고 소모하지 않음. </summary>
        public bool UseMp(int amount)
        {
            if (CurrentMp < amount) return false;
            CurrentMp -= amount;
            return true;
        }

        public void RestoreMp(int amount)
        {
            CurrentMp = System.Math.Min(MaxMp, CurrentMp + amount);
        }

        /// <summary> MP를 특정 값으로 직접 설정. 세이브 로드용. 0~MaxMp 범위로 클램프. </summary>
        public void SetCurrentMp(int value)
        {
            CurrentMp = System.Math.Clamp(value, 0, MaxMp);
        }

        /// <summary> HP를 특정 값으로 직접 설정. 세이브 로드용. 0~MaxHp 범위로 클램프. </summary>
        public void SetCurrentHp(int value)
        {
            CurrentHp = System.Math.Clamp(value, 0, MaxHp);
        }

        /// <summary> 장비 보너스 스탯을 설정. EquipmentManager에서 장비 변경 시 호출. </summary>
        public void SetEquipmentBonus(int atk = 0, int def = 0, int hp = 0, int mp = 0)
        {
            _equipAtk = atk;
            _equipDef = def;
            _equipHp = hp;
            _equipMp = mp;
        }
    }
}
