using UnityEngine;
using AcelRPG.UI.Inventory;
using AcelRPG.UI.Quest;
using AcelRPG.UI.Character;
using AcelRPG.UI.Skill;
using AcelRPG.UI.Map;
using AcelRPG.UI.Settings;
using AcelRPG.Core;

namespace AcelRPG.UI.Common
{
    /// <summary> UI 매니저. 인게임 패널 6종의 열기/닫기를 관리. </summary>
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private InventoryUIController _inventoryUI;
        [SerializeField] private QuestLogUIController _questLogUI;
        [SerializeField] private DialogueUIController _dialogueUI;
        [SerializeField] private CharacterWindowController _characterUI;
        [SerializeField] private SkillManageUIController _skillUI;
        [SerializeField] private MapUIController _mapUI;
        [SerializeField] private SettingsUIController _settingsUI;
        [SerializeField] private GameManager _gameManager;

        private bool _isAnyPanelOpen;

        public bool IsAnyPanelOpen => _isAnyPanelOpen;

        /// <summary> 캐릭터 창 토글. GameManager에서 스탯 정보를 가져와 표시. </summary>
        public void ToggleCharacter()
        {
            if (_isAnyPanelOpen) { CloseAll(); return; }
            if (_gameManager != null && _characterUI != null)
            {
                var stats = _gameManager.PlayerStats;
                var levelSystem = _gameManager.LevelSystem;
                _characterUI.Show(stats, "캐릭터", "직업",
                    levelSystem?.CurrentExp ?? 0,
                    levelSystem?.RequiredExp ?? 100);
            }
            _isAnyPanelOpen = true;
        }

        /// <summary> 인벤토리 창 토글. </summary>
        public void ToggleInventory()
        {
            if (_isAnyPanelOpen) { CloseAll(); return; }
            _inventoryUI.Show();
            _isAnyPanelOpen = true;
        }

        /// <summary> 스킬 관리 창 토글. </summary>
        public void ToggleSkill()
        {
            if (_isAnyPanelOpen) { CloseAll(); return; }
            _skillUI.Show();
            _isAnyPanelOpen = true;
        }

        /// <summary> 퀘스트 로그 창 토글. </summary>
        public void ToggleQuestLog()
        {
            if (_isAnyPanelOpen) { CloseAll(); return; }
            _questLogUI.Show();
            _isAnyPanelOpen = true;
        }

        /// <summary> 지도 창 토글. </summary>
        public void ToggleMap()
        {
            if (_isAnyPanelOpen) { CloseAll(); return; }
            _mapUI.Show();
            _isAnyPanelOpen = true;
        }

        /// <summary> 설정 창 토글. </summary>
        public void ToggleSettings()
        {
            if (_isAnyPanelOpen) { CloseAll(); return; }
            _settingsUI.Show();
            _isAnyPanelOpen = true;
        }

        /// <summary> 열려있는 모든 패널을 닫는다. null 체크 포함. </summary>
        public void CloseAll()
        {
            _inventoryUI?.Hide();
            _questLogUI?.Hide();
            _dialogueUI?.Hide();
            _characterUI?.Hide();
            _skillUI?.Hide();
            _mapUI?.Hide();
            _settingsUI?.Hide();
            _isAnyPanelOpen = false;
        }

        public DialogueUIController GetDialogueUI() => _dialogueUI;
        public CharacterWindowController GetCharacterUI() => _characterUI;
        public SkillManageUIController GetSkillUI() => _skillUI;
    }
}
