using UnityEngine.UIElements;
using EverRPG.Character;

namespace EverRPG.UI.HUD
{
    /// <summary> 플레이어 상태바 UI. HP/MP/EXP 바와 레벨 텍스트를 갱신. </summary>
    public class PlayerStatusBar
    {
        private readonly VisualElement _hpFill;
        private readonly VisualElement _mpFill;
        private readonly VisualElement _expFill;
        private readonly Label _hpText;
        private readonly Label _mpText;
        private readonly Label _levelText;

        public PlayerStatusBar(VisualElement root)
        {
            _hpFill = root.Q("hp-fill");
            _mpFill = root.Q("mp-fill");
            _expFill = root.Q("exp-fill");
            _hpText = root.Q<Label>("hp-text");
            _mpText = root.Q<Label>("mp-text");
            _levelText = root.Q<Label>("level-text");
        }

        /// <summary> CharacterStats 기반으로 HP/MP/EXP 바 길이와 텍스트를 업데이트. </summary>
        public void UpdateStats(CharacterStats stats, int currentExp, int requiredExp)
        {
            float hpPercent = (float)stats.CurrentHp / stats.MaxHp;
            float mpPercent = (float)stats.CurrentMp / stats.MaxMp;
            float expPercent = requiredExp > 0 ? (float)currentExp / requiredExp : 0f;

            _hpFill.style.width = new Length(hpPercent * 100, LengthUnit.Percent);
            _mpFill.style.width = new Length(mpPercent * 100, LengthUnit.Percent);
            _expFill.style.width = new Length(expPercent * 100, LengthUnit.Percent);

            _hpText.text = $"HP {stats.CurrentHp}/{stats.MaxHp}";
            _mpText.text = $"MP {stats.CurrentMp}/{stats.MaxMp}";
            _levelText.text = $"Lv.{stats.Level}";
        }
    }
}
