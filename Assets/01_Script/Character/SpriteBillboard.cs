using UnityEngine;

namespace EverRPG.Character
{
    /// <summary>
    /// 스프라이트 빌보드. 2D 스프라이트가 항상 카메라를 향하도록 회전시킨다.
    /// 캐릭터, 몬스터, NPC, 아이템 등 모든 2D 오브젝트에 부착.
    /// </summary>
    public class SpriteBillboard : MonoBehaviour
    {
        /// <summary> 빌보드 모드 </summary>
        public enum BillboardMode
        {
            LookAtCamera,       // 카메라를 정면으로 바라봄 (완전 빌보드)
            MatchCameraRotation  // 카메라 회전값을 그대로 복사 (더 안정적)
        }

        [Header("Settings")]
        /// <summary> 빌보드 방식 선택 </summary>
        [SerializeField] private BillboardMode _mode = BillboardMode.MatchCameraRotation;
        /// <summary> Y축만 회전할지 여부. true면 기울어지지 않음. </summary>
        [SerializeField] private bool _yAxisOnly = false;

        private Camera _mainCamera;

        private void Start()
        {
            _mainCamera = Camera.main;
        }

        private void LateUpdate()
        {
            if (_mainCamera == null) return;

            if (_mode == BillboardMode.MatchCameraRotation)
            {
                // 카메라 회전값을 그대로 복사 — 모든 스프라이트가 동일한 각도
                if (_yAxisOnly)
                {
                    Vector3 euler = _mainCamera.transform.eulerAngles;
                    transform.rotation = Quaternion.Euler(0f, euler.y, 0f);
                }
                else
                {
                    transform.rotation = _mainCamera.transform.rotation;
                }
            }
            else
            {
                // 카메라를 바라봄
                if (_yAxisOnly)
                {
                    Vector3 lookDir = _mainCamera.transform.position - transform.position;
                    lookDir.y = 0f;
                    if (lookDir != Vector3.zero)
                        transform.rotation = Quaternion.LookRotation(-lookDir);
                }
                else
                {
                    transform.LookAt(
                        transform.position + _mainCamera.transform.forward);
                }
            }
        }
    }
}
