using GamifiedQuiz.Quiz.Question;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace GamifiedQuiz.UI.ArrangeSentence.View
{
    public class ActivityViewUI : MonoBehaviour
    {
        [Header("Instruction")]
        [SerializeField] private TMP_Text instructionText;

        [Header("Containers")]
        [SerializeField] private AnswerAreaUI answerAreaUI;
        [SerializeField] private WordBankUI wordBankUI;

        [Header("Prefab")]
        [SerializeField] private WordButtonUI wordButtonPrefab;

        [Header("Panel")]
        [SerializeField] private RectTransform animationLayer;

        public event Action<int> OnAnswerCountChanged;

        private readonly List<WordButtonUI> spawnedButtons = new();

        public IReadOnlyList<WordButtonUI> WordButtons => spawnedButtons;

        public void Initialize(QuestionModel question)
        {
            instructionText.text = question.instruction;

            ClearButtons();

            for (int i = 0; i < question.options.Length; i++)
            {
                WordButtonUI button = Instantiate(wordButtonPrefab);

                button.Initialize(question.options[i], i);

                button.SetValidationState(WordButtonUI.ValidationState.Default);

                button.OnClicked += OnWordClicked;

                spawnedButtons.Add(button);

                wordBankUI.InsertButton(button);
            }

            NotifyAnswerCountChanged();
        }

        private void ClearButtons()
        {
            foreach (WordButtonUI button in spawnedButtons)
            {
                if (button == null)
                    continue;

                button.OnClicked -= OnWordClicked;

                Destroy(button.gameObject);
            }

            spawnedButtons.Clear();

            wordBankUI.Clear();
            answerAreaUI.Clear();
        }

        private void OnWordClicked(WordButtonUI button)
        {
            answerAreaUI.ResetValidation();

            if (button.CurrentState == WordButtonUI.WordButtonState.WordBank)
            {
                wordBankUI.RemoveButton(button);
                answerAreaUI.InsertButton(button);
            }
            else
            {
                answerAreaUI.RemoveButton(button);
                wordBankUI.InsertButton(button);
            }

            NotifyAnswerCountChanged();
        }

        private void NotifyAnswerCountChanged()
        {
            OnAnswerCountChanged?.Invoke(answerAreaUI.Buttons.Count);
        }

        public bool CheckAnswer(int[] correctOrder)
        {
            return answerAreaUI.ValidateAnswer(correctOrder);
        }

        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}