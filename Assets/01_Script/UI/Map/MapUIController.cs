using UnityEngine;
using UnityEngine.UIElements;
using EverRPG.Core;
using EverRPG.Data;

namespace EverRPG.UI.Map
{
    /// <summary> 지도 UI 컨트롤러. 현재 맵과 이동 가능한 맵 목록을 표시. </summary>
    public class MapUIController : MonoBehaviour
    {
        [SerializeField] private UIDocument _document;

        private VisualElement _root;
        private ScrollView _mapList;
        private SceneLoader _sceneLoader;

        private void OnEnable()
        {
            _root = _document.rootVisualElement.Q("map-root");
            _mapList = _root.Q<ScrollView>("map-list");
            _root.Q<Button>("btn-close").clicked += Hide;
            _sceneLoader = FindObjectOfType<SceneLoader>();
            Hide();
        }

        /// <summary> 지도 화면 표시. </summary>
        public void Show()
        {
            RefreshMapList();
            _root.style.display = DisplayStyle.Flex;
        }

        /// <summary> 지도 화면 숨김. </summary>
        public void Hide()
        {
            _root.style.display = DisplayStyle.None;
        }

        private void RefreshMapList()
        {
            _mapList.Clear();

            var currentMap = _sceneLoader?.CurrentMap;
            _root.Q<Label>("current-map").text = currentMap != null
                ? $"현재 위치: {currentMap.displayName}"
                : "현재 위치: 알 수 없음";

            if (currentMap?.connectedMaps == null) return;

            foreach (var connection in currentMap.connectedMaps)
            {
                var entry = new VisualElement();
                entry.AddToClassList("map-entry");

                var nameLabel = new Label(connection.targetMap.displayName);
                nameLabel.AddToClassList("map-entry-name");
                entry.Add(nameLabel);

                var btn = new Button(() =>
                {
                    Hide();
                    _sceneLoader.LoadMap(connection.targetMap, connection.arrivalPosition);
                });
                btn.text = "이동";
                btn.AddToClassList("map-entry-btn");
                entry.Add(btn);

                _mapList.Add(entry);
            }
        }
    }
}
