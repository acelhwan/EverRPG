using UnityEngine;

namespace EverRPG.Core
{
    /// <summary>
    /// VFX 매니저. 이펙트 프리팹을 스폰하고 자동 파괴를 관리.
    /// 스킬 이펙트, 레벨업 이펙트, 아이템 획득 이펙트 등에 사용.
    /// DontDestroyOnLoad로 씬 전환에도 유지.
    /// </summary>
    public class VFXManager : MonoBehaviour
    {
        // 싱글톤 인스턴스
        public static VFXManager Instance { get; private set; }

        [Header("Level Up")]
        /// <summary> 레벨업 이펙트 프리팹 — 캐릭터 주변에 부착 </summary>
        [SerializeField] private GameObject _levelUpEffectPrefab;

        [Header("Item Pickup")]
        /// <summary> 아이템 획득 이펙트 프리팹 — 아이템 드롭 위치에 스폰 </summary>
        [SerializeField] private GameObject _itemPickupEffectPrefab;

        [Header("Hit")]
        /// <summary> 타격 이펙트 프리팹 — 피격 위치에 스폰 </summary>
        [SerializeField] private GameObject _hitEffectPrefab;

        private void Awake()
        {
            // 싱글톤 — 중복 인스턴스 제거
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            // 씬 전환 시에도 파괴되지 않도록 설정
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// 지정 위치에 이펙트 프리팹을 스폰하고 duration 초 후 자동 파괴.
        /// 범용 이펙트 스폰 메서드.
        /// </summary>
        /// <param name="prefab">스폰할 이펙트 프리팹</param>
        /// <param name="position">월드 좌표</param>
        /// <param name="duration">자동 파괴까지 대기 시간 (초)</param>
        /// <returns>생성된 이펙트 GameObject (null이면 스폰 실패)</returns>
        public GameObject SpawnEffect(GameObject prefab, Vector3 position, float duration = 2f)
        {
            if (prefab == null) return null;
            // Quaternion.identity: 회전 없이 스폰
            var effect = Instantiate(prefab, position, Quaternion.identity);
            // duration 초 후 자동 파괴하여 씬에 오브젝트가 쌓이는 것을 방지
            Destroy(effect, duration);
            return effect;
        }

        /// <summary>
        /// 대상 Transform에 부착되는 이펙트 스폰. 대상이 이동해도 함께 이동.
        /// 레벨업, 버프 이펙트 등 캐릭터에 붙어야 하는 경우 사용.
        /// </summary>
        /// <param name="prefab">스폰할 이펙트 프리팹</param>
        /// <param name="target">부착할 대상 Transform</param>
        /// <param name="duration">자동 파괴까지 대기 시간 (초)</param>
        /// <returns>생성된 이펙트 GameObject (null이면 스폰 실패)</returns>
        public GameObject SpawnEffectOnTarget(GameObject prefab, Transform target, float duration = 2f)
        {
            if (prefab == null || target == null) return null;
            // target을 부모로 지정하여 대상 이동 시 함께 이동
            var effect = Instantiate(prefab, target.position, Quaternion.identity, target);
            Destroy(effect, duration);
            return effect;
        }

        /// <summary>
        /// 레벨업 이펙트 재생. 캐릭터에 부착.
        /// CharacterLevelSystem에서 레벨업 시 호출.
        /// </summary>
        /// <param name="target">레벨업한 캐릭터의 Transform</param>
        public void PlayLevelUpEffect(Transform target)
        {
            // 3초 동안 표시 (레벨업 연출이 길기 때문에 여유 있게 설정)
            SpawnEffectOnTarget(_levelUpEffectPrefab, target, 3f);
        }

        /// <summary>
        /// 아이템 획득 이펙트 재생. 드롭된 아이템 위치에 스폰.
        /// ItemPickup 컴포넌트에서 획득 처리 후 호출.
        /// </summary>
        /// <param name="position">아이템이 있던 월드 좌표</param>
        public void PlayItemPickupEffect(Vector3 position)
        {
            // 1초 후 자동 파괴 (빠른 피드백)
            SpawnEffect(_itemPickupEffectPrefab, position, 1f);
        }

        /// <summary>
        /// 타격 이펙트 재생. 몬스터 또는 플레이어가 피격될 때 호출.
        /// </summary>
        /// <param name="position">피격 발생 월드 좌표</param>
        public void PlayHitEffect(Vector3 position)
        {
            // 0.5초 후 자동 파괴 (짧은 타격 연출)
            SpawnEffect(_hitEffectPrefab, position, 0.5f);
        }

        /// <summary>
        /// 스킬 이펙트 재생. SkillData의 effectPrefab을 사용.
        /// SkillSystem에서 스킬 발동 시 호출.
        /// </summary>
        /// <param name="effectPrefab">SkillData.effectPrefab</param>
        /// <param name="position">스킬 발동 또는 착탄 위치</param>
        /// <param name="duration">이펙트 유지 시간 (초)</param>
        public void PlaySkillEffect(GameObject effectPrefab, Vector3 position, float duration = 2f)
        {
            SpawnEffect(effectPrefab, position, duration);
        }
    }
}
