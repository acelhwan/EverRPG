using UnityEngine;

namespace AcelRPG.Data
{
    /// <summary> 맵 데이터 SO. 씬 이름, 스폰 위치, 연결된 맵 정보를 정의. </summary>
    [CreateAssetMenu(menuName = "AcelRPG/Data/Map")]
    public class MapData : ScriptableObject
    {
        [Header("Basic Info")]
        /// <summary> 맵 고유 ID </summary>
        public string mapId;
        /// <summary> 맵 표시 이름 </summary>
        public string displayName;
        /// <summary> Unity 씬 이름 (SceneManager.LoadScene에 사용) </summary>
        public string sceneName;

        [Header("Spawn")]
        /// <summary> 기본 스폰 위치 </summary>
        public Vector3 defaultSpawnPosition;

        [Header("Connections")]
        /// <summary> 이 맵에서 이동 가능한 다른 맵 목록 </summary>
        public MapConnection[] connectedMaps;
    }

    /// <summary> 맵 연결 정보. 포탈 위치와 목적지 맵. </summary>
    [System.Serializable]
    public class MapConnection
    {
        /// <summary> 목적지 맵 </summary>
        public MapData targetMap;
        /// <summary> 이 맵에서의 포탈 위치 </summary>
        public Vector3 portalPosition;
        /// <summary> 목적지 맵에서의 도착 위치 </summary>
        public Vector3 arrivalPosition;
    }
}
