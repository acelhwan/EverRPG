using UnityEngine;
using System.Collections.Generic;

namespace EverRPG.Data
{
    /// <summary>
    /// 아이템 데이터베이스. 모든 ItemData SO를 ID로 조회할 수 있는 레지스트리.
    /// Resources/Items 폴더에서 자동 로드하거나 수동 등록 가능.
    /// </summary>
    [CreateAssetMenu(menuName = "EverRPG/Data/Item Database")]
    public class ItemDatabase : ScriptableObject
    {
        [Header("All Items")]
        /// <summary> 게임 내 모든 아이템 목록. Inspector에서 등록. </summary>
        [SerializeField] private ItemData[] _allItems;

        /// <summary> itemId → ItemData 매핑 캐시 </summary>
        private Dictionary<string, ItemData> _lookup;

        /// <summary> ID로 아이템 데이터 조회. 없으면 null. </summary>
        public ItemData GetById(string itemId)
        {
            BuildLookup();
            return _lookup.TryGetValue(itemId, out var item) ? item : null;
        }

        /// <summary> 전체 아이템 목록 반환. </summary>
        public ItemData[] GetAll()
        {
            return _allItems;
        }

        /// <summary> 딕셔너리 캐시 빌드. 최초 1회만 실행. </summary>
        private void BuildLookup()
        {
            if (_lookup != null) return;
            _lookup = new Dictionary<string, ItemData>();
            if (_allItems == null) return;
            foreach (var item in _allItems)
            {
                if (item != null && !string.IsNullOrEmpty(item.itemId))
                    _lookup[item.itemId] = item;
            }
        }

        /// <summary> 에디터에서 아이템 변경 시 캐시 초기화. </summary>
        private void OnValidate()
        {
            _lookup = null;
        }
    }
}
