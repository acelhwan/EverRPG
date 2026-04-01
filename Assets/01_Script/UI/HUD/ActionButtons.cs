using UnityEngine.UIElements;

namespace AcelRPG.UI.HUD
{
    public class ActionButtons
    {
        public System.Action OnAttack;
        public System.Action OnJump;
        public System.Action<int> OnSkillUsed;
        public System.Action OnPotionUsed;

        public ActionButtons(VisualElement root)
        {
            root.Q<Button>("btn-attack").clicked += () => OnAttack?.Invoke();
            root.Q<Button>("btn-jump").clicked += () => OnJump?.Invoke();
            root.Q<Button>("btn-skill-0").clicked += () => OnSkillUsed?.Invoke(0);
            root.Q<Button>("btn-skill-1").clicked += () => OnSkillUsed?.Invoke(1);
            root.Q<Button>("btn-skill-2").clicked += () => OnSkillUsed?.Invoke(2);
            root.Q<Button>("btn-skill-3").clicked += () => OnSkillUsed?.Invoke(3);
            root.Q<Button>("btn-potion").clicked += () => OnPotionUsed?.Invoke();
        }
    }
}
