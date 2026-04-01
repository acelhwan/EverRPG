using UnityEngine;
using AcelRPG.UI.Inventory;
using AcelRPG.UI.Quest;

namespace AcelRPG.UI.Common
{
    /// <summary> UI 매니저. 인게임 패널(인벤토리/퀘스트/대화) 전환을 관리. </summary>
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private InventoryUIController _inventoryUI;
        [SerializeField] private QuestLogUIController _questLogUI;
        [SerializeField] private DialogueUIController _dialogueUI;

        private bool _isAnyPanelOpen;

        public bool IsAnyPanelOpen => _isAnyPanelOpen;

        /// <summary> 인벤토리 창 열기/닫기 토글. </summary>
        public void ToggleInventory()
        {
            if (_isAnyPanelOpen)
            {
                CloseAll();
                return;
            }
            _inventoryUI.Show();
            _isAnyPanelOpen = true;
        }

        /// <summary> 퀘스트 로그 창 열기/닫기 토글. </summary>
        public void ToggleQuestLog()
        {
            if (_isAnyPanelOpen)
            {
                CloseAll();
                return;
            }
            _questLogUI.Show();
            _isAnyPanelOpen = true;
        }

        /// <summary> 열려있는 모든 패널을 닫는다. </summary>
        public void CloseAll()
        {
            _inventoryUI.Hide();
            _questLogUI.Hide();
            _dialogueUI.Hide();
            _isAnyPanelOpen = false;
        }

        public DialogueUIController GetDialogueUI() => _dialogueUI;
    }
}
