using AcelRPG.Data;

namespace AcelRPG.Services
{
    /// <summary> 보상 처리 결과. 에플, 경험치, 드롭 아이템 목록을 담는다. </summary>
    public struct RewardResult
    {
        /// <summary> 획득 에플(화폐) </summary>
        public int Eple;
        /// <summary> 획득 경험치 </summary>
        public int Exp;
        /// <summary> 획득 골드 (미사용, 에플로 대체) </summary>
        public int Gold;
        /// <summary> 드롭된 아이템 인스턴스 목록 </summary>
        public System.Collections.Generic.List<Data.ItemInstance> Items;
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
