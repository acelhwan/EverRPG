using UnityEngine;
using EverRPG.Core;
using EverRPG.Data;
using EverRPG.Services;

namespace EverRPG.Quest
{
    /// <summary> 퀘스트 매니저. 퀘스트 수락/완료/진행 보고를 조율하는 중앙 관리자. </summary>
    public class QuestManager : MonoBehaviour
    {
        private IQuestStateService _questState;
        private IRewardService _rewardService;

        public System.Action<QuestData> OnQuestAccepted;
        public System.Action<QuestData> OnQuestCompleted;
        public System.Action<QuestData, int> OnObjectiveUpdated;

        private void Awake()
        {
            _questState = ServiceLocator.Get<IQuestStateService>();
            _rewardService = ServiceLocator.Get<IRewardService>();
        }

        /// <summary> 퀘스트 수락. 서비스에 등록하고 OnQuestAccepted 이벤트 발생. </summary>
        public bool AcceptQuest(QuestData quest)
        {
            if (!_questState.AcceptQuest(quest)) return false;
            OnQuestAccepted?.Invoke(quest);
            return true;
        }

        /// <summary> 퀘스트 완료 시도. 보상 처리 + OnQuestCompleted 이벤트 발생. </summary>
        public bool TryCompleteQuest(QuestData quest)
        {
            if (!_questState.CompleteQuest(quest)) return false;
            _rewardService.ProcessQuestComplete(quest);
            OnQuestCompleted?.Invoke(quest);
            return true;
        }

        /// <summary> 몬스터 처치 보고. 킬 목표가 있는 진행 중 퀘스트 업데이트. </summary>
        public void ReportKill(string monsterId)
        {
            _questState.UpdateObjective(ObjectiveType.Kill, monsterId);
        }

        /// <summary> 아이템 수집 보고. 수집 목표가 있는 진행 중 퀘스트 업데이트. </summary>
        public void ReportCollect(string itemId)
        {
            _questState.UpdateObjective(ObjectiveType.Collect, itemId);
        }

        /// <summary> 액션 수행 보고. 액션 목표가 있는 진행 중 퀘스트 업데이트. </summary>
        public void ReportAction(string actionId)
        {
            _questState.UpdateObjective(ObjectiveType.Action, actionId);
        }

        public QuestProgress GetProgress(QuestData quest)
        {
            return _questState.GetProgress(quest);
        }
    }
}
