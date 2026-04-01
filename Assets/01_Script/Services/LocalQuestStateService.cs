using System.Collections.Generic;
using System.Linq;
using EverRPG.Data;

namespace EverRPG.Services
{
    /// <summary> 로컬 퀘스트 상태 서비스 구현. MVP용. 메모리에서 퀘스트 진행 상태 관리. </summary>
    public class LocalQuestStateService : IQuestStateService
    {
        private readonly Dictionary<string, QuestProgress> _active = new();
        private readonly HashSet<string> _completed = new();

        public bool AcceptQuest(QuestData quest)
        {
            if (_active.ContainsKey(quest.questId)) return false;
            if (_completed.Contains(quest.questId) && quest.questType != QuestType.Repeat)
                return false;

            _active[quest.questId] = new QuestProgress
            {
                Quest = quest,
                Status = QuestStatus.InProgress,
                ObjectiveProgress = new int[quest.objectives.Length]
            };
            return true;
        }

        public QuestProgress GetProgress(QuestData quest)
        {
            return _active.TryGetValue(quest.questId, out var p) ? p : null;
        }

        public List<QuestProgress> GetActiveQuests()
        {
            return _active.Values.ToList();
        }

        public List<QuestProgress> GetCompletedQuests()
        {
            return new List<QuestProgress>();
        }

        public void UpdateObjective(ObjectiveType type, string targetId, int amount = 1)
        {
            foreach (var progress in _active.Values)
            {
                if (progress.Status != QuestStatus.InProgress) continue;

                for (int i = 0; i < progress.Quest.objectives.Length; i++)
                {
                    var obj = progress.Quest.objectives[i];
                    if (obj.type == type && obj.targetId == targetId)
                    {
                        progress.ObjectiveProgress[i] =
                            System.Math.Min(
                                progress.ObjectiveProgress[i] + amount,
                                obj.requiredAmount);
                    }
                }

                bool allDone = true;
                for (int i = 0; i < progress.Quest.objectives.Length; i++)
                {
                    if (progress.ObjectiveProgress[i] < progress.Quest.objectives[i].requiredAmount)
                    {
                        allDone = false;
                        break;
                    }
                }
                if (allDone) progress.Status = QuestStatus.Completable;
            }
        }

        public bool CompleteQuest(QuestData quest)
        {
            if (!_active.TryGetValue(quest.questId, out var progress)) return false;
            if (progress.Status != QuestStatus.Completable) return false;
            _active.Remove(quest.questId);
            _completed.Add(quest.questId);
            return true;
        }

        public bool IsCompleted(QuestData quest)
        {
            return _completed.Contains(quest.questId);
        }

        /// <summary> 세이브 데이터에서 완료된 퀘스트 목록을 복원. 로드 시 호출. </summary>
        public void LoadCompletedQuests(System.Collections.Generic.List<string> completedQuestIds)
        {
            _completed.Clear();
            if (completedQuestIds == null) return;
            foreach (var id in completedQuestIds)
                _completed.Add(id);
        }

        /// <summary> 완료된 퀘스트 ID 목록을 내보내기. 저장 시 호출. </summary>
        public System.Collections.Generic.List<string> ExportCompletedQuests()
        {
            return new System.Collections.Generic.List<string>(_completed);
        }
    }
}
