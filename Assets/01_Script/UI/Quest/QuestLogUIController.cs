using UnityEngine;
using UnityEngine.UIElements;
using EverRPG.Core;
using EverRPG.Services;

namespace EverRPG.UI.Quest
{
    /// <summary> 퀘스트 로그 UI 컨트롤러. 진행 중인 퀘스트 목록과 목표 진행도를 표시. </summary>
    public class QuestLogUIController : MonoBehaviour
    {
        [SerializeField] private UIDocument _document;

        private VisualElement _root;
        private ScrollView _questList;

        private void OnEnable()
        {
            _root = _document.rootVisualElement.Q("questlog-root");
            _questList = _root.Q<ScrollView>("quest-list");
            _root.Q<Button>("btn-close").clicked += Hide;
        }

        public void Show()
        {
            _root.style.display = DisplayStyle.Flex;
            RefreshList();
        }

        public void Hide()
        {
            _root.style.display = DisplayStyle.None;
        }

        private void RefreshList()
        {
            _questList.Clear();
            var questState = ServiceLocator.Get<IQuestStateService>();
            var activeQuests = questState.GetActiveQuests();

            foreach (var progress in activeQuests)
            {
                var entry = new VisualElement();
                entry.AddToClassList("quest-entry");

                var nameLabel = new Label(progress.Quest.questName);
                nameLabel.AddToClassList("quest-entry-name");
                entry.Add(nameLabel);

                var descLabel = new Label(progress.Quest.description);
                descLabel.AddToClassList("quest-entry-desc");
                entry.Add(descLabel);

                for (int i = 0; i < progress.Quest.objectives.Length; i++)
                {
                    var obj = progress.Quest.objectives[i];
                    var progressLabel = new Label(
                        $"{obj.description} ({progress.ObjectiveProgress[i]}/{obj.requiredAmount})");
                    progressLabel.AddToClassList("quest-entry-progress");
                    entry.Add(progressLabel);
                }

                _questList.Add(entry);
            }
        }
    }
}
