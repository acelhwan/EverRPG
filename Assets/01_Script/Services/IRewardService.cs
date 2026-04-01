using AcelRPG.Data;

namespace AcelRPG.Services
{
    /// <summary> 보상 처리 결과. 경험치, 골드, 드롭 아이템 목록을 담는다. </summary>
    public struct RewardResult
    {
        public int Exp;
        public int Gold;
        public (ItemData item, int amount)[] Items;
    }

    /// <summary> 보상 처리 서비스 인터페이스. 몬스터 킬/퀘스트 완료 보상을 처리. </summary>
    public interface IRewardService
    {
        /// <summary> 몬스터 사망 시 드롭 테이블 굴림 + 인벤토리 추가 + 보상 결과 반환. </summary>
        RewardResult ProcessMonsterKill(MonsterData monster);

        /// <summary> 퀘스트 완료 시 보상 아이템을 인벤토리에 추가하고 결과 반환. </summary>
        RewardResult ProcessQuestComplete(QuestData quest);
    }
}
