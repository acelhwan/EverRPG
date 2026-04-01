using System.Collections.Generic;

namespace AcelRPG.Save
{
    /// <summary> 전체 게임 세이브 데이터 구조. JSON 직렬화 대상. </summary>
    [System.Serializable]
    public class SaveData
    {
        public string classId;
        public string characterName;
        public int level;
        public int exp;
        public int gold;
        public int eple;
        public int currentHp;
        public int currentMp;
        public string lastMapId;
        public float[] position;

        public List<SavedItem> inventoryItems;
        /// <summary> 장착 장비 목록. 슬롯 이름 + 아이템 ID. </summary>
        public List<SavedEquipment> equippedItems;
        public List<string> completedQuests;
        public List<SavedQuestProgress> activeQuests;
        public string[] equippedSkillIds;
    }

    /// <summary> 저장용 아이템 정보. itemId + 수량. </summary>
    [System.Serializable]
    public class SavedItem
    {
        public string itemId;
        public int amount;
    }

    /// <summary> 저장용 퀘스트 진행 정보. questId + 목표별 진행도. </summary>
    [System.Serializable]
    public class SavedQuestProgress
    {
        public string questId;
        public int[] objectiveProgress;
    }

    /// <summary> 저장용 장착 장비 정보. 슬롯 이름과 아이템 고유 ID. </summary>
    [System.Serializable]
    public class SavedEquipment
    {
        public string slotName;
        public string itemId;
    }
}
