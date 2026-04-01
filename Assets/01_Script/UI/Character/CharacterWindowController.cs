using UnityEngine;
using UnityEngine.UIElements;
using EverRPG.Core;
using EverRPG.Character;
using EverRPG.Services;

namespace EverRPG.UI.Character
{
    /// <summary> 캐릭터 창 UI 컨트롤러. 스탯, 레벨, 경험치, 에플 보유량을 표시. </summary>
    public class CharacterWindowController : MonoBehaviour
    {
        [SerializeField] private UIDocument _document;

        private VisualElement _root;

        private void OnEnable()
        {
            _root = _document.rootVisualElement.Q("character-root");
            _root.Q<Button>("btn-close").clicked += Hide;
            Hide();
        }

        /// <summary> 캐릭터 창 표시. 최신 스탯으로 갱신. </summary>
        public void Show(CharacterStats stats, string charName, string className, int currentExp, int requiredExp)
        {
            _root.Q<Label>("char-name").text = charName;
            _root.Q<Label>("char-class").text = className;
            _root.Q<Label>("char-level").text = $"Lv.{stats.Level}";

            float expPercent = requiredExp > 0 ? (float)currentExp / requiredExp : 0f;
            _root.Q("exp-fill").style.width = new Length(expPercent * 100, LengthUnit.Percent);
            _root.Q<Label>("exp-text").text = $"EXP {currentExp}/{requiredExp}";

            _root.Q<Label>("stat-hp").text = $"HP: {stats.CurrentHp}/{stats.MaxHp}";
            _root.Q<Label>("stat-mp").text = $"MP: {stats.CurrentMp}/{stats.MaxMp}";
            _root.Q<Label>("stat-atk").text = $"ATK: {stats.Atk}";
            _root.Q<Label>("stat-def").text = $"DEF: {stats.Def}";

            var inventory = ServiceLocator.Get<IInventoryService>();
            _root.Q<Label>("stat-eple").text = $"에플: {inventory.Eple}";

            _root.style.display = DisplayStyle.Flex;
        }

        /// <summary> 캐릭터 창 숨김. </summary>
        public void Hide()
        {
            _root.style.display = DisplayStyle.None;
        }
    }
}
