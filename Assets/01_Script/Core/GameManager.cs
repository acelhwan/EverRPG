using UnityEngine;
using EverRPG.Character;
using EverRPG.Data;
using EverRPG.Services;

namespace EverRPG.Core
{
    /// <summary> 게임 매니저. 서비스 등록, 플레이어 초기화를 담당하는 최상위 관리자. </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("Player")]
        [SerializeField] private ClassData _selectedClass;
        [SerializeField] private PlayerController _playerController;
        [SerializeField] private PlayerCombat _playerCombat;

        [Header("Death/Revive")]
        [SerializeField] private DeathReviveManager _deathReviveManager;

        [Header("Auto Save")]
        /// <summary> 자동 세이브 매니저 참조 </summary>
        [SerializeField] private AutoSaveManager _autoSaveManager;

        [Header("Database")]
        /// <summary> 아이템 데이터베이스 — ID로 ItemData 조회용 </summary>
        [SerializeField] private ItemDatabase _itemDatabase;
        public ItemDatabase ItemDatabase => _itemDatabase;

        [Header("Settings")]
        [SerializeField] private int _inventoryMaxSlots = 50;

        private CharacterStats _playerStats;
        private SkillSlotManager _skillSlots;
        private LevelSystem _levelSystem;
        public LevelSystem LevelSystem => _levelSystem;

        private void Awake()
        {
            RegisterServices();
            InitializePlayer();

            // 저장된 데이터가 있으면 자동 로드
            if (_autoSaveManager != null)
                _autoSaveManager.LoadGame();
        }

        // 모든 서비스(인벤토리/보상/퀘스트/세이브)를 ServiceLocator에 등록
        private void RegisterServices()
        {
            ServiceLocator.Reset();
            ServiceLocator.Register<IInventoryService>(
                new LocalInventoryService(_inventoryMaxSlots));
            ServiceLocator.Register<IRewardService>(
                new LocalRewardService());
            ServiceLocator.Register<IQuestStateService>(
                new LocalQuestStateService());
            ServiceLocator.Register<ISaveService>(
                new LocalSaveService());
        }

        // 선택된 직업으로 플레이어 스탯/스킬/컴포넌트 초기화
        private void InitializePlayer()
        {
            _playerStats = new CharacterStats(_selectedClass, level: 1);
            _skillSlots = new SkillSlotManager();

            if (_selectedClass.defaultSkills != null)
                _skillSlots.SetDefaultSkills(_selectedClass.defaultSkills);

            var damageReceiver = _playerController.GetComponent<DamageReceiver>();
            damageReceiver.Initialize(_playerStats);

            _playerCombat.Initialize(_playerStats, _skillSlots);

            // 레벨 시스템 초기화
            _levelSystem = new LevelSystem(_playerStats);
            _levelSystem.OnLevelUp += (newLevel) =>
            {
                Debug.Log($"레벨 업! Lv.{newLevel}");
            };

            // 사망/부활 시스템 초기화
            if (_deathReviveManager != null)
                _deathReviveManager.Initialize(_playerStats);
        }

        public CharacterStats PlayerStats => _playerStats;
    }
}
