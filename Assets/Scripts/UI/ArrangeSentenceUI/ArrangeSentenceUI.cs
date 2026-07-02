using DG.Tweening;
using GamifiedQuiz.Quiz;
using GamifiedQuiz.Quiz.Question;
using GamifiedQuiz.Rewards.Chests;
using GamifiedQuiz.Sound;
using GamifiedQuiz.UI.ArrangeSentence.View;
using GamifiedQuiz.UI.Results.view;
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

        [Header("Panels")]
        [SerializeField] private CanvasGroup arrangeSentenceCanvasGroup;
        [SerializeField] private ResultScreenUI resultsPanel;
        [SerializeField] private QuizCardUI quizCard;

        [SerializeField] private ChestDatabaseSO chestDatabase;

        private ArrangeQuestionManager questionManager;
        private QuestionModel currentQuestion;
        private int score;
        private bool hasPenaltyApplied;
        private bool isCheckingAnswer;

        public CardState CurrentState { get; private set; }

        private void Awake()
        {
            switchCardButton.onClick.AddListener(OnSwitchCardPressed);
            checkButton.onClick.AddListener(OnCheckPressed);
            returnButton.onClick.AddListener(ReturnToHome);

            questionManager = new ArrangeQuestionManager();
            questionManager.LoadQuestions();

            activityViewUI.OnAnswerCountChanged += UpdateCheckButton;
        }

        private void OnEnable()
        {
            score = questionManager.TotalQuestions;
            LoadCurrentQuestion();
        }

        private void LoadCurrentQuestion()
        {
            hasPenaltyApplied = false;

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
            SoundService.Instance.PlaySoundEffects(SoundType.UI_BUTTON_CLICK);

            if (CurrentState == CardState.Question)
            {
                quizCard.PlayFlip(() =>
                {
                    ShowActivityView();
                });
            }
            else
            {
                quizCard.PlayFlip(() =>
                {
                    ShowQuestionView();
                });
            }
        }

        private void UpdateCheckButton(int answerCount)
        {
            checkButton.interactable = answerCount > 0;
        }

        private void OnCheckPressed()
        {
            if (isCheckingAnswer)
                return;

            isCheckingAnswer = true;

            bool isCorrect = activityViewUI.CheckAnswer(currentQuestion.correctOrder);

            if (isCorrect)
            {
                SoundService.Instance.PlaySoundEffects(SoundType.CORRECT_CHOICE);

                StartCoroutine(LoadNextQuestionRoutine());
            }
            else
            {
                SoundService.Instance.PlaySoundEffects(SoundType.INCORRECT_CHOICE);

                StartCoroutine(OnWrongAnswer());
            }
        }

        private IEnumerator OnWrongAnswer()
        {
            yield return new WaitForSeconds(2f);

            if (!hasPenaltyApplied)
            {
                score--;
                hasPenaltyApplied = true;
            }

            isCheckingAnswer = false;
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

                isCheckingAnswer = false;
            }
            else
            {
                FinishQuiz();
                Debug.Log("Quiz Completed!");
                SoundService.Instance.PlaySoundEffects(SoundType.QUIZ_COMPLETE);
            }
        }

        private void FinishQuiz()
        {
            PlayerPrefs.SetInt("Score", score);
            PlayerPrefs.Save();

            SoundService.Instance.PlaySoundEffects(SoundType.QUIZ_COMPLETE);

            ChestType chestType = GetChestType();
            ChestSO earnedChest = chestDatabase.GetChest(chestType);

            int totalQuestions = questionManager.TotalQuestions;

            resultsPanel.Initialize(
                score,
                score,
                totalQuestions - score,
                totalQuestions,
                earnedChest);

            arrangeSentenceCanvasGroup
                .DOFade(0f, 0.5f)
                .OnComplete(() =>
                {
                    UIService.Instance.SwitchPanel(UIPanel.ArrangeSentence, UIPanel.Results);
                });
        }

        private void ReturnToHome()
        {
            SoundService.Instance.PlaySoundEffects(SoundType.UI_BUTTON_CLICK);

            UIService.Instance.SwitchPanel(UIPanel.ArrangeSentence, UIPanel.Home);
        }

        private ChestType GetChestType()
        {
            float percentage = (float)score / questionManager.TotalQuestions * 100f;

            if (percentage < 50f)
                return ChestType.Bronze;

            if (percentage <= 80f)
                return ChestType.Silver;

            return ChestType.Gold;
        }

        private void OnDestroy()
        {
            activityViewUI.OnAnswerCountChanged -= UpdateCheckButton;
        }
    }
}