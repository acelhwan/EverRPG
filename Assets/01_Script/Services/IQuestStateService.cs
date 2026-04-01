using System.Collections.Generic;
using AcelRPG.Data;

namespace AcelRPG.Services
{
    public enum QuestStatus { Available, InProgress, Completable, Completed }

    public class QuestProgress
    {
        public QuestData Quest;
        public QuestStatus Status;
        public int[] ObjectiveProgress;
    }

    public interface IQuestStateService
    {
        bool AcceptQuest(QuestData quest);
        QuestProgress GetProgress(QuestData quest);
        List<QuestProgress> GetActiveQuests();
        List<QuestProgress> GetCompletedQuests();
        void UpdateObjective(ObjectiveType type, string targetId, int amount = 1);
        bool CompleteQuest(QuestData quest);
        bool IsCompleted(QuestData quest);
    }
}
