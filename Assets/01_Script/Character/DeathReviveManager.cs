using UnityEngine;
using EverRPG.Core;

namespace EverRPG.Character
{
    /// <summary>
    /// 플레이어 사망/부활 매니저. HP 0 시 사망 처리, 부활 지점으로 이동, 스탯 복구.
    /// </summary>
    public class DeathReviveManager : MonoBehaviour
    {
        [Header("References")]
        /// <summary> 플레이어 DamageReceiver 참조 </summary>
        [SerializeField] private DamageReceiver _playerDamageReceiver;
        /// <summary> 플레이어 컨트롤러 참조 </summary>
        [SerializeField] private PlayerController _playerController;

        [Header("Revive Settings")]
        /// <summary> 사망 후 부활까지 대기 시간 (초) </summary>
        [SerializeField] private float _reviveDelay = 3f;
        /// <summary> 부활 시 HP 회복 비율 (0~1) </summary>
        [SerializeField] private float _reviveHpPercent = 0.3f;
        /// <summary> 부활 시 MP 회복 비율 (0~1) </summary>
        [SerializeField] private float _reviveMpPercent = 0.3f;

        /// <summary> 현재 사망 상태인지 </summary>
        public bool IsDead { get; private set; }

        /// <summary> 사망 시 호출 이벤트 </summary>
        public System.Action OnPlayerDeath;
        /// <summary> 부활 시 호출 이벤트 </summary>
        public System.Action OnPlayerRevive;

        private Vector3 _revivePosition;
        private CharacterStats _stats;

        private void Start()
        {
            // DamageReceiver의 OnDeath에 구독
            if (_playerDamageReceiver != null)
                _playerDamageReceiver.OnDeath += HandleDeath;
        }

        /// <summary> 부활 지점 설정. 맵 로드 시 또는 체크포인트 통과 시 호출. </summary>
        public void SetRevivePosition(Vector3 position)
        {
            _revivePosition = position;
        }

        /// <summary> CharacterStats 연결. GameManager에서 호출. </summary>
        public void Initialize(CharacterStats stats)
        {
            _stats = stats;
            // 현재 위치를 기본 부활 지점으로
            _revivePosition = transform.position;
        }

        /// <summary> 사망 처리. 이동 불가 + 부활 타이머 시작. </summary>
        private void HandleDeath()
        {
            if (IsDead) return;
            IsDead = true;

            // 이동 불가
            if (_playerController != null)
                _playerController.enabled = false;

            OnPlayerDeath?.Invoke();

            // 부활 타이머
            StartCoroutine(ReviveAfterDelay());
        }

        private System.Collections.IEnumerator ReviveAfterDelay()
        {
            yield return new WaitForSeconds(_reviveDelay);
            Revive();
        }

        /// <summary> 부활 실행. HP/MP 부분 회복 + 부활 지점 이동 + 이동 가능. </summary>
        private void Revive()
        {
            IsDead = false;

            if (_stats != null)
            {
                // HP/MP 부분 회복
                int reviveHp = Mathf.RoundToInt(_stats.MaxHp * _reviveHpPercent);
                int reviveMp = Mathf.RoundToInt(_stats.MaxMp * _reviveMpPercent);
                _stats.Heal(reviveHp);
                _stats.RestoreMp(reviveMp);
            }

            // 부활 지점으로 이동
            transform.position = _revivePosition;

            // 이동 가능
            if (_playerController != null)
                _playerController.enabled = true;

            OnPlayerRevive?.Invoke();
        }

        private void OnDestroy()
        {
            // 구독 해제
            if (_playerDamageReceiver != null)
                _playerDamageReceiver.OnDeath -= HandleDeath;
        }
    }
}
