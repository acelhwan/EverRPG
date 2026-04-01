using UnityEngine;

namespace AcelRPG.Character
{
    public class DamageReceiver : MonoBehaviour
    {
        public CharacterStats Stats { get; private set; }
        public System.Action<int> OnDamageReceived;
        public System.Action OnDeath;

        public void Initialize(CharacterStats stats)
        {
            Stats = stats;
        }

        public void ReceiveDamage(int damage)
        {
            int actualDamage = Mathf.Max(1, damage - Stats.Def);
            Stats.TakeDamage(actualDamage);
            OnDamageReceived?.Invoke(actualDamage);
            if (Stats.IsDead)
                OnDeath?.Invoke();
        }
    }
}
