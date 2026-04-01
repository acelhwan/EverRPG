using UnityEngine;
using AcelRPG.Character;
using AcelRPG.Data;
using AcelRPG.Services;

namespace AcelRPG.Core
{
    public class GameManager : MonoBehaviour
    {
        [Header("Player")]
        [SerializeField] private ClassData _selectedClass;
        [SerializeField] private PlayerController _playerController;
        [SerializeField] private PlayerCombat _playerCombat;

        [Header("Settings")]
        [SerializeField] private int _inventoryMaxSlots = 50;

        private CharacterStats _playerStats;
        private SkillSlotManager _skillSlots;

        private void Awake()
        {
            RegisterServices();
            InitializePlayer();
        }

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

        private void InitializePlayer()
        {
            _playerStats = new CharacterStats(_selectedClass, level: 1);
            _skillSlots = new SkillSlotManager();

            if (_selectedClass.defaultSkills != null)
                _skillSlots.SetDefaultSkills(_selectedClass.defaultSkills);

            var damageReceiver = _playerController.GetComponent<DamageReceiver>();
            damageReceiver.Initialize(_playerStats);

            _playerCombat.Initialize(_playerStats, _skillSlots);
        }

        public CharacterStats PlayerStats => _playerStats;
    }
}
