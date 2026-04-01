using NUnit.Framework;
using UnityEngine;
using AcelRPG.Core;
using AcelRPG.Data;
using AcelRPG.Services;

namespace AcelRPG.Tests.Services
{
    public class RewardServiceTests
    {
        private LocalRewardService _rewardService;
        private LocalInventoryService _inventoryService;
        private MonsterData _monster;

        [SetUp]
        public void SetUp()
        {
            ServiceLocator.Reset();
            _inventoryService = new LocalInventoryService(50);
            ServiceLocator.Register<IInventoryService>(_inventoryService);
            _rewardService = new LocalRewardService();

            _monster = ScriptableObject.CreateInstance<MonsterData>();
            _monster.expReward = 50;
            _monster.minGold = 10;
            _monster.maxGold = 20;
            _monster.dropTable = null;
        }

        [Test]
        public void ProcessMonsterKill_Returns_Exp_And_Gold()
        {
            var result = _rewardService.ProcessMonsterKill(_monster);
            Assert.AreEqual(50, result.Exp);
            Assert.GreaterOrEqual(result.Gold, 10);
            Assert.LessOrEqual(result.Gold, 20);
        }

        [Test]
        public void ProcessQuestComplete_Adds_Items_To_Inventory()
        {
            var rewardItem = ScriptableObject.CreateInstance<ItemData>();
            rewardItem.itemId = "reward_item";
            rewardItem.stackable = true;

            var quest = ScriptableObject.CreateInstance<QuestData>();
            quest.reward = new QuestReward
            {
                exp = 100,
                gold = 200,
                items = new[] { rewardItem }
            };

            var result = _rewardService.ProcessQuestComplete(quest);
            Assert.AreEqual(100, result.Exp);
            Assert.AreEqual(200, result.Gold);
            Assert.AreEqual(1, _inventoryService.GetItemCount(rewardItem));
        }
    }
}
