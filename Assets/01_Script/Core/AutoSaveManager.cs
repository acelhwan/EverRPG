using UnityEngine;
using EverRPG.Services;
using EverRPG.Save;
using EverRPG.Character;
using EverRPG.Inventory;
using EverRPG.Quest;

namespace EverRPG.Core
{
    /// <summary>
    /// 이벤트 기반 자동 세이브 매니저.
    /// 게임 내 상태 변화(아이템/장비/에플/EXP/퀘스트/스킬) 발생 시 즉시 저장.
    /// 이동 시 일정 거리(10m)마다 위치 저장.
    /// 맵 이동/앱 종료/백그라운드 시 전체 저장.
    /// </summary>
    public class AutoSaveManager : MonoBehaviour
    {
        [Header("Settings")]
        /// <summary> 위치 저장 트리거 거리 (이만큼 이동하면 위치만 저장) </summary>
        [SerializeField] private float _positionSaveDistance = 10f;
        /// <summary> 최소 저장 간격 (초). 이벤트가 너무 빠르게 연속 발생해도 이 간격 이내면 스킵. </summary>
        [SerializeField] private float _minSaveInterval = 1f;

        [Header("References")]
        [SerializeField] private GameManager _gameManager;
        [SerializeField] private SceneLoader _sceneLoader;

        private ISaveService _saveService;
        private Transform _player;
        private Vector3 _lastSavedPosition;
        private float _lastSaveTime;

        /// <summary> 캐릭터명/직업ID 캐싱 (매 저장마다 Load 하지 않기 위해) </summary>
        private string _cachedCharacterName;
        private string _cachedClassId;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            _saveService = ServiceLocator.Get<ISaveService>();

            // 캐싱 — 최초 1회만 로드
            var existing = _saveService.Load();
            if (existing != null)
            {
                _cachedCharacterName = existing.characterName;
                _cachedClassId = existing.classId;
            }

            // 플레이어 찾기
            var playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null)
            {
                _player = playerObj.transform;
                _lastSavedPosition = _player.position;
            }

            // === 이벤트 구독 ===

            // 맵 이동 시 전체 저장
            if (_sceneLoader != null)
                _sceneLoader.OnSceneLoadStart += () => SaveGame("맵 이동");

            // 인벤토리 변경 시 즉시 저장
            var inventoryManager = FindObjectOfType<InventoryManager>();
            if (inventoryManager != null)
                inventoryManager.OnInventoryChanged += () => SaveGame("인벤토리 변경");

            // 장비 변경 시 즉시 저장
            var equipmentManager = FindObjectOfType<EquipmentManager>();
            if (equipmentManager != null)
                equipmentManager.OnEquipmentChanged += () => SaveGame("장비 변경");

            // 퀘스트 변경 시 즉시 저장
            var questManager = FindObjectOfType<QuestManager>();
            if (questManager != null)
            {
                questManager.OnQuestAccepted += (q) => SaveGame("퀘스트 수락");
                questManager.OnQuestCompleted += (q) => SaveGame("퀘스트 완료");
            }

