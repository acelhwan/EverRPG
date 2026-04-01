using NUnit.Framework;
using UnityEngine;
using EverRPG.Data;
using EverRPG.Services;

namespace EverRPG.Tests.Services
{
    public class QuestStateServiceTests
    {
        private LocalQuestStateService _service;
        private QuestData _killQuest;

        [SetUp]
        public void SetUp()
        {
            _service = new LocalQuestStateService();

            _killQuest = ScriptableObject.CreateInstance<QuestData>();
            _killQuest.questId = "quest_001";
            _killQuest.questType = QuestType.Main;
            _killQuest.objectives = new[]
            {
                new QuestObjective
                {
                    type = ObjectiveType.Kill,
                    targetId = "mob_slime",
                    requiredAmount = 3
                }
            };
        }

        [Test]
        public void AcceptQuest_Sets_InProgress()
        {
            _service.AcceptQuest(_killQuest);
            var progress = _service.GetProgress(_killQuest);
            Assert.AreEqual(QuestStatus.InProgress, progress.Status);
            Assert.AreEqual(0, progress.ObjectiveProgress[0]);
        }

        [Test]
        public void UpdateObjective_Increments_Progress()
        {
            _service.AcceptQuest(_killQuest);
            _service.UpdateObjective(ObjectiveType.Kill, "mob_slime");
            var progress = _service.GetProgress(_killQuest);
            Assert.AreEqual(1, progress.ObjectiveProgress[0]);
        }

        [Test]
        public void UpdateObjective_AllComplete_Sets_Completable()
        {
            _service.AcceptQuest(_killQuest);
            _service.UpdateObjective(ObjectiveType.Kill, "mob_slime", 3);
            var progress = _service.GetProgress(_killQuest);
            Assert.AreEqual(QuestStatus.Completable, progress.Status);
        }

        [Test]
        public void CompleteQuest_Sets_Completed()
        {
            _service.AcceptQuest(_killQuest);
            _service.UpdateObjective(ObjectiveType.Kill, "mob_slime", 3);
            bool result = _service.CompleteQuest(_killQuest);
            Assert.IsTrue(result);
            Assert.IsTrue(_service.IsCompleted(_killQuest));
        }

        [Test]
        public void CompleteQuest_NotCompletable_ReturnsFalse()
        {
            _service.AcceptQuest(_killQuest);
            bool result = _service.CompleteQuest(_killQuest);
            Assert.IsFalse(result);
        }
    }
}
