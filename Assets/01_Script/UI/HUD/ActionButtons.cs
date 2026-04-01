using UnityEngine.UIElements;

namespace EverRPG.UI.HUD
{
    /// <summary> 액션 버튼 매니저. HUD 우측의 ATK/스킬/점프/포션 버튼 클릭을 이벤트로 전달. </summary>
    public class ActionButtons
    {
        public System.Action OnAttack;
        public System.Action OnJump;
        public System.Action<int> OnSkillUsed;
        public System.Action OnPotionUsed;

        public ActionButtons(VisualElement root)
        {
            var btnAttack = root.Q<Button>("btn-attack");
            var btnJump = root.Q<Button>("btn-jump");
            var btnSkill0 = root.Q<Button>("btn-skill-0");
            var btnSkill1 = root.Q<Button>("btn-skill-1");
            var btnSkill2 = root.Q<Button>("btn-skill-2");
            var btnSkill3 = root.Q<Button>("btn-skill-3");
            var btnPotion = root.Q<Button>("btn-potion");

            if (btnAttack != null) btnAttack.clicked += () => OnAttack?.Invoke();
            if (btnJump != null) btnJump.clicked += () => OnJump?.Invoke();
            if (btnSkill0 != null) btnSkill0.clicked += () => OnSkillUsed?.Invoke(0);
            if (btnSkill1 != null) btnSkill1.clicked += () => OnSkillUsed?.Invoke(1);
            if (btnSkill2 != null) btnSkill2.clicked += () => OnSkillUsed?.Invoke(2);
            if (btnSkill3 != null) btnSkill3.clicked += () => OnSkillUsed?.Invoke(3);
            if (btnPotion != null) btnPotion.clicked += () => OnPotionUsed?.Invoke();
        }
    }
}
