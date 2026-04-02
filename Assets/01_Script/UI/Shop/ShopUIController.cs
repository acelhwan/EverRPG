using UnityEngine;
using UnityEngine.UIElements;
using EverRPG.Core;
using EverRPG.Data;
using EverRPG.Services;

namespace EverRPG.UI.Shop
{
    /// <summary>
    /// 상점 UI 컨트롤러.
    /// 구매/판매 탭 전환, 아이템 목록 동적 생성, 거래 처리를 담당.
    /// ShopManager(비즈니스 로직)와 IInventoryService(인벤토리)를 활용.
    /// </summary>
    public class ShopUIController : MonoBehaviour
    {
        // UI Toolkit 문서 참조 — Inspector에서 UIDocument 컴포넌트를 할당
        [SerializeField] private UIDocument _document;

        [Header("Shop Inventory")]
        /// <summary> 이 상점에서 판매하는 아이템 목록 (Inspector에서 ItemData SO 배열 설정) </summary>
        [SerializeField] private ItemData[] _shopItems;

        // === UI 요소 참조 (OnEnable에서 쿼리) ===
        private VisualElement _root;        // 상점 루트 패널
        private ScrollView _shopList;       // 아이템 목록 스크롤뷰
        private Label _detailName;          // 상세: 아이템 이름
        private Label _detailDesc;          // 상세: 아이템 설명
        private Label _detailPrice;         // 상세: 가격/판매가
        private Label _detailStats;         // 상세: 스탯 수치
        private Label _epleDisplay;         // 에플 보유량 표시
        private Button _confirmBtn;         // 구매/판매 확인 버튼

        // === 상태 변수 ===
        /// <summary> true: 구매 모드, false: 판매 모드 </summary>
        private bool _isBuyMode = true;
        /// <summary> 현재 선택된 구매 대상 ItemData </summary>
        private ItemData _selectedItem;
        /// <summary> 현재 선택된 판매 대상 ItemInstance </summary>
        private ItemInstance _selectedSellItem;
        /// <summary> 거래 처리 담당 매니저 </summary>
        private ShopManager _shopManager;

        private void OnEnable()
        {
            // UI Toolkit 루트에서 상점 패널 쿼리
            _root = _document.rootVisualElement.Q("shop-root");

            // 각 UI 요소 쿼리 및 참조 저장
            _shopList    = _root.Q<ScrollView>("shop-list");
            _detailName  = _root.Q<Label>("detail-name");
            _detailDesc  = _root.Q<Label>("detail-desc");
            _detailPrice = _root.Q<Label>("detail-price");
            _detailStats = _root.Q<Label>("detail-stats");
            _epleDisplay = _root.Q<Label>("eple-display");
            _confirmBtn  = _root.Q<Button>("btn-confirm");

            // 구매 탭 버튼 이벤트 등록
            var tabBuy = _root.Q<Button>("tab-buy");
            var tabSell = _root.Q<Button>("tab-sell");
            if (tabBuy  != null) tabBuy.clicked  += () => SetMode(true);   // 구매 모드 전환
            if (tabSell != null) tabSell.clicked += () => SetMode(false);  // 판매 모드 전환

            // 확인 버튼 이벤트 등록
            if (_confirmBtn != null) _confirmBtn.clicked += OnConfirm;

            // 닫기 버튼 이벤트 등록
            var btnClose = _root.Q<Button>("btn-close");
            if (btnClose != null) btnClose.clicked += Hide;

            // 씬에서 ShopManager 탐색 (없으면 거래 처리 불가)
            _shopManager = FindObjectOfType<ShopManager>();

            // 초기 상태: 숨김
            Hide();
        }

        /// <summary>
        /// 상점 UI를 표시. NPC 인터랙션 또는 단축키에서 호출.
        /// 구매 모드로 초기화 후 에플 보유량 갱신.
        /// </summary>
        public void Show()
        {
            _root.style.display = DisplayStyle.Flex;
            // 열릴 때 항상 구매 탭으로 초기화
            SetMode(true);
            RefreshEple();
        }

        /// <summary>
        /// 상점 UI를 숨김. 닫기 버튼 또는 ESC 키에서 호출.
        /// </summary>
        public void Hide()
        {
            _root.style.display = DisplayStyle.None;
        }

