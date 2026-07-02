using GamifiedQuiz.Quiz;
using GamifiedQuiz.Quiz.Question;
using GamifiedQuiz.Sound;
using GamifiedQuiz.UI.ArrangeSentence.View;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace GamifiedQuiz.UI.ArrangeSentenceUI
{
    public class ArrangeSentenceUI : MonoBehaviour
    {
        public enum CardState
        {
            Question,
            Activity
        }

        [Header("Views")]
        [SerializeField] private QuestionViewUI questionViewUI;
        [SerializeField] private ActivityViewUI activityViewUI;

        [Header("Buttons")]
        [SerializeField] private Button switchCardButton;
        [SerializeField] private Button checkButton;
        [SerializeField] private Button returnButton;

        private ArrangeQuestionManager questionManager;
        private QuestionModel currentQuestion;

        public CardState CurrentState { get; private set; }

        private void Awake()
        {
            switchCardButton.onClick.AddListener(OnSwitchCardPressed);
            checkButton.onClick.AddListener(OnCheckPressed);
            returnButton.onClick.AddListener(ReturnToHome);

            questionManager = new ArrangeQuestionManager();
            questionManager.LoadQuestions();
        }

        private void OnEnable()
        {
            LoadCurrentQuestion();
        }

        private void LoadCurrentQuestion()
        {
            currentQuestion = questionManager.GetCurrentQuestion();

            if (currentQuestion == null)
            {
                Debug.LogError("No question found.");
                return;
            }

            questionViewUI.Initialize(
                questionManager.CurrentQuestionNumber,
                questionManager.TotalQuestions,
                currentQuestion);

            activityViewUI.Initialize(currentQuestion);

            ShowQuestionView();
        }

        public void ShowQuestionView()
        {
            CurrentState = CardState.Question;

            questionViewUI.Show();
            activityViewUI.Hide();
        }

        public void ShowActivityView()
        {
            CurrentState = CardState.Activity;

            questionViewUI.Hide();
            activityViewUI.Show();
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
            bool isCorrect = activityViewUI.CheckAnswer(currentQuestion.correctOrder);

            if (isCorrect)
            {
                Debug.Log("Correct!");
                StartCoroutine(LoadNextQuestionRoutine());
            }
            else
            {
                Debug.Log("Wrong!");
            }
        }

        private IEnumerator LoadNextQuestionRoutine()
        {
            // TODO
            // Validate answer
            // Play SFX
            // Show correct/wrong animation

            yield return new WaitForSeconds(2f);

            if (questionManager.HasNextQuestion())
            {
                questionManager.NextQuestion();
                LoadCurrentQuestion();
            }
            else
            {
                Debug.Log("Quiz Completed!");
            }
        }

        private void ReturnToHome()
        {
            SoundService.Instance.PlaySoundEffects(SoundType.UI_BUTTON_CLICK);

            UIService.Instance.SwitchPanel(UIPanel.Quiz, UIPanel.Home);
        }
    }
}