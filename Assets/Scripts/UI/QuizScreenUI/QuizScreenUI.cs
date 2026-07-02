using DG.Tweening;
using GamifiedQuiz.Quiz;
using GamifiedQuiz.Quiz.Question;
using GamifiedQuiz.UI.Results.view;
using GamifiedQuiz.Rewards.Chests;
using GamifiedQuiz.Sound;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GamifiedQuiz.UI.Quiz.view
{
    public class QuizScreenUI : MonoBehaviour
    {
        [Header("Question")]
        [SerializeField] private TMP_Text questionText;
        [SerializeField] private TMP_Text progressText;

        [Header("Options")]
        [SerializeField] private ToggleGroup toggleGroup;
        [SerializeField] private Toggle[] optionToggles;
        [SerializeField] private TMP_Text[] optionTexts;

        [Header("Navigation")]
        [SerializeField] private Button nextButton;
        [SerializeField] private Button returnButton;

        [Header("Panels")]
        [SerializeField] private CanvasGroup quizCanvasGroup;
        [SerializeField] private ResultScreenUI resultsPanel;

        [Header("Text Colors")]
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color correctColor = Color.green;
        [SerializeField] private Color wrongColor = Color.red;

        [SerializeField] private ChestDatabaseSO chestDatabase;

        private QuestionDatabase questionDatabase;
        private QuizService quizService;

        private int currentQuestionIndex;
        private int selectedAnswerIndex = -1;
        private int score;

        private bool hasAnswered;

        private void Start()
        {
            quizService = new QuizService();
            questionDatabase = quizService.LoadQuestions("Data/Questions");

            currentQuestionIndex = 0;

            for (int i = 0; i < optionToggles.Length; i++)
            {
                int index = i;

                optionToggles[i].onValueChanged.AddListener((isOn) =>
                {
                    if (!isOn || hasAnswered)
                        return;

                    hasAnswered = true;
                    selectedAnswerIndex = index;

                    foreach (Toggle toggle in optionToggles)
                    {
                        toggle.interactable = false;
                    }

                    CheckAnswer();
                    ShowAnswerFeedback();

                    nextButton.interactable = true;

                    nextButton.transform.localScale = Vector3.zero;
                    nextButton.transform
                        .DOScale(1f, 0.25f)
                        .SetEase(Ease.OutBack);
                });
            }

            nextButton.onClick.AddListener(NextQuestion);
            returnButton.onClick.AddListener(ReturnToHome);

            ShowQuestion(currentQuestionIndex);
        }

        private void ShowQuestion(int index)
        {
            QuestionModel question = questionDatabase.questions[index];

            questionText.text = question.question;
            progressText.text = $"Questions ({index + 1}/{questionDatabase.questions.Count})";

            questionText.transform.localScale = Vector3.zero;
            questionText.transform
                .DOScale(1f, 0.3f)
                .SetEase(Ease.OutBack);

            for (int i = 0; i < optionTexts.Length; i++)
            {
                optionTexts[i].text = question.options[i];
                optionTexts[i].color = normalColor;

                optionToggles[i].transform.localScale = Vector3.zero;
            }

            for (int i = 0; i < optionToggles.Length; i++)
            {
                optionToggles[i].transform
                    .DOScale(1f, 0.25f)
                    .SetEase(Ease.OutBack)
                    .SetDelay(i * 0.08f);
            }

            hasAnswered = false;
            selectedAnswerIndex = -1;

            nextButton.interactable = false;
            nextButton.transform.localScale = Vector3.one;

            toggleGroup.SetAllTogglesOff();

            foreach (Toggle toggle in optionToggles)
            {
                toggle.SetIsOnWithoutNotify(false);
                toggle.interactable = true;
            }
        }

        private void ShowAnswerFeedback()
        {
            QuestionModel question = questionDatabase.questions[currentQuestionIndex];

            optionTexts[question.correctAnswer].color = correctColor;

            optionToggles[question.correctAnswer]
                .transform
                .DOPunchScale(Vector3.one * 0.2f, 0.4f);

            if (selectedAnswerIndex != question.correctAnswer)
            {
                optionTexts[selectedAnswerIndex].color = wrongColor;

                optionToggles[selectedAnswerIndex]
                    .transform
                    .DOShakePosition(0.3f, 10f, 20);
            }
        }

        private void CheckAnswer()
        {
            QuestionModel question = questionDatabase.questions[currentQuestionIndex];

            if (selectedAnswerIndex == question.correctAnswer)
            {
                score++;
                SoundService.Instance.PlaySoundEffects(SoundType.CORRECT_CHOICE);
            }
            else
            {
                SoundService.Instance.PlaySoundEffects(SoundType.INCORRECT_CHOICE);
            }
        }

        private void NextQuestion()
        {
            SoundService.Instance.PlaySoundEffects(SoundType.UI_BUTTON_CLICK);

            nextButton.transform
                .DOPunchScale(Vector3.one * 0.1f, 0.2f);

            currentQuestionIndex++;

            if (currentQuestionIndex >= questionDatabase.questions.Count)
            {
                FinishQuiz();
                return;
            }

            Sequence sequence = DOTween.Sequence();

            sequence.Append(
                questionText.transform
                    .DOScale(0f, 0.15f));

            foreach (Toggle toggle in optionToggles)
            {
                sequence.Join(
                    toggle.transform
                        .DOScale(0f, 0.15f));
            }

            sequence.OnComplete(() =>
            {
                ShowQuestion(currentQuestionIndex);
            });
        }

        private void FinishQuiz()
        {
            PlayerPrefs.SetInt("Score", score);
            PlayerPrefs.Save();

            SoundService.Instance.PlaySoundEffects(SoundType.QUIZ_COMPLETE);

            ChestType chestType = GetChestType();
            ChestSO earnedChest = chestDatabase.GetChest(chestType);

            int totalQuestions = questionDatabase.questions.Count;

            resultsPanel.Initialize(
                score,
                score,
                totalQuestions - score,
                totalQuestions,
                earnedChest);

            quizCanvasGroup
                .DOFade(0f, 0.5f)
                .OnComplete(() =>
                {
                    UIService.Instance.SwitchPanel(UIPanel.Quiz, UIPanel.Results);
                });
        }

        public void RestartQuiz()
        {
            score = 0;
            currentQuestionIndex = 0;
            selectedAnswerIndex = -1;
            hasAnswered = false;

            quizCanvasGroup.alpha = 1f;

            ShowQuestion(currentQuestionIndex);
        }

        private void ReturnToHome()
        {
            SoundService.Instance.PlaySoundEffects(SoundType.UI_BUTTON_CLICK);

            UIService.Instance.SwitchPanel(UIPanel.Quiz, UIPanel.Home);
        }

        private ChestType GetChestType()
        {
            float percentage = (float)score / questionDatabase.questions.Count * 100f;

            if (percentage < 50f)
                return ChestType.Bronze;

            if (percentage <= 80f)
                return ChestType.Silver;

            return ChestType.Gold;
        }
    }
}