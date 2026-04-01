using AcelRPG.Data;

namespace AcelRPG.Services
{
    public struct RewardResult
    {
        public int Exp;
        public int Gold;
        public (ItemData item, int amount)[] Items;
    }

    public interface IRewardService
    {
        RewardResult ProcessMonsterKill(MonsterData monster);
        RewardResult ProcessQuestComplete(QuestData quest);
    }
}
