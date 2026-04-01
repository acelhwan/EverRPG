using NUnit.Framework;
using UnityEngine;
using EverRPG.Character;
using EverRPG.Data;

namespace EverRPG.Tests.Character
{
    public class CharacterStatsTests
    {
        private CharacterStats _stats;
        private ClassData _warrior;

        [SetUp]
        public void SetUp()
        {
            _warrior = ScriptableObject.CreateInstance<ClassData>();
            _warrior.baseHp = 500;
            _warrior.baseMp = 100;
            _warrior.baseAtk = 30;
            _warrior.baseDef = 20;
            _warrior.hpPerLevel = 50;
            _warrior.mpPerLevel = 10;
            _warrior.atkPerLevel = 5;
            _warrior.defPerLevel = 3;
            _stats = new CharacterStats(_warrior, level: 1);
        }

        [Test]
        public void Level1_Has_BaseStats()
        {
            Assert.AreEqual(500, _stats.MaxHp);
            Assert.AreEqual(100, _stats.MaxMp);
            Assert.AreEqual(30, _stats.Atk);
            Assert.AreEqual(20, _stats.Def);
        }

        [Test]
        public void LevelUp_Increases_Stats()
        {
            _stats.SetLevel(5);
            Assert.AreEqual(700, _stats.MaxHp);
            Assert.AreEqual(140, _stats.MaxMp);
            Assert.AreEqual(50, _stats.Atk);
            Assert.AreEqual(32, _stats.Def);
        }

        [Test]
        public void TakeDamage_Reduces_CurrentHp()
        {
            _stats.TakeDamage(100);
            Assert.AreEqual(400, _stats.CurrentHp);
        }

        [Test]
        public void TakeDamage_Cannot_Go_Below_Zero()
        {
            _stats.TakeDamage(9999);
            Assert.AreEqual(0, _stats.CurrentHp);
        }

        [Test]
        public void Heal_Restores_Hp_Capped_At_Max()
        {
            _stats.TakeDamage(200);
            _stats.Heal(500);
            Assert.AreEqual(500, _stats.CurrentHp);
        }

        [Test]
        public void UseMp_Returns_False_If_Not_Enough()
        {
            Assert.IsFalse(_stats.UseMp(200));
            Assert.AreEqual(100, _stats.CurrentMp);
        }

        [Test]
        public void EquipmentBonus_Adds_To_Stats()
        {
            _stats.SetEquipmentBonus(atk: 10, def: 5, hp: 100, mp: 20);
            Assert.AreEqual(600, _stats.MaxHp);
            Assert.AreEqual(120, _stats.MaxMp);
            Assert.AreEqual(40, _stats.Atk);
            Assert.AreEqual(25, _stats.Def);
        }

        [Test]
        public void IsDead_True_When_Hp_Zero()
        {
            _stats.TakeDamage(9999);
            Assert.IsTrue(_stats.IsDead);
        }
    }
}
