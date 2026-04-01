using UnityEngine;
using UnityEngine.UIElements;
using AcelRPG.Core;

namespace AcelRPG.UI.Settings
{
    /// <summary> 설정 UI 컨트롤러. BGM/SFX 볼륨, 그래픽 품질, 로그아웃 처리. </summary>
    public class SettingsUIController : MonoBehaviour
    {
        [SerializeField] private UIDocument _document;

        private VisualElement _root;

        public System.Action OnLogoutRequested;

        private void OnEnable()
        {
            _root = _document.rootVisualElement.Q("settings-root");

            _root.Q<Slider>("slider-bgm").RegisterValueChangedCallback(evt =>
            {
                AudioListener.volume = evt.newValue;
            });

            _root.Q<Button>("btn-logout").clicked += () =>
            {
                Hide();
                OnLogoutRequested?.Invoke();
            };

            _root.Q<Button>("btn-close").clicked += Hide;
            Hide();
        }

        /// <summary> 설정 화면 표시. </summary>
        public void Show()
        {
            _root.style.display = DisplayStyle.Flex;
        }

        /// <summary> 설정 화면 숨김. </summary>
        public void Hide()
        {
            _root.style.display = DisplayStyle.None;
        }
    }
}
