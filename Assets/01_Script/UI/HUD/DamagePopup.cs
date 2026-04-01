using UnityEngine;

namespace EverRPG.UI.HUD
{
    /// <summary>
    /// 데미지 팝업. 공격 시 대상 머리 위에 숫자를 표시하고 페이드아웃.
    /// 월드 스페이스에서 생성되며 빌보드로 카메라를 향함.
    /// </summary>
    public class DamagePopup : MonoBehaviour
    {
        [Header("Settings")]
        /// <summary> 위로 떠오르는 속도 </summary>
        [SerializeField] private float _floatSpeed = 1.5f;
        /// <summary> 표시 지속 시간 </summary>
        [SerializeField] private float _duration = 0.8f;
        /// <summary> 크리티컬/일반 구분 색상 </summary>
        [SerializeField] private Color _normalColor = Color.white;
        [SerializeField] private Color _criticalColor = new Color(1f, 0.3f, 0.3f);

        private TextMesh _textMesh;
        private float _timer;
        private Color _startColor;
        private Vector3 _startScale;

        private void Awake()
        {
            _textMesh = GetComponent<TextMesh>();
            if (_textMesh == null)
            {
                _textMesh = gameObject.AddComponent<TextMesh>();
                _textMesh.alignment = TextAlignment.Center;
                _textMesh.anchor = TextAnchor.MiddleCenter;
                _textMesh.fontSize = 36;
                _textMesh.characterSize = 0.1f;
            }
            _startScale = transform.localScale;
        }

        /// <summary> 데미지 팝업 초기화. 숫자와 크리티컬 여부 설정. </summary>
        public void Initialize(int damage, bool isCritical = false)
        {
            _textMesh.text = damage.ToString();
            _startColor = isCritical ? _criticalColor : _normalColor;
            _textMesh.color = _startColor;

            // 크리티컬이면 크게 시작
            if (isCritical)
                transform.localScale = _startScale * 1.5f;

            _timer = 0f;
        }

        /// <summary> 에플(화폐) 획득 팝업용. 초록색 + 표시. </summary>
        public void InitializeEple(int amount)
        {
            _textMesh.text = $"+{amount}";
            _startColor = new Color(0.2f, 0.9f, 0.3f); // 초록
            _textMesh.color = _startColor;
            _timer = 0f;
        }

        private void Update()
        {
            _timer += Time.deltaTime;

            // 위로 떠오름
            transform.position += Vector3.up * _floatSpeed * Time.deltaTime;

            // 페이드아웃
            float alpha = 1f - (_timer / _duration);
            _textMesh.color = new Color(_startColor.r, _startColor.g, _startColor.b, Mathf.Max(0, alpha));

            // 빌보드 — 카메라를 향함
            if (Camera.main != null)
                transform.rotation = Camera.main.transform.rotation;

            // 시간 초과 시 파괴
            if (_timer >= _duration)
                Destroy(gameObject);
        }

        /// <summary> 데미지 팝업을 월드 위치에 생성하는 정적 팩토리 메서드. </summary>
        public static DamagePopup Create(Vector3 worldPosition, int damage, bool isCritical = false)
        {
            // 랜덤 오프셋으로 겹침 방지
            Vector3 offset = new Vector3(
                Random.Range(-0.3f, 0.3f),
                Random.Range(0.5f, 1f),
                Random.Range(-0.3f, 0.3f));

            var obj = new GameObject("DamagePopup");
            obj.transform.position = worldPosition + offset;

            var popup = obj.AddComponent<DamagePopup>();
            popup.Initialize(damage, isCritical);
            return popup;
        }

        /// <summary> 에플 획득 팝업을 월드 위치에 생성. </summary>
        public static DamagePopup CreateEple(Vector3 worldPosition, int amount)
        {
            Vector3 offset = new Vector3(0f, 1.2f, 0f);
            var obj = new GameObject("EplePopup");
            obj.transform.position = worldPosition + offset;

            var popup = obj.AddComponent<DamagePopup>();
            popup.InitializeEple(amount);
            return popup;
        }
    }
}
