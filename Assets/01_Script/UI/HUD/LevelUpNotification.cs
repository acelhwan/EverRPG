using UnityEngine;
using UnityEngine.UIElements;

namespace EverRPG.UI.HUD
{
    /// <summary>
    /// 레벨업 알림 UI. 레벨업 시 화면 중앙에 "LEVEL UP!" 텍스트를 표시하고 페이드아웃.
    /// UI Toolkit 기반. HUD UIDocument에 동적 추가.
    /// </summary>
    public class LevelUpNotification : MonoBehaviour
    {
        [Header("Settings")]
        /// <summary> 알림 표시 시간 (초) </summary>
        [SerializeField] private float _displayDuration = 2f;
        /// <summary> 페이드아웃 시간 (초) </summary>
        [SerializeField] private float _fadeDuration = 0.5f;

        [Header("References")]
        [SerializeField] private UIDocument _hudDocument;

        private VisualElement _notification;
        private Label _levelText;
        private Label _subText;
        private float _timer;
        private bool _isShowing;

        private void Start()
        {
            // LevelSystem 이벤트 구독
            var gameManager = FindObjectOfType<Core.GameManager>();
            if (gameManager?.LevelSystem != null)
                gameManager.LevelSystem.OnLevelUp += ShowLevelUp;
        }

        /// <summary> 레벨업 알림 표시. </summary>
        public void ShowLevelUp(int newLevel)
        {
            if (_hudDocument == null) return;

            var root = _hudDocument.rootVisualElement;

            // 기존 알림이 남아 있으면 제거
            if (_notification != null)
                root.Remove(_notification);

            // 알림 컨테이너 동적 생성
            _notification = new VisualElement();
            _notification.style.position   = Position.Absolute;
            _notification.style.left       = 0;
            _notification.style.right      = 0;
            _notification.style.top        = new Length(30, LengthUnit.Percent);
            _notification.style.alignItems = Align.Center;

            // "LEVEL UP!" 메인 텍스트
            _levelText = new Label("LEVEL UP!");
            _levelText.style.fontSize                  = 28;
            _levelText.style.color                     = new Color(1f, 0.84f, 0f); // 금색
            _levelText.style.unityFontStyleAndWeight   = FontStyle.Bold;
            _levelText.style.textShadow = new TextShadow
            {
                offset     = new Vector2(2, 2),
                blurRadius = 4,
                color      = new Color(0, 0, 0, 0.5f)
            };
            _notification.Add(_levelText);

            // 레벨 숫자 서브 텍스트
            _subText = new Label($"Lv. {newLevel}");
            _subText.style.fontSize   = 18;
            _subText.style.color      = Color.white;
            _subText.style.marginTop  = 5;
            _notification.Add(_subText);

            root.Add(_notification);

            // 타이머 리셋 및 표시 플래그 설정
            _timer     = 0;
            _isShowing = true;

            // 플레이어 위치에 레벨업 VFX 이펙트 재생
            var player = GameObject.FindWithTag("Player");
            if (player != null)
                Core.VFXManager.Instance?.PlayLevelUpEffect(player.transform);

            Debug.Log($"[LevelUp] Lv.{newLevel} 달성!");
        }

        private void Update()
        {
            if (!_isShowing || _notification == null) return;

            _timer += Time.deltaTime;

            if (_timer > _displayDuration)
            {
                // 페이드아웃 진행
                float fadeProgress = (_timer - _displayDuration) / _fadeDuration;
                float alpha = 1f - Mathf.Clamp01(fadeProgress);
                _notification.style.opacity = alpha;

                // 완전히 사라지면 엘리먼트 제거
                if (fadeProgress >= 1f)
                {
                    var root = _hudDocument.rootVisualElement;
                    root.Remove(_notification);
                    _notification = null;
                    _isShowing    = false;
                }
            }
            else
            {
                // 표시 중 — 사인 곡선으로 살짝 위아래 떠다니는 효과
                float yOffset = Mathf.Sin(_timer * 2f) * 3f;
                _notification.style.top = new Length(30 - yOffset, LengthUnit.Percent);
            }
        }

        private void OnDestroy()
        {
            // 이벤트 구독 해제 (메모리 누수 방지)
            var gameManager = FindObjectOfType<Core.GameManager>();
            if (gameManager?.LevelSystem != null)
                gameManager.LevelSystem.OnLevelUp -= ShowLevelUp;
        }
    }
}
