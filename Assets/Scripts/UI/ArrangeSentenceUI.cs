using GamifiedQuiz.Quiz.Question;
using GamifiedQuiz.Sound;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GamifiedQuiz.UI
{
    public class ArrangeSentenceUI : MonoBehaviour
    {
        public enum CardState
        {
            Question,
            Activity
        }

        [Header("Views")]
        [SerializeField] private GameObject questionView;
        [SerializeField] private GameObject activityView;

        [Header("UI")]
        [SerializeField] private TMP_Text headerText;
        [SerializeField] private TMP_Text questionText;
        [SerializeField] private TMP_Text instructionText;

        [Header("Option Buttons")]
        [SerializeField] private Button[] optionButtons;

        [Header("Buttons")]
        [SerializeField] private Button switchCardButton;
        [SerializeField] private Button checkButton;
        [SerializeField] private Button returnButton;

        public CardState CurrentState { get; private set; }

        private void Awake()
        {
            switchCardButton.onClick.AddListener(OnSwitchCardPressed);
            checkButton.onClick.AddListener(OnCheckPressed);
            returnButton.onClick.AddListener(ReturnToHome);
        }

        private void OnEnable()
        {
            ShowQuestionView();
        }

        /// <summary>
        /// Displays the current question.
        /// </summary>
        public void Initialize(int questionNumber, int totalQuestions, QuestionModel question)
        {
            headerText.text = $"Question {questionNumber}/{totalQuestions}";
            questionText.text = question.question;
            instructionText.text = question.instruction;

            PopulateOptions(question.options);

            ShowQuestionView();
        }

        private void PopulateOptions(string[] options)
        {
            // Hide all buttons
            for (int i = 0; i < optionButtons.Length; i++)
            {
                optionButtons[i].gameObject.SetActive(false);

                optionButtons[i].onClick.RemoveAllListeners();
            }

            // Show only required buttons
            for (int i = 0; i < options.Length && i < optionButtons.Length; i++)
            {
                Button button = optionButtons[i];

                button.gameObject.SetActive(true);

                TMP_Text buttonText = button.GetComponentInChildren<TMP_Text>();
                buttonText.text = options[i];

                int index = i;

                button.onClick.AddListener(() =>
                {
                    OnOptionSelected(index);
                });
            }
        }

        private void OnOptionSelected(int index)
        {
            Debug.Log($"Selected Option : {index}");

            // TODO
            // Move button from WordBankContainer to AnswerContainer.
        }

        public void ShowQuestionView()
        {
            CurrentState = CardState.Question;

            questionView.SetActive(true);
            activityView.SetActive(false);
        }

        public void ShowActivityView()
        {
            CurrentState = CardState.Activity;

            questionView.SetActive(false);
            activityView.SetActive(true);
        }

        private void OnSwitchCardPressed()
        {
            if (CurrentState == CardState.Question)
            {
                ShowActivityView();
            }
            else
            {
                ShowQuestionView();
            }
        }

        private void OnCheckPressed()
        {
            Debug.Log("Correct Answer!");

            StartCoroutine(LoadNextQuestionRoutine());
        }

        private IEnumerator LoadNextQuestionRoutine()
        {
            // TODO
            // Validate answer
            // Play SFX
            // Show correct animation

            yield return new WaitForSeconds(2f);

            Debug.Log("Load Next Question");

            // TODO
            // ArrangeQuestionManager.Instance.LoadNextQuestion();

            ShowQuestionView();
        }

        private void ReturnToHome()
        {
            SoundService.Instance.PlaySoundEffects(SoundType.UI_BUTTON_CLICK);

            UIService.Instance.SwitchPanel(UIPanel.Quiz, UIPanel.Home);
        }
    }
}