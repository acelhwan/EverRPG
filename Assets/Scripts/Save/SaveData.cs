using System.Collections.Generic;

namespace AcelRPG.Save
{
    [System.Serializable]
    public class SaveData
    {
        public string classId;
        public int level;
        public int exp;
        public int gold;
        public int currentHp;
        public int currentMp;
        public float[] position;

        public List<SavedItem> inventoryItems;
        public Dictionary<string, string> equippedItems;
        public List<string> completedQuests;
        public List<SavedQuestProgress> activeQuests;
        public string[] equippedSkillIds;
    }

    [System.Serializable]
    public class SavedItem
    {
        public string itemId;
        public int amount;
    }

    [System.Serializable]
    public class SavedQuestProgress
    {
        public string questId;
        public int[] objectiveProgress;
    }
}
