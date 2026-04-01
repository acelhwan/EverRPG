using UnityEngine;
using EverRPG.Core;
using EverRPG.Data;
using EverRPG.Services;

namespace EverRPG.Quest
{
    /// <summary> NPC 퀘스트 부여자. 보유 퀘스트 중 수락/완료 가능한 퀘스트를 제공. </summary>
    public class NPCQuestGiver : MonoBehaviour
    {
        [SerializeField] private QuestData[] _availableQuests;
        [SerializeField] private string _npcId;
        [SerializeField] private float _interactionRange = 2f;

        private QuestManager _questManager;
        private IQuestStateService _questState;
        private Transform _player;
        private bool _playerInRange;

        public System.Action<NPCQuestGiver, QuestData> OnInteract;

        private void Start()
        {
            _questManager = FindObjectOfType<QuestManager>();
            _questState = ServiceLocator.Get<IQuestStateService>();
        }

        private void Update()
        {
            if (_player == null)
            {
                var playerObj = GameObject.FindWithTag("Player");
                if (playerObj != null) _player = playerObj.transform;
                return;
            }

            float dist = Vector3.Distance(transform.position, _player.position);
            _playerInRange = dist <= _interactionRange;
        }

        /// <summary> 플레이어가 상호작용 범위 내에 있는지 확인. UI에서 상호작용 버튼 표시용. </summary>
        public bool IsPlayerInRange => _playerInRange;

        /// <summary> 상호작용 실행. 퀘스트 완료/수락 대화를 시작한다. </summary>
        public void Interact()
        {
            var quest = GetCurrentQuest();
            if (quest == null) return;

            OnInteract?.Invoke(this, quest);
        }

        /// <summary> 현재 상호작용할 퀘스트 반환. 완료 가능 → 수락 가능 순으로 우선순위. </summary>
        public QuestData GetCurrentQuest()
        {
            foreach (var quest in _availableQuests)
            {
                var progress = _questState.GetProgress(quest);
                if (progress != null && progress.Status == QuestStatus.Completable)
                    return quest;
            }
            foreach (var quest in _availableQuests)
            {
                if (_questState.IsCompleted(quest) && quest.questType != QuestType.Repeat)
                    continue;
                var progress = _questState.GetProgress(quest);
                if (progress == null)
                    return quest;
            }
            return null;
        }

        /// <summary> NPC 머리 위 마커 타입 반환. UI에서 !/?/없음 표시용. </summary>
        public NPCMarkerType GetMarkerType()
        {
            foreach (var quest in _availableQuests)
            {
                var progress = _questState.GetProgress(quest);
                if (progress != null && progress.Status == QuestStatus.Completable)
                    return NPCMarkerType.Complete;
                if (progress == null && !_questState.IsCompleted(quest))
                    return NPCMarkerType.Available;
            }
            return NPCMarkerType.None;
        }
    }

    public enum NPCMarkerType
    {
        None,      // 마커 없음
        Available, // ! 마커 (수락 가능)
        Complete   // ? 마커 (완료 가능)
    }
}
