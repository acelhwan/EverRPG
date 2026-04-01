using UnityEngine;
using UnityEngine.UIElements;
using AcelRPG.Core;
using AcelRPG.Data;
using AcelRPG.Services;

namespace AcelRPG.UI.Inventory
{
    /// <summary> 인벤토리 UI 컨트롤러. 탭 필터, 가방 그리드, 장비 패널을 관리. </summary>
    public class InventoryUIController : MonoBehaviour
    {
        [SerializeField] private UIDocument _document;

        private VisualElement _root;
        private ScrollView _bagGrid;
        private Label _bagCount;
        private IInventoryService _service;
        private ItemType? _currentFilter;

        private void OnEnable()
        {
            _service = ServiceLocator.Get<IInventoryService>();
            _root = _document.rootVisualElement;
            _bagGrid = _root.Q<ScrollView>("bag-grid");
            _bagCount = _root.Q<Label>("bag-count");

            _root.Q<Button>("tab-all").clicked += () => SetFilter(null);
            _root.Q<Button>("tab-equip").clicked += () => SetFilter(ItemType.Equipment);
            _root.Q<Button>("tab-consume").clicked += () => SetFilter(ItemType.Consumable);
            _root.Q<Button>("tab-quest").clicked += () => SetFilter(ItemType.Quest);
            _root.Q<Button>("tab-material").clicked += () => SetFilter(ItemType.Material);
            _root.Q<Button>("btn-close").clicked += Hide;

            RefreshGrid();
        }

        /// <summary> 인벤토리 화면 표시/숨김. </summary>
        public void Show()
        {
            _root.style.display = DisplayStyle.Flex;
            RefreshGrid();
        }

        /// <summary> 인벤토리 화면 표시/숨김. </summary>
        public void Hide()
        {
            _root.style.display = DisplayStyle.None;
        }

        // 탭 필터 변경 시 그리드 새로고침
        private void SetFilter(ItemType? filter)
        {
            _currentFilter = filter;
            RefreshGrid();
        }

        // 현재 필터에 맞는 아이템만 그리드에 표시
        private void RefreshGrid()
        {
            _bagGrid.Clear();
            var items = _service.GetAllItems();

            foreach (var slot in items)
            {
                if (_currentFilter.HasValue && slot.Item.itemType != _currentFilter.Value)
                    continue;

                var element = new VisualElement();
                element.AddToClassList("bag-slot");

                if (slot.Item.icon != null)
                {
                    var icon = new VisualElement();
                    icon.style.backgroundImage = new StyleBackground(slot.Item.icon);
                    icon.style.flexGrow = 1;
                    element.Add(icon);
                }

                if (slot.Item.stackable && slot.Amount > 1)
                {
                    var amountLabel = new Label($"x{slot.Amount}");
                    amountLabel.style.fontSize = 8;
                    amountLabel.style.color = new Color(0.8f, 0.8f, 0.8f);
                    amountLabel.style.position = Position.Absolute;
                    amountLabel.style.right = 2;
                    amountLabel.style.bottom = 0;
                    element.Add(amountLabel);
                }

                element.style.borderLeftColor = GetGradeColor(slot.Item.grade);
                element.style.borderLeftWidth = 2;

                _bagGrid.Add(element);
            }

            _bagCount.text = $"{items.Count}/{_service.MaxSlots}";
        }

        // 아이템 등급별 테두리 색상 반환
        private Color GetGradeColor(ItemGrade grade) => grade switch
        {
            ItemGrade.Common => new Color(0.6f, 0.6f, 0.6f),
            ItemGrade.Uncommon => new Color(0.2f, 0.8f, 0.2f),
            ItemGrade.Rare => new Color(0.2f, 0.5f, 1f),
            ItemGrade.Epic => new Color(0.6f, 0.2f, 0.8f),
            ItemGrade.Legendary => new Color(1f, 0.6f, 0f),
            _ => Color.white,
        };
    }
}
