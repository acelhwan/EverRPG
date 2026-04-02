using UnityEngine;
using UnityEngine.UIElements;
using EverRPG.Core;
using EverRPG.Data;
using EverRPG.Services;
using EverRPG.Inventory;

namespace EverRPG.UI.Inventory
{
    /// <summary>
    /// 아이템 툴팁 컨트롤러. 아이템 터치 시 상세 정보 팝업 표시.
    /// 장착/사용/버리기 액션 버튼 포함.
    /// </summary>
    public class ItemTooltipController : MonoBehaviour
    {
        [SerializeField] private UIDocument _document;

        private VisualElement _root;
        private Label _nameLabel, _gradeLabel, _typeLabel, _statsLabel, _descLabel, _priceLabel;
        private Button _btnEquip, _btnUse, _btnDrop, _btnClose;

        private ItemInstance _currentItem;
        private EquipmentManager _equipmentManager;

        /// <summary> 아이템 사용/장착/버리기 후 호출되는 이벤트 </summary>
        public System.Action OnItemAction;

        private void OnEnable()
        {
            _root = _document.rootVisualElement.Q("tooltip-root");
            _nameLabel  = _root.Q<Label>("tooltip-name");
            _gradeLabel = _root.Q<Label>("tooltip-grade");
            _typeLabel  = _root.Q<Label>("tooltip-type");
            _statsLabel = _root.Q<Label>("tooltip-stats");
            _descLabel  = _root.Q<Label>("tooltip-desc");
            _priceLabel = _root.Q<Label>("tooltip-price");

            _btnEquip = _root.Q<Button>("btn-equip");
            _btnUse   = _root.Q<Button>("btn-use");
            _btnDrop  = _root.Q<Button>("btn-drop");
            _btnClose = _root.Q<Button>("btn-close-tooltip");

            if (_btnEquip != null) _btnEquip.clicked += OnEquip;
            if (_btnUse   != null) _btnUse.clicked   += OnUse;
            if (_btnDrop  != null) _btnDrop.clicked  += OnDrop;
            if (_btnClose != null) _btnClose.clicked  += Hide;

            _equipmentManager = FindObjectOfType<EquipmentManager>();
            Hide();
        }

        /// <summary> 아이템 툴팁 표시. </summary>
        public void Show(ItemInstance item)
        {
            _currentItem = item;
            var data = item.Data;

            // 이름 (등급 색상 적용)
            _nameLabel.text = data.displayName;
            _nameLabel.style.color = GetGradeColor(data.grade);

            // 등급 텍스트 및 색상
            _gradeLabel.text = GetGradeName(data.grade);
            _gradeLabel.style.color = GetGradeColor(data.grade);

            // 아이템 타입/장착 슬롯 표시
            _typeLabel.text = GetTypeName(data.itemType, data.equipSlot);

            // 스탯 정보 구성
            string stats = "";
            if (data.itemType == ItemType.Equipment)
            {
                stats = $"ATK +{item.TotalAtk}  DEF +{item.TotalDef}\nHP +{item.TotalHp}  MP +{item.TotalMp}";
                if (item.RandomBonusAtk > 0 || item.RandomBonusDef > 0 ||
                    item.RandomBonusHp  > 0 || item.RandomBonusMp  > 0)
                    stats += $"\n(추가: ATK+{item.RandomBonusAtk} DEF+{item.RandomBonusDef} HP+{item.RandomBonusHp} MP+{item.RandomBonusMp})";
            }
            else if (data.itemType == ItemType.Consumable)
            {
                if (data.healHp > 0)       stats += $"HP 회복: {data.healHp}\n";
                if (data.healMp > 0)       stats += $"MP 회복: {data.healMp}\n";
                if (data.buffDuration > 0) stats += $"지속: {data.buffDuration}초";
            }
            _statsLabel.text = stats;

            // 아이템 설명
            _descLabel.text = data.description;

            // 판매 가격
            _priceLabel.text = $"판매가: {data.sellPrice} 에플";

            // 버튼 표시/숨김 제어
            bool isEquip      = data.itemType == ItemType.Equipment;
            bool isConsumable = data.itemType == ItemType.Consumable;
            bool isQuest      = data.itemType == ItemType.Quest;

            SetButtonVisible(_btnEquip, isEquip);
            SetButtonVisible(_btnUse,   isConsumable);
            SetButtonVisible(_btnDrop, !isQuest); // 퀘스트 아이템은 버리기 불가

            _root.style.display = DisplayStyle.Flex;
        }