            // 레벨업 시 즉시 저장
            var levelSystem = _gameManager?.LevelSystem;
            if (levelSystem != null)
                levelSystem.OnLevelUp += (level) => SaveGame("레벨업");
        }

        private void Update()
        {
            // 일정 거리 이동 시 위치 저장
            if (_player == null)
            {
                var playerObj = GameObject.FindWithTag("Player");
                if (playerObj != null)
                {
                    _player = playerObj.transform;
                    _lastSavedPosition = _player.position;
                }
                return;
            }

            float distance = Vector3.Distance(_player.position, _lastSavedPosition);
            if (distance >= _positionSaveDistance)
            {
                _lastSavedPosition = _player.position;
                SaveGame("이동 거리 초과");
            }
        }

        /// <summary> 현재 게임 상태를 즉시 저장. reason은 디버그 로그용. </summary>
        public void SaveGame(string reason = "수동")
        {
            // 최소 저장 간격 체크 (너무 빈번한 저장 방지)
            if (Time.time - _lastSaveTime < _minSaveInterval && reason != "맵 이동")
                return;

            if (_gameManager == null || _saveService == null) return;

            var stats = _gameManager.PlayerStats;
            var levelSystem = _gameManager.LevelSystem;
            if (stats == null) return;

            _lastSaveTime = Time.time;

            // 인벤토리 데이터 내보내기
            var inventoryService = ServiceLocator.Get<IInventoryService>() as LocalInventoryService;
            var inventoryExport = inventoryService?.ExportToSave();

            // 현재 플레이어 위치
            float[] position = null;
            if (_player != null)
            {
                position = new float[]
                {
                    _player.position.x,
                    _player.position.y,
                    _player.position.z
                };
            }

            // 퀘스트 상태 내보내기
            var questService = ServiceLocator.Get<IQuestStateService>();
            var activeQuests = questService?.GetActiveQuests();
            var savedQuests = new System.Collections.Generic.List<SavedQuestProgress>();
            if (activeQuests != null)
            {
                foreach (var progress in activeQuests)
                {
                    savedQuests.Add(new SavedQuestProgress
                    {
                        questId = progress.Quest.questId,
                        objectiveProgress = progress.ObjectiveProgress
                    });
                }
            }

            // SaveData 구성
            var saveData = new SaveData
            {
                characterName = _cachedCharacterName ?? "Player",
                classId = _cachedClassId ?? "",
                level = stats.Level,
                exp = levelSystem?.CurrentExp ?? 0,
                eple = inventoryService?.Eple ?? 0,
                currentHp = stats.CurrentHp,
                currentMp = stats.CurrentMp,
                position = position,
                lastMapId = _sceneLoader?.CurrentMap?.mapId ?? "",
                inventoryItems = inventoryExport?.items,
                equippedItems = inventoryExport?.equipment,
                completedQuests = (questService as LocalQuestStateService)?.ExportCompletedQuests()
                    ?? new System.Collections.Generic.List<string>(),
                activeQuests = savedQuests,
                equippedSkillIds = new string[0]
            };

            _saveService.Save(saveData);

            #if UNITY_EDITOR
            Debug.Log($"[AutoSave] {reason} — Lv.{stats.Level} HP:{stats.CurrentHp} 에플:{inventoryService?.Eple}");
            #endif
        }

        /// <summary> 저장된 데이터를 불러와 게임 상태에 적용. GameManager 초기화 후 호출. </summary>
        public void LoadGame()
        {
            if (_saveService == null) return;

            var saveData = _saveService.Load();
            if (saveData == null) return;

            // 캐싱 업데이트
            _cachedCharacterName = saveData.characterName;
            _cachedClassId = saveData.classId;

            // 스탯 복원
            var stats = _gameManager?.PlayerStats;
            if (stats != null)
            {
                stats.SetLevel(saveData.level);
                // HP/MP를 저장된 값으로 정확히 복원
                stats.SetCurrentHp(saveData.currentHp);
                stats.SetCurrentMp(saveData.currentMp);
            }

            // EXP 복원
            var levelSystem = _gameManager?.LevelSystem;
            levelSystem?.SetExp(saveData.exp);

            // 인벤토리 + 장비 + 에플 복원
            var inventoryService = ServiceLocator.Get<IInventoryService>() as LocalInventoryService;
            var itemDatabase = _gameManager?.ItemDatabase;
            if (inventoryService != null && itemDatabase != null)
            {
                inventoryService.LoadFromSave(
                    saveData.inventoryItems,
                    saveData.equippedItems,
                    saveData.eple,
                    (itemId) => itemDatabase.GetById(itemId)
                );
            }

            // 완료된 퀘스트 복원
            var questService = ServiceLocator.Get<IQuestStateService>() as LocalQuestStateService;
            if (questService != null && saveData.completedQuests != null)
                questService.LoadCompletedQuests(saveData.completedQuests);

            // 위치 복원
            if (saveData.position != null && _player != null)
            {
                _player.position = new Vector3(
                    saveData.position[0],
                    saveData.position[1],
                    saveData.position[2]);
                _lastSavedPosition = _player.position;
            }

            Debug.Log($"[AutoSave] 로드 완료: {saveData.characterName} Lv.{saveData.level}");
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            // 모바일 — 앱이 백그라운드로 갈 때 즉시 저장
            if (pauseStatus)
                SaveGame("앱 백그라운드");
        }

        private void OnApplicationQuit()
        {
            // 앱 종료 시 즉시 저장
            SaveGame("앱 종료");
        }

        private void OnDestroy()
        {
            if (_sceneLoader != null)
                _sceneLoader.OnSceneLoadStart -= () => SaveGame("맵 이동");
        }
    }
}
