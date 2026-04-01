using UnityEngine;
using AcelRPG.Core;
using AcelRPG.Data;
using AcelRPG.Services;

namespace AcelRPG.Quest
{
    public class NPCQuestGiver : MonoBehaviour
    {
        [SerializeField] private QuestData[] _availableQuests;
        [SerializeField] private string _npcId;
        [SerializeField] private float _interactionRange = 2f;

        private QuestManager _questManager;
        private IQuestStateService _questState;

        public System.Action<NPCQuestGiver, QuestData> OnInteract;

        private void Start()
        {
            _questManager = FindObjectOfType<QuestManager>();
            _questState = ServiceLocator.Get<IQuestStateService>();
        }

        public QuestData GetCurrentQuest()
        {
            foreach (var quest in _availableQuests)
            {
                var progress = _questState.GetProgress(quest);
                if (progress != null && progress.Status == QuestStatus.Completable)
                    return quest;
            }
            foreach (var quest in _availableQuests)
            {
                if (_questState.IsCompleted(quest) && quest.questType != QuestType.Repeat)
                    continue;
                var progress = _questState.GetProgress(quest);
                if (progress == null)
                    return quest;
            }
            return null;
        }

        public NPCMarkerType GetMarkerType()
        {
            foreach (var quest in _availableQuests)
            {
                var progress = _questState.GetProgress(quest);
                if (progress != null && progress.Status == QuestStatus.Completable)
                    return NPCMarkerType.Complete;
                if (progress == null && !_questState.IsCompleted(quest))
                    return NPCMarkerType.Available;
            }
            return NPCMarkerType.None;
        }
    }

    public enum NPCMarkerType { None, Available, Complete }
}