        /// <summary> 툴팁 숨김. </summary>
        public void Hide()
        {
            _root.style.display = DisplayStyle.None;
            _currentItem = null;
        }

        /// <summary> 장착 버튼 처리. </summary>
        private void OnEquip()
        {
            if (_currentItem == null || _equipmentManager == null) return;
            _equipmentManager.Equip(_currentItem);
            OnItemAction?.Invoke();
            Hide();
        }

        /// <summary> 사용 버튼 처리. HP/MP 회복 효과 적용. </summary>
        private void OnUse()
        {
            if (_currentItem == null) return;
            var inventory = ServiceLocator.Get<IInventoryService>();
            inventory.UseItem(_currentItem);

            // 소비 효과 적용 (HP/MP 회복)
            var gameManager = FindObjectOfType<Core.GameManager>();
            if (gameManager?.PlayerStats != null)
            {
                var playerStats = gameManager.PlayerStats;
                if (_currentItem.Data.healHp > 0) playerStats.Heal(_currentItem.Data.healHp);
                if (_currentItem.Data.healMp > 0) playerStats.RestoreMp(_currentItem.Data.healMp);
            }

            OnItemAction?.Invoke();
            Hide();
        }

        /// <summary> 버리기 버튼 처리. 인벤토리에서 아이템 제거. </summary>
        private void OnDrop()
        {
            if (_currentItem == null) return;
            var inventory = ServiceLocator.Get<IInventoryService>();
            inventory.RemoveItem(_currentItem);
            OnItemAction?.Invoke();
            Hide();
        }

        // 버튼 표시 여부 제어 헬퍼
        private void SetButtonVisible(Button btn, bool visible)
        {
            if (btn != null)
                btn.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }

        // 등급별 색상 반환
        private Color GetGradeColor(ItemGrade grade) => grade switch
        {
            ItemGrade.Common    => new Color(0.7f, 0.7f, 0.7f),
            ItemGrade.Uncommon  => new Color(0.2f, 0.8f, 0.2f),
            ItemGrade.Rare      => new Color(0.3f, 0.5f, 1f),
            ItemGrade.Epic      => new Color(0.7f, 0.3f, 0.9f),
            ItemGrade.Legendary => new Color(1f, 0.6f, 0f),
            _                   => Color.white,
        };

        // 등급 한글 이름 반환
        private string GetGradeName(ItemGrade grade) => grade switch
        {
            ItemGrade.Common    => "일반",
            ItemGrade.Uncommon  => "고급",
            ItemGrade.Rare      => "희귀",
            ItemGrade.Epic      => "영웅",
            ItemGrade.Legendary => "전설",
            _                   => "",
        };

        // 아이템 타입/슬롯 한글 이름 반환
        private string GetTypeName(ItemType type, EquipSlot slot) => type switch
        {
            ItemType.Equipment => slot switch
            {
                EquipSlot.Weapon    => "무기",
                EquipSlot.Helmet    => "투구",
                EquipSlot.Chest     => "상의",
                EquipSlot.Pants     => "하의",
                EquipSlot.Gloves    => "장갑",
                EquipSlot.Boots     => "신발",
                EquipSlot.Accessory => "악세서리",
                _                   => "장비"
            },
            ItemType.Consumable => "소비",
            ItemType.Quest      => "퀘스트",
            ItemType.Material   => "재료",
            _                   => "",
        };
    }
}
