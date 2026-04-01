using UnityEngine;
using UnityEngine.SceneManagement;
using EverRPG.Data;
using EverRPG.Services;
using EverRPG.Save;

namespace EverRPG.Core
{
    /// <summary> 씬 로더. 맵 간 이동, 로딩 처리, 위치 저장/복원을 담당. </summary>
    public class SceneLoader : MonoBehaviour
    {
        [Header("Maps")]
        /// <summary> 게임 내 모든 맵 데이터 목록 </summary>
        [SerializeField] private MapData[] _allMaps;

        /// <summary> 현재 맵 데이터 </summary>
        public MapData CurrentMap { get; private set; }

        public System.Action OnSceneLoadStart;
        public System.Action OnSceneLoadComplete;

        private Vector3 _pendingSpawnPosition;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        /// <summary> mapId로 MapData를 찾는다. </summary>
        public MapData GetMapById(string mapId)
        {
            foreach (var map in _allMaps)
            {
                if (map.mapId == mapId)
                    return map;
            }
            return null;
        }

        /// <summary> 맵 이동. 현재 위치 저장 → 로딩 → 새 씬 로드 → 스폰 위치 배치. </summary>
        public void LoadMap(MapData targetMap, Vector3 spawnPosition)
        {
            // 현재 위치 저장
            SaveCurrentPosition();

            CurrentMap = targetMap;
            _pendingSpawnPosition = spawnPosition;

            OnSceneLoadStart?.Invoke();

            SceneManager.sceneLoaded += OnSceneLoaded;
            SceneManager.LoadScene(targetMap.sceneName);
        }

        /// <summary> 맵 이동 (MapConnection 기반). 포탈에서 호출. </summary>
        public void LoadMap(MapData targetMap)
        {
            LoadMap(targetMap, targetMap.defaultSpawnPosition);
        }

        /// <summary> 세이브 데이터의 마지막 맵으로 이동. 게임 시작 시 호출. </summary>
        public void LoadFromSave(SaveData saveData)
        {
            var map = GetMapById(saveData.lastMapId);
            if (map == null)
            {
                Debug.LogError($"Map not found: {saveData.lastMapId}");
                return;
            }

            Vector3 pos = new Vector3(
                saveData.position[0],
                saveData.position[1],
                saveData.position[2]
            );

            LoadMap(map, pos);
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;

            // 플레이어를 스폰 위치로 이동
            var player = GameObject.FindWithTag("Player");
            if (player != null)
                player.transform.position = _pendingSpawnPosition;

            OnSceneLoadComplete?.Invoke();
        }

        private void SaveCurrentPosition()
        {
            var saveService = ServiceLocator.Get<ISaveService>();
            var saveData = saveService.Load();
            if (saveData == null) return;

            var player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                saveData.position = new float[]
                {
                    player.transform.position.x,
                    player.transform.position.y,
                    player.transform.position.z
                };
            }

            if (CurrentMap != null)
                saveData.lastMapId = CurrentMap.mapId;

            saveService.Save(saveData);
        }
    }
}
