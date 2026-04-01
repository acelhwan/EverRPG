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

            // 드롭 테이블 굴림
            DropResult dropResult = null;
            if (monster.dropTable != null)
                dropResult = monster.dropTable.Roll();

            // 에플 지급
            int eple = dropResult?.Eple ?? 0;
            if (eple > 0)
                inventory.AddEple(eple);

            // 아이템 드롭 (바닥에 떨어뜨리는 것은 Spawner에서 처리)
            return new RewardResult
            {
                Eple = eple,
                Exp = monster.expReward,
                Gold = 0,
                Items = dropResult?.Items ?? new System.Collections.Generic.List<ItemInstance>()
            };
        }

        public RewardResult ProcessQuestComplete(QuestData quest)
        {
            var inventory = ServiceLocator.Get<IInventoryService>();
            var reward = quest.reward;

            var items = new System.Collections.Generic.List<ItemInstance>();
            if (reward.items != null)
            {
                foreach (var itemData in reward.items)
                {
                    var instance = ItemInstance.CreateSimple(itemData);
                    inventory.AddItem(instance);
                    items.Add(instance);
                }
            }

            if (reward.gold > 0)
                inventory.AddEple(reward.gold);

            return new RewardResult
            {
                Eple = reward.gold,
                Exp = reward.exp,
                Gold = 0,
                Items = items
            };
        }
    }
}
