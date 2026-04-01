using UnityEngine;
using EverRPG.Monster;

namespace EverRPG.Quest
{
    /// <summary> 퀘스트 목표 추적 브릿지. 전투/아이템 이벤트를 감지하여 QuestManager에 보고. </summary>
    public class QuestObjectiveTracker : MonoBehaviour
    {
        [SerializeField] private QuestManager _questManager;

        /// <summary> 몬스터 사망 시 호출. MonsterSpawner 또는 전투 시스템에서 연결. </summary>
        public void OnMonsterKilled(MonsterFSMController monster)
        {
            _questManager.ReportKill(monster.Data.monsterId);
        }

        /// <summary> 아이템 획득 시 호출. ItemPickup에서 연결. </summary>
        public void OnItemCollected(string itemId)
        {
            _questManager.ReportCollect(itemId);
        }

        /// <summary> 액션 수행 시 호출. NPC 대화, 위치 도달 등. </summary>
        public void OnActionPerformed(string actionId)
        {
            _questManager.ReportAction(actionId);
        }
    }
}
