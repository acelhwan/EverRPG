using UnityEngine;
using UnityEngine.UIElements;
using AcelRPG.Core;
using AcelRPG.Data;

namespace AcelRPG.UI.Intro
{
    /// <summary> Intro 씬 UI 컨트롤러. 로그인 → 캐릭터 생성/선택 → 게임 시작 흐름 관리. </summary>
    public class IntroUIController : MonoBehaviour
    {
        [SerializeField] private UIDocument _document;
        [SerializeField] private AuthManager _authManager;
        [SerializeField] private CharacterSelectManager _charSelectManager;
        [SerializeField] private SceneLoader _sceneLoader;

        private VisualElement _root;
        private VisualElement _loginPanel;
        private VisualElement _createPanel;
        private VisualElement _selectPanel;

        private ClassData _selectedClass;

        private void OnEnable()
        {
            _root = _document.rootVisualElement;
            _loginPanel = _root.Q("login-panel");
            _createPanel = _root.Q("create-panel");
            _selectPanel = _root.Q("select-panel");

            // 로그인 버튼
            _root.Q<Button>("btn-guest-login").clicked += OnGuestLogin;

            // 캐릭터 생성 버튼
            _root.Q<Button>("btn-create").clicked += OnCreateCharacter;

            // 게임 시작 버튼
            _root.Q<Button>("btn-start").clicked += OnStartGame;

            // 자동 로그인 시도
            if (_authManager.TryAutoLogin())
                OnLoginSuccess(_authManager.UserId);
        }

        /// <summary> 게스트 로그인 버튼 핸들러. AuthManager를 통해 게스트 로그인 후 로그인 성공 처리. </summary>
        private void OnGuestLogin()
        {
            _authManager.GuestLogin();
            OnLoginSuccess(_authManager.UserId);
        }

        /// <summary> 로그인 성공 처리. 기존 캐릭터 유무에 따라 선택 화면 또는 생성 화면으로 전환. </summary>
        private void OnLoginSuccess(string userId)
        {
            _loginPanel.style.display = DisplayStyle.None;

            if (_charSelectManager.HasExistingCharacter())
            {
                // 기존 캐릭터 있음 → 선택 화면
                var saveData = _charSelectManager.LoadCharacter();
                _selectPanel.Q<Label>("select-info").text =
                    $"{saveData.characterName} (Lv.{saveData.level})";
                _selectPanel.style.display = DisplayStyle.Flex;
            }
            else
            {
                // 캐릭터 없음 → 생성 화면
                ShowCreatePanel();
            }
        }

        /// <summary> 캐릭터 생성 패널 표시. 직업 선택 버튼을 동적으로 생성하여 표시. </summary>
        private void ShowCreatePanel()
        {
            _createPanel.style.display = DisplayStyle.Flex;

            // 직업 선택 버튼 생성
            var classSelection = _root.Q("class-selection");
            classSelection.Clear();

            foreach (var classData in _charSelectManager.AvailableClasses)
            {
                var classRef = classData; // capture for closure
                var btn = new Button();
                btn.AddToClassList("class-btn");
                btn.clicked += () =>
                {
                    _selectedClass = classRef;
                    foreach (var child in classSelection.Children())
                        child.RemoveFromClassList("selected");
                    btn.AddToClassList("selected");
                };

                var nameLabel = new Label(classData.displayName);
                nameLabel.AddToClassList("class-btn-name");
                btn.Add(nameLabel);

                classSelection.Add(btn);
            }
        }

        /// <summary> 직업 선택. 선택된 직업을 저장하고 버튼 선택 상태를 갱신. </summary>
        private void SelectClass(ClassData classData, VisualElement container)
        {
            _selectedClass = classData;
            foreach (var child in container.Children())
            {
                child.RemoveFromClassList("selected");
            }
        }

        /// <summary> 캐릭터 생성 버튼 핸들러. 이름과 직업 검증 후 캐릭터를 생성하고 게임 씬을 로드. </summary>
        private void OnCreateCharacter()
        {
            var nameField = _root.Q<TextField>("input-name");
            string charName = nameField.value;

            if (string.IsNullOrEmpty(charName) || _selectedClass == null)
                return;

            var saveData = _charSelectManager.CreateCharacter(charName, _selectedClass);
            _sceneLoader.LoadFromSave(saveData);
        }

        /// <summary> 게임 시작 버튼 핸들러. 기존 캐릭터 데이터를 로드하여 게임 씬으로 전환. </summary>
        private void OnStartGame()
        {
            var saveData = _charSelectManager.LoadCharacter();
            _sceneLoader.LoadFromSave(saveData);
        }
    }
}
