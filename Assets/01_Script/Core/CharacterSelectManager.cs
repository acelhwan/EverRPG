using UnityEngine;
using AcelRPG.Data;
using AcelRPG.Save;
using AcelRPG.Services;

namespace AcelRPG.Core
{
    /// <summary> 캐릭터 생성/선택 매니저. MVP는 1캐릭터만 지원. </summary>
    public class CharacterSelectManager : MonoBehaviour
    {
        [Header("Available Classes")]
        /// <summary> 선택 가능한 직업 목록 (전사/궁수/마법사) </summary>
        [SerializeField] private ClassData[] _availableClasses;

        [Header("Default Map")]
        /// <summary> 새 캐릭터의 시작 맵 </summary>
        [SerializeField] private MapData _startingMap;

        private ISaveService _saveService;

        private ISaveService SaveService
        {
            get
            {
                if (_saveService == null)
                    _saveService = ServiceLocator.Get<ISaveService>();
                return _saveService;
            }
        }

        public ClassData[] AvailableClasses => _availableClasses;

        public System.Action<SaveData> OnCharacterReady;

        /// <summary> 기존 캐릭터가 있는지 확인. </summary>
        public bool HasExistingCharacter()
        {
            return SaveService.HasSave();
        }

        /// <summary> 기존 캐릭터 데이터를 불러온다. </summary>
        public SaveData LoadCharacter()
        {
            return SaveService.Load();
        }

        /// <summary> 새 캐릭터 생성. 직업 선택 + 이름 입력 후 호출. </summary>
        public SaveData CreateCharacter(string characterName, ClassData selectedClass)
        {
            var saveData = new SaveData
            {
                classId = selectedClass.classId,
                characterName = characterName,
                level = 1,
                exp = 0,
                eple = 0,
                currentHp = selectedClass.baseHp,
                currentMp = selectedClass.baseMp,
                lastMapId = _startingMap.mapId,
                position = new float[]
                {
                    _startingMap.defaultSpawnPosition.x,
                    _startingMap.defaultSpawnPosition.y,
                    _startingMap.defaultSpawnPosition.z
                },
                inventoryItems = new System.Collections.Generic.List<SavedItem>(),
                completedQuests = new System.Collections.Generic.List<string>(),
                activeQuests = new System.Collections.Generic.List<SavedQuestProgress>(),
                equippedSkillIds = new string[0]
            };

            SaveService.Save(saveData);
            OnCharacterReady?.Invoke(saveData);
            return saveData;
        }
    }
}
