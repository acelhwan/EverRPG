using UnityEngine;
using UnityEngine.UIElements;
using AcelRPG.Character;
using AcelRPG.Data;

namespace AcelRPG.UI.Skill
{
    /// <summary> 스킬 관리 UI 컨트롤러. 보유 스킬 목록 표시 + 4슬롯 장착 관리. </summary>
    public class SkillManageUIController : MonoBehaviour
    {
        [SerializeField] private UIDocument _document;

        private VisualElement _root;
        private ScrollView _skillList;
        private SkillSlotManager _skillSlots;
        private ClassData _classData;

        private void OnEnable()
        {
            _root = _document.rootVisualElement.Q("skill-root");
            _skillList = _root.Q<ScrollView>("skill-list");
            _root.Q<Button>("btn-close").clicked += Hide;
            Hide();
        }

        /// <summary> 스킬 관리 UI 초기화. </summary>
        public void Initialize(SkillSlotManager skillSlots, ClassData classData)
        {
            _skillSlots = skillSlots;
            _classData = classData;
        }

        /// <summary> 스킬 관리 화면 표시. </summary>
        public void Show()
        {
            RefreshSlots();
            RefreshSkillList();
            _root.style.display = DisplayStyle.Flex;
        }

        /// <summary> 스킬 관리 화면 숨김. </summary>
        public void Hide()
        {
            _root.style.display = DisplayStyle.None;
        }

        private void RefreshSlots()
        {
            for (int i = 0; i < SkillSlotManager.MaxSlots; i++)
            {
                var slotElement = _root.Q($"slot-{i}");
                slotElement.Clear();
                var skill = _skillSlots.GetSkill(i);
                if (skill != null)
                {
                    slotElement.AddToClassList("filled");
                    var label = new Label(skill.displayName);
                    label.style.fontSize = 9;
                    label.style.color = Color.white;
                    label.style.unityTextAlign = TextAnchor.MiddleCenter;
                    slotElement.Add(label);
                }
                else
                {
                    slotElement.RemoveFromClassList("filled");
                    var label = new Label("비어있음");
                    label.style.fontSize = 8;
                    label.style.color = new Color(0.5f, 0.5f, 0.5f);
                    label.style.unityTextAlign = TextAnchor.MiddleCenter;
                    slotElement.Add(label);
                }
            }
        }

        private void RefreshSkillList()
        {
            _skillList.Clear();
            if (_classData?.availableSkills == null) return;

            foreach (var skill in _classData.availableSkills)
            {
                var entry = new VisualElement();
                entry.AddToClassList("skill-entry");

                var icon = new VisualElement();
                icon.AddToClassList("skill-icon");
                if (skill.icon != null)
                    icon.style.backgroundImage = new StyleBackground(skill.icon);
                entry.Add(icon);

                var info = new VisualElement();
                info.AddToClassList("skill-info");

                var nameLabel = new Label(skill.displayName);
                nameLabel.AddToClassList("skill-name");
                info.Add(nameLabel);

                var descLabel = new Label(skill.description);
                descLabel.AddToClassList("skill-desc");
                info.Add(descLabel);

                var statsLabel = new Label($"MP: {skill.mpCost} | CD: {skill.cooldown}s | DMG: x{skill.damageMultiplier}");
                statsLabel.AddToClassList("skill-stats");
                info.Add(statsLabel);

                entry.Add(info);
                _skillList.Add(entry);
            }
        }
    }
}
