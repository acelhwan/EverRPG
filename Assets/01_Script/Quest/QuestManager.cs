using UnityEngine;
using AcelRPG.Core;
using AcelRPG.Data;
using AcelRPG.Services;

namespace AcelRPG.Quest
{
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

        public bool AcceptQuest(QuestData quest)
        {
            if (!_questState.AcceptQuest(quest)) return false;
            OnQuestAccepted?.Invoke(quest);
            return true;
        }

        public bool TryCompleteQuest(QuestData quest)
        {
            if (!_questState.CompleteQuest(quest)) return false;
            _rewardService.ProcessQuestComplete(quest);
            OnQuestCompleted?.Invoke(quest);
            return true;
        }

        public void ReportKill(string monsterId)
        {
            _questState.UpdateObjective(ObjectiveType.Kill, monsterId);
        }

        public void ReportCollect(string itemId)
        {
            _questState.UpdateObjective(ObjectiveType.Collect, itemId);
        }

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
