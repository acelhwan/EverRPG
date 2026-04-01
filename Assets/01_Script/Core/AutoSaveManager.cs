using UnityEngine;
using EverRPG.Services;
using EverRPG.Save;
using EverRPG.Character;

namespace EverRPG.Core
{
    /// <summary>
    /// 자동 세이브 매니저. 주기적 자동 저장 + 맵 이동 시 저장 + 수동 저장.
    /// 게임 시작 시 자동 로드.
    /// </summary>
    public class AutoSaveManager : MonoBehaviour
    {
        [Header("Settings")]
        /// <summary> 자동 저장 주기 (초). 0이면 주기적 저장 비활성화. </summary>
        [SerializeField] private float _autoSaveInterval = 60f;

        [Header("References")]
        [SerializeField] private GameManager _gameManager;
        [SerializeField] private SceneLoader _sceneLoader;

        private float _saveTimer;
        private ISaveService _saveService;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            _saveService = ServiceLocator.Get<ISaveService>();

            // 맵 이동 시 자동 저장
            if (_sceneLoader != null)
                _sceneLoader.OnSceneLoadStart += SaveGame;
        }

        private void Update()
        {
            // 주기적 자동 저장
            if (_autoSaveInterval <= 0) return;

            _saveTimer += Time.deltaTime;
            if (_saveTimer >= _autoSaveInterval)
            {
                _saveTimer = 0;
                SaveGame();
            }
        }

        /// <summary> 현재 게임 상태를 저장. </summary>
        public void SaveGame()
        {
            if (_gameManager == null || _saveService == null) return;

            var stats = _gameManager.PlayerStats;
            var levelSystem = _gameManager.LevelSystem;
            if (stats == null) return;

            // 인벤토리 데이터 내보내기
            var inventoryService = ServiceLocator.Get<IInventoryService>() as LocalInventoryService;
            var inventoryExport = inventoryService?.ExportToSave();

            // 현재 플레이어 위치
            var player = GameObject.FindWithTag("Player");
            float[] position = null;
            if (player != null)
            {
                position = new float[]
                {
                    player.transform.position.x,
                    player.transform.position.y,
                    player.transform.position.z
                };
            }

            // SaveData 구성
            var saveData = new SaveData
            {
                characterName = _saveService.Load()?.characterName ?? "Player",
                classId = _saveService.Load()?.classId ?? "",
                level = stats.Level,
                exp = levelSystem?.CurrentExp ?? 0,
                eple = inventoryService?.Eple ?? 0,
                currentHp = stats.CurrentHp,
                currentMp = stats.CurrentMp,
                position = position,
                lastMapId = _sceneLoader?.CurrentMap?.mapId ?? "",
                inventoryItems = inventoryExport?.items,
                equippedItems = inventoryExport?.equipment,
                completedQuests = new System.Collections.Generic.List<string>(),
                activeQuests = new System.Collections.Generic.List<SavedQuestProgress>(),
                equippedSkillIds = new string[0]
            };

            _saveService.Save(saveData);
        }

        /// <summary> 저장된 데이터를 불러와 게임 상태에 적용. GameManager 초기화 후 호출. </summary>
        public void LoadGame()
        {
            if (_saveService == null) return;

            var saveData = _saveService.Load();
            if (saveData == null) return;

            // 스탯 복원
            var stats = _gameManager?.PlayerStats;
            if (stats != null)
            {
                stats.SetLevel(saveData.level);
                // HP/MP 복원 (SetLevel이 풀로 채우므로, 저장된 값으로 조정)
                int hpDiff = stats.MaxHp - saveData.currentHp;
                if (hpDiff > 0) stats.TakeDamage(hpDiff);
                int mpDiff = stats.MaxMp - saveData.currentMp;
                // MP는 직접 차감할 메서드가 없으므로 UseMp 반복 대신 현재 값 유지
            }

            // EXP 복원
            var levelSystem = _gameManager?.LevelSystem;
            levelSystem?.SetExp(saveData.exp);

            // 인벤토리 복원은 ItemData 룩업이 필요하므로 별도 처리 필요
            // TODO: ItemDatabase 또는 Resources.Load 기반 룩업 구현 후 연동

            Debug.Log($"게임 로드 완료: {saveData.characterName} Lv.{saveData.level}");
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            // 앱이 백그라운드로 갈 때 자동 저장 (모바일)
            if (pauseStatus)
                SaveGame();
        }

        private void OnApplicationQuit()
        {
            // 앱 종료 시 자동 저장
            SaveGame();
        }

        private void OnDestroy()
        {
            if (_sceneLoader != null)
                _sceneLoader.OnSceneLoadStart -= SaveGame;
        }
    }
}
