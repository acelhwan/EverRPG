using AcelRPG.Data;

namespace AcelRPG.Character
{
    public class CharacterStats
    {
        private readonly ClassData _classData;
        private int _level;
        private int _equipAtk, _equipDef, _equipHp, _equipMp;

        public int MaxHp => _classData.baseHp + _classData.hpPerLevel * (_level - 1) + _equipHp;
        public int MaxMp => _classData.baseMp + _classData.mpPerLevel * (_level - 1) + _equipMp;
        public int Atk => _classData.baseAtk + _classData.atkPerLevel * (_level - 1) + _equipAtk;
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

        public void SetLevel(int level)
        {
            _level = level;
            CurrentHp = MaxHp;
            CurrentMp = MaxMp;
        }

        public void TakeDamage(int damage)
        {
            CurrentHp = System.Math.Max(0, CurrentHp - damage);
        }

        public void Heal(int amount)
        {
            CurrentHp = System.Math.Min(MaxHp, CurrentHp + amount);
        }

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

        public void SetEquipmentBonus(int atk = 0, int def = 0, int hp = 0, int mp = 0)
        {
            _equipAtk = atk;
            _equipDef = def;
            _equipHp = hp;
            _equipMp = mp;
        }
    }
}