        /// <summary>
        /// 구매/판매 모드 전환. 선택 초기화 후 목록 갱신.
        /// </summary>
        /// <param name="buyMode">true: 구매, false: 판매</param>
        private void SetMode(bool buyMode)
        {
            _isBuyMode = buyMode;
            // 이전 선택 초기화
            _selectedItem     = null;
            _selectedSellItem = null;
            ClearDetail();
            RefreshList();
            RefreshEple();

            // 확인 버튼 텍스트를 현재 모드에 맞게 변경
            if (_confirmBtn != null)
                _confirmBtn.text = buyMode ? "구매" : "판매";
        }

        /// <summary>
        /// 현재 모드에 따라 아이템 목록을 갱신.
        /// 구매 모드: _shopItems 배열 기반, 판매 모드: 플레이어 인벤토리 기반.
        /// </summary>
        private void RefreshList()
        {
            // 기존 목록 항목 전체 제거
            _shopList.Clear();

            if (_isBuyMode)
            {
                // === 구매 모드: 상점 재고(ItemData 배열) 표시 ===
                if (_shopItems == null) return;
                foreach (var item in _shopItems)
                {
                    // 이름과 구매 가격을 표시하는 항목 생성
                    var entry = CreateShopEntry(item.displayName, $"{item.buyPrice} 에플", item);
                    _shopList.Add(entry);
                }
            }
            else
            {
                // === 판매 모드: 플레이어 인벤토리 아이템 표시 ===
                var inventory = ServiceLocator.Get<IInventoryService>();
                var items = inventory.GetAllItems();
                foreach (var item in items)
                {
                    // 퀘스트 아이템은 판매 불가 — 목록에서 제외
                    if (item.Data.itemType == ItemType.Quest) continue;
                    var entry = CreateSellEntry(item);
                    _shopList.Add(entry);
                }
            }
        }

        /// <summary>
        /// 구매용 아이템 목록 항목 VisualElement 생성.
        /// 아이콘 + 이름 + 구매 가격 레이아웃.
        /// </summary>
        /// <param name="name">표시할 아이템 이름</param>
        /// <param name="price">표시할 가격 문자열</param>
        /// <param name="data">선택 시 참조할 ItemData</param>
        private VisualElement CreateShopEntry(string name, string price, ItemData data)
        {
            // 항목 컨테이너
            var entry = new VisualElement();
            entry.AddToClassList("shop-item");

            // 아이콘 영역
            var icon = new VisualElement();
            icon.AddToClassList("shop-item-icon");
            if (data.icon != null)
                icon.style.backgroundImage = new StyleBackground(data.icon);
            entry.Add(icon);

            // 이름 + 가격 정보 영역
            var info = new VisualElement();
            info.AddToClassList("shop-item-info");

            var nameLabel = new Label(name);
            nameLabel.AddToClassList("shop-item-name");
            info.Add(nameLabel);

            var priceLabel = new Label(price);
            priceLabel.AddToClassList("shop-item-price");
            info.Add(priceLabel);

            entry.Add(info);

            // 클릭 시 구매 대상으로 선택
            entry.RegisterCallback<ClickEvent>(e => SelectBuyItem(data));
            return entry;
        }

        /// <summary>
        /// 판매용 아이템 목록 항목 VisualElement 생성.
        /// 스택 가능 아이템은 수량 표시 (예: 물약 x5).
        /// </summary>
        /// <param name="item">플레이어 인벤토리의 ItemInstance</param>
        private VisualElement CreateSellEntry(ItemInstance item)
        {
            // 스택 가능 아이템은 수량 함께 표시
            string name  = item.Data.stackable ? $"{item.Data.displayName} x{item.Amount}" : item.Data.displayName;
            string price = $"{item.Data.sellPrice} 에플";

            // 항목 컨테이너
            var entry = new VisualElement();
            entry.AddToClassList("shop-item");

            // 아이콘 영역
            var icon = new VisualElement();
            icon.AddToClassList("shop-item-icon");
            if (item.Data.icon != null)
                icon.style.backgroundImage = new StyleBackground(item.Data.icon);
            entry.Add(icon);

            // 이름 + 판매가 정보 영역
            var info = new VisualElement();
            info.AddToClassList("shop-item-info");

            var nameLabel = new Label(name);
            nameLabel.AddToClassList("shop-item-name");
            info.Add(nameLabel);

            var priceLabel = new Label(price);
            priceLabel.AddToClassList("shop-item-price");
            info.Add(priceLabel);

            entry.Add(info);

            // 클릭 시 판매 대상으로 선택
            entry.RegisterCallback<ClickEvent>(e => SelectSellItem(item));
            return entry;
        }

