using System.Collections.Generic;
using EverRPG.Data;

namespace EverRPG.Services
{
    public enum QuestStatus
    {
        Available,   // 수락 가능
        InProgress,  // 진행 중
        Completable, // 완료 가능 (목표 달성)
        Completed    // 완료됨
    }

    /// <summary> 진행 중인 퀘스트의 상태와 목표별 진행도를 추적하는 클래스. </summary>
    public class QuestProgress
    {
        public QuestData Quest;
        public QuestStatus Status;
        public int[] ObjectiveProgress;
    }

    /// <summary> 퀘스트 상태 관리 서비스 인터페이스. 수락/진행/완료 상태를 관리. </summary>
    public interface IQuestStateService
    {
        /// <summary> 퀘스트를 수락하여 진행 목록에 추가. 이미 진행 중이면 false. </summary>
        bool AcceptQuest(QuestData quest);

        QuestProgress GetProgress(QuestData quest);
        List<QuestProgress> GetActiveQuests();
        List<QuestProgress> GetCompletedQuests();

        /// <summary> 목표 타입과 대상 ID로 진행 중인 퀘스트의 목표를 업데이트. </summary>
        void UpdateObjective(ObjectiveType type, string targetId, int amount = 1);

        /// <summary> 완료 가능 상태의 퀘스트를 완료 처리. </summary>
        bool CompleteQuest(QuestData quest);

        bool IsCompleted(QuestData quest);
    }
}
