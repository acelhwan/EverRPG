using UnityEngine;

namespace AcelRPG.Data
{
    public enum QuestType
    {
        Main,   // 메인 퀘스트 (스토리 진행)
        Sub,    // 서브 퀘스트 (선택적)
        Repeat  // 반복 퀘스트 (일일/주간)
    }

    public enum ObjectiveType
    {
        Kill,    // 몬스터 처치
        Collect, // 아이템 수집
        Action   // 행동 수행 (NPC 대화, 위치 도달 등)
    }

    /// <summary> 퀘스트 개별 목표. 타입, 대상 ID, 필요 수량으로 구성. </summary>
    [System.Serializable]
    public class QuestObjective
    {
        public ObjectiveType type;
        public string targetId;
        public string description;
        public int requiredAmount;
    }

    /// <summary> NPC 대화 데이터. 퀘스트 수락/진행/완료 시 다른 대사 표시. </summary>
    [System.Serializable]
    public class QuestDialogue
    {
        [TextArea] public string[] onOffer;
        [TextArea] public string[] onProgress;
        [TextArea] public string[] onComplete;
    }

    /// <summary> 퀘스트 보상. 경험치, 골드, 아이템 목록. </summary>
    [System.Serializable]
    public class QuestReward
    {
        public int exp;
        public int gold;
        public ItemData[] items;
    }

    /// <summary> 퀘스트 데이터 SO. 퀘스트 정보, 목표, 대화, 보상을 정의. </summary>
    [CreateAssetMenu(menuName = "AcelRPG/Data/Quest")]
    public class QuestData : ScriptableObject
    {
        [Header("Basic Info")]
        public string questId;
        public string questName;
        [TextArea] public string description;
        public QuestType questType;

        [Header("Requirements")]
        public int requiredLevel;
        public QuestData[] prerequisites;

        [Header("Objectives")]
        public QuestObjective[] objectives;

        [Header("Dialogue")]
        public QuestDialogue dialogue;

        [Header("Rewards")]
        public QuestReward reward;
    }
}
