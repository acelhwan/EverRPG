using AcelRPG.Core;
using AcelRPG.Data;

namespace AcelRPG.Services
{
    /// <summary> 로컬 보상 서비스 구현. MVP용. ServiceLocator에서 인벤토리 서비스를 가져와 보상 처리. </summary>
    public class LocalRewardService : IRewardService
    {
        public RewardResult ProcessMonsterKill(MonsterData monster)
        {
            var inventory = ServiceLocator.Get<IInventoryService>();
            var droppedItems = monster.dropTable != null
                ? monster.dropTable.Roll()
                : System.Array.Empty<(ItemData, int)>();

            foreach (var (item, amount) in droppedItems)
                inventory.AddItem(item, amount);

            int gold = UnityEngine.Random.Range(monster.minGold, monster.maxGold + 1);

            return new RewardResult
            {
                Exp = monster.expReward,
                Gold = gold,
                Items = droppedItems
            };
        }

        public RewardResult ProcessQuestComplete(QuestData quest)
        {
            var inventory = ServiceLocator.Get<IInventoryService>();
            var reward = quest.reward;

            if (reward.items != null)
            {
                foreach (var item in reward.items)
                    inventory.AddItem(item);
            }

            return new RewardResult
            {
                Exp = reward.exp,
                Gold = reward.gold,
                Items = null
            };
        }
    }
}
