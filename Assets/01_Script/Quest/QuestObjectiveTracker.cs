using UnityEngine;
using AcelRPG.Monster;

namespace AcelRPG.Quest
{
    public class QuestObjectiveTracker : MonoBehaviour
    {
        [SerializeField] private QuestManager _questManager;

        public void OnMonsterKilled(MonsterFSMController monster)
        {
            _questManager.ReportKill(monster.Data.monsterId);
        }

        public void OnItemCollected(string itemId)
        {
            _questManager.ReportCollect(itemId);
        }

        public void OnActionPerformed(string actionId)
        {
            _questManager.ReportAction(actionId);
        }
    }
}
