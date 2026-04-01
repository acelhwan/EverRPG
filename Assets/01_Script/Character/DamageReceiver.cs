using UnityEngine;
using EverRPG.UI.HUD;

namespace EverRPG.Character
{
    /// <summary> 데미지 수신 컴포넌트. 캐릭터/몬스터 공용. 방어력 적용 후 스탯에 데미지 전달. </summary>
    public class DamageReceiver : MonoBehaviour
    {
        public CharacterStats Stats { get; private set; }
        public System.Action<int> OnDamageReceived;
        public System.Action OnDeath;

        /// <summary> CharacterStats를 연결한다. 스폰 시 호출 필수. </summary>
        public void Initialize(CharacterStats stats)
        {
            Stats = stats;
        }

        /// <summary> 데미지를 받는다. DEF 차감 후 최소 1 데미지 보장. 사망 시 OnDeath 호출. </summary>
        public void ReceiveDamage(int damage)
        {
            int actualDamage = Mathf.Max(1, damage - Stats.Def);
            Stats.TakeDamage(actualDamage);
            OnDamageReceived?.Invoke(actualDamage);

            // 데미지 팝업 표시
            DamagePopup.Create(transform.position, actualDamage);

            if (Stats.IsDead)
                OnDeath?.Invoke();
        }
    }
}
