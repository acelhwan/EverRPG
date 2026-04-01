using System.Collections.Generic;

namespace AcelRPG.Save
{
    /// <summary> 전체 게임 세이브 데이터 구조. JSON 직렬화 대상. </summary>
    [System.Serializable]
    public class SaveData
    {
        public string classId;
        /// <summary> 캐릭터 이름 </summary>
        public string characterName;
        public int level;
        public int exp;
        public int gold;
        /// <summary> 보유 에플 (화폐) </summary>
        public int eple;
        public int currentHp;
        public int currentMp;
        /// <summary> 마지막으로 있었던 맵 ID </summary>
        public string lastMapId;
        public float[] position;

        public List<SavedItem> inventoryItems;
        /// <summary> 장착 장비 목록 (Dictionary 대신 List로 직렬화). </summary>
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
