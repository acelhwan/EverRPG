using UnityEngine;
using UnityEngine.UIElements;
using AcelRPG.Data;

namespace AcelRPG.UI.Quest
{
    /// <summary> NPC 대화 UI 컨트롤러. 퀘스트 수락/완료 대화 흐름을 관리. </summary>
    public class DialogueUIController : MonoBehaviour
    {
        [SerializeField] private UIDocument _document;

        private VisualElement _root;
        private Label _npcName;
        private Label _dialogueText;
        private Button _btnAccept, _btnDecline, _btnNext, _btnComplete;

        private string[] _currentLines;
        private int _lineIndex;
        private bool _isCompletionDialogue;

        public System.Action OnAccept;
        public System.Action OnDecline;
        public System.Action OnComplete;

        private void OnEnable()
        {
            _root = _document.rootVisualElement.Q("dialogue-root");
            _npcName = _root.Q<Label>("npc-name");
            _dialogueText = _root.Q<Label>("dialogue-text");
            _btnAccept = _root.Q<Button>("btn-accept");
            _btnDecline = _root.Q<Button>("btn-decline");
            _btnNext = _root.Q<Button>("btn-next");
            _btnComplete = _root.Q<Button>("btn-complete");

            _btnAccept.clicked += () => { Hide(); OnAccept?.Invoke(); };
            _btnDecline.clicked += () => { Hide(); OnDecline?.Invoke(); };
            _btnComplete.clicked += () => { Hide(); OnComplete?.Invoke(); };
            _btnNext.clicked += NextLine;

            Hide();
        }

        /// <summary> 퀘스트 수락 대화 표시. 대사 → 수락/거절 버튼 순서. </summary>
        public void ShowOffer(string npcName, QuestDialogue dialogue)
        {
            _npcName.text = npcName;
            _currentLines = dialogue.onOffer;
            _lineIndex = 0;
            _isCompletionDialogue = false;
            ShowCurrentLine();
            SetButtonVisibility(accept: false, decline: false, next: true, complete: false);
            _root.style.display = DisplayStyle.Flex;
        }

        /// <summary> 퀘스트 완료 대화 표시. 대사 → 완료 버튼 순서. </summary>
        public void ShowCompletion(string npcName, QuestDialogue dialogue)
        {
            _npcName.text = npcName;
            _currentLines = dialogue.onComplete;
            _lineIndex = 0;
            _isCompletionDialogue = true;
            ShowCurrentLine();
            SetButtonVisibility(accept: false, decline: false, next: true, complete: false);
            _root.style.display = DisplayStyle.Flex;
        }

        private void NextLine()
        {
            _lineIndex++;
            if (_lineIndex >= _currentLines.Length)
            {
                if (_isCompletionDialogue)
                    SetButtonVisibility(accept: false, decline: false, next: false, complete: true);
                else
                    SetButtonVisibility(accept: true, decline: true, next: false, complete: false);
                return;
            }
            ShowCurrentLine();
        }

        private void ShowCurrentLine()
        {
            _dialogueText.text = _currentLines[_lineIndex];
        }

        private void SetButtonVisibility(bool accept, bool decline, bool next, bool complete)
        {
            _btnAccept.style.display = accept ? DisplayStyle.Flex : DisplayStyle.None;
            _btnDecline.style.display = decline ? DisplayStyle.Flex : DisplayStyle.None;
            _btnNext.style.display = next ? DisplayStyle.Flex : DisplayStyle.None;
            _btnComplete.style.display = complete ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void Hide()
        {
            _root.style.display = DisplayStyle.None;
        }
    }
}