        /// <summary>
        /// 구매할 아이템 선택 → 상세 패널에 정보 표시.
        /// 장비 아이템은 스탯, 소비 아이템은 회복량 표시.
        /// </summary>
        /// <param name="data">선택된 ItemData</param>
        private void SelectBuyItem(ItemData data)
        {
            _selectedItem     = data;
            _selectedSellItem = null;  // 판매 선택 초기화

            // 상세 패널 갱신
            _detailName.text  = data.displayName;
            _detailDesc.text  = data.description;
            _detailPrice.text = $"가격: {data.buyPrice} 에플";

            // 아이템 타입별 스탯 정보 포맷
            string stats = "";
            if (data.itemType == ItemType.Equipment)
                stats = $"ATK+{data.bonusAtk}  DEF+{data.bonusDef}  HP+{data.bonusHp}  MP+{data.bonusMp}";
            else if (data.itemType == ItemType.Consumable)
                stats = $"HP회복: {data.healHp}  MP회복: {data.healMp}";
            _detailStats.text = stats;
        }

        /// <summary>
        /// 판매할 아이템 선택 → 상세 패널에 정보 표시.
        /// 장비 아이템은 랜덤 보너스 포함한 총 스탯 표시.
        /// </summary>
        /// <param name="item">선택된 ItemInstance</param>
        private void SelectSellItem(ItemInstance item)
        {
            _selectedSellItem = item;
            _selectedItem     = null;  // 구매 선택 초기화

            // 상세 패널 갱신
            _detailName.text  = item.Data.displayName;
            _detailDesc.text  = item.Data.description;
            _detailPrice.text = $"판매가: {item.Data.sellPrice} 에플";

            // 장비 아이템은 실제 보유한 인스턴스의 총 스탯 표시 (랜덤 보너스 포함)
            string stats = "";
            if (item.Data.itemType == ItemType.Equipment)
                stats = $"ATK+{item.TotalAtk}  DEF+{item.TotalDef}  HP+{item.TotalHp}  MP+{item.TotalMp}";
            _detailStats.text = stats;
        }

        /// <summary>
        /// 구매/판매 확인 버튼 처리.
        /// ShopManager를 통해 실제 거래를 수행하고 UI를 갱신.
        /// </summary>
        private void OnConfirm()
        {
            // ShopManager 없으면 거래 불가
            if (_shopManager == null) return;

            if (_isBuyMode && _selectedItem != null)
            {
                // === 구매 처리 ===
                bool success = _shopManager.BuyItem(_selectedItem);
                if (!success)
                    // 에플 부족 또는 인벤토리 가득 참 — 실패 로그 (추후 UI 피드백으로 교체 가능)
                    Debug.Log("[Shop] 구매 실패 — 에플 부족 또는 인벤토리 가득 참");
            }
            else if (!_isBuyMode && _selectedSellItem != null)
            {
                // === 판매 처리 ===
                bool success = _shopManager.SellItem(_selectedSellItem);
                if (success)
                {
                    // 판매 성공 시 선택 초기화
                    _selectedSellItem = null;
                    ClearDetail();
                }
            }

            // 거래 후 목록과 에플 보유량 갱신
            RefreshList();
            RefreshEple();
        }

        /// <summary>
        /// 상세 패널 내용을 초기 상태로 초기화.
        /// 탭 전환 또는 판매 완료 후 호출.
        /// </summary>
        private void ClearDetail()
        {
            _detailName.text  = "";
            _detailDesc.text  = "아이템을 선택하세요";
            _detailPrice.text = "";
            _detailStats.text = "";
        }

        /// <summary>
        /// 에플 보유량 레이블 갱신.
        /// 거래 완료 후 또는 상점 열릴 때 호출.
        /// </summary>
        private void RefreshEple()
        {
            var inventory = ServiceLocator.Get<IInventoryService>();
            _epleDisplay.text = $"에플: {inventory.Eple}";
        }
    }
}
