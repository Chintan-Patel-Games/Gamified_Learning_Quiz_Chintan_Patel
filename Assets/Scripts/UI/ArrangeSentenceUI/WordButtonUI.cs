using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GamifiedQuiz.UI.ArrangeSentence.View
{
    [RequireComponent(typeof(Button))]
    public class WordButtonUI : MonoBehaviour
    {
        public enum WordButtonState
        {
            WordBank,
            AnswerArea
        }

        [Header("References")]
        [SerializeField] private TMP_Text wordText;
        [SerializeField] private Button button;

        [Header("Settings")]
        [SerializeField] private float horizontalPadding = 40f;
        [SerializeField] private float buttonHeight = 70f;

        public string Word { get; private set; }

        public int OptionIndex { get; private set; }

        public WordButtonState CurrentState { get; private set; }

        public Action<WordButtonUI> OnClicked;

        private RectTransform rectTransform;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();

            if (button == null)
                button = GetComponent<Button>();

            button.onClick.AddListener(HandleClick);
        }

        /// <summary>
        /// Initializes the button.
        /// </summary>
        public void Initialize(string word, int optionIndex)
        {
            Word = word;
            OptionIndex = optionIndex;

            CurrentState = WordButtonState.WordBank;

            wordText.text = word;

            ResizeButton();
        }

        /// <summary>
        /// Resizes the button according to its text.
        /// </summary>
        private void ResizeButton()
        {
            Vector2 preferredSize = wordText.GetPreferredValues(Word);

            rectTransform.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Horizontal,
                preferredSize.x + horizontalPadding);

            rectTransform.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Vertical,
                buttonHeight);
        }

        /// <summary>
        /// Moves the button to word bank.
        /// </summary>
        public void MoveToWordBank(Transform parent)
        {
            transform.SetParent(parent, false);

            CurrentState = WordButtonState.WordBank;
        }

        /// <summary>
        /// Moves the button to answer area.
        /// </summary>
        public void MoveToAnswerArea(Transform parent)
        {
            transform.SetParent(parent, false);

            CurrentState = WordButtonState.AnswerArea;
        }

        /// <summary>
        /// Enable/Disable interaction.
        /// </summary>
        public void SetInteractable(bool interactable)
        {
            button.interactable = interactable;
        }

        /// <summary>
        /// Called when the button is clicked.
        /// </summary>
        private void HandleClick()
        {
            OnClicked?.Invoke(this);
        }

        private void OnDestroy()
        {
            button.onClick.RemoveListener(HandleClick);
        }
    }
}