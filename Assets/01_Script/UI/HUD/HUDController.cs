using UnityEngine;
using UnityEngine.UIElements;
using AcelRPG.Character;

namespace AcelRPG.UI.HUD
{
    /// <summary> HUD 전체 컨트롤러. 조이스틱/액션버튼/상태바를 초기화하고 PlayerController/Combat에 연결. </summary>
    public class HUDController : MonoBehaviour
    {
        [SerializeField] private UIDocument _document;
        [SerializeField] private PlayerController _playerController;
        [SerializeField] private PlayerCombat _playerCombat;

        private VirtualJoystick _joystick;
        private ActionButtons _actionButtons;
        private PlayerStatusBar _statusBar;

        private void OnEnable()
        {
            var root = _document.rootVisualElement;

            var joystickArea = root.Q("joystick-area");
            var joystickBg = root.Q("joystick-bg");
            var joystickHandle = root.Q("joystick-handle");
            _joystick = new VirtualJoystick(joystickArea, joystickBg, joystickHandle);

            _actionButtons = new ActionButtons(root);
            _actionButtons.OnAttack += () => _playerCombat?.BasicAttack();
            _actionButtons.OnJump += () => _playerController?.RequestJump();
            _actionButtons.OnSkillUsed += (idx) => _playerCombat?.UseSkill(idx);

            _statusBar = new PlayerStatusBar(root);
        }

        private void Update()
        {
            if (_playerController != null)
                _playerController.SetMoveInput(_joystick.Value);
        }

        public void RefreshStatusBar(CharacterStats stats, int currentExp, int requiredExp)
        {
            _statusBar?.UpdateStats(stats, currentExp, requiredExp);
        }
    }
}
