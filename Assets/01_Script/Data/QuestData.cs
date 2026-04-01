using UnityEngine;

namespace AcelRPG.Data
{
    public enum QuestType { Main, Sub, Repeat }
    public enum ObjectiveType { Kill, Collect, Action }

    [System.Serializable]
    public class QuestObjective
    {
        public ObjectiveType type;
        public string targetId;
        public string description;
        public int requiredAmount;
    }

    [System.Serializable]
    public class QuestDialogue
    {
        [TextArea] public string[] onOffer;
        [TextArea] public string[] onProgress;
        [TextArea] public string[] onComplete;
    }

    [System.Serializable]
    public class QuestReward
    {
        public int exp;
        public int gold;
        public ItemData[] items;
    }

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
