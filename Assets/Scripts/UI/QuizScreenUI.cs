using GamifiedQuiz.Quiz;
using GamifiedQuiz.Quiz.Question;
using GamifiedQuiz.Rewards.Chests;
using GamifiedQuiz.Sound;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GamifiedQuiz.UI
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

        [Header("Panels")]
        [SerializeField] private GameObject quizPanel;
        [SerializeField] private ResultScreenUI resultsPanel;

        [SerializeField] private ChestDatabaseSO chestDatabase;

        private QuestionDatabase questionDatabase;
        private QuizService quizService;

        private int currentQuestionIndex;
        private int selectedAnswerIndex = -1;
        private int score = 0;

        private bool hasAnswered;

        private void Start()
        {
            quizService = new QuizService();
            questionDatabase = quizService.LoadQuestions();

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

                    // Lock all options after first selection
                    foreach (Toggle toggle in optionToggles)
                    {
                        toggle.interactable = false;
                    }

                    CheckAnswer();

                    nextButton.interactable = true;

                    // Optional:
                    // Show correct/wrong visuals here
                    // Play correct/wrong sounds here
                });
            }

            nextButton.onClick.AddListener(NextQuestion);

            ShowQuestion(currentQuestionIndex);
        }

        private void ShowQuestion(int index)
        {
            QuestionModel question = questionDatabase.questions[index];

            questionText.text = question.question;

            progressText.text =
                $"Questions ({index + 1}/{questionDatabase.questions.Count})";

            for (int i = 0; i < optionTexts.Length; i++)
            {
                optionTexts[i].text = question.options[i];
            }

            hasAnswered = false;
            selectedAnswerIndex = -1;

            nextButton.interactable = false;

            toggleGroup.SetAllTogglesOff();

            foreach (Toggle toggle in optionToggles)
            {
                toggle.SetIsOnWithoutNotify(false);
                toggle.interactable = true;
            }
        }

        private void CheckAnswer()
        {
            QuestionModel question =
                questionDatabase.questions[currentQuestionIndex];

            if (selectedAnswerIndex == question.correctAnswer)
            {
                score++;

                // Optional:
                // Play correct answer sound
            }
            else
            {
                // Optional:
                // Play wrong answer sound
            }
        }

        private void NextQuestion()
        {
            SoundService.Instance.PlaySoundEffects(
                SoundType.UI_BUTTON_CLICK);

            currentQuestionIndex++;

            if (currentQuestionIndex >= questionDatabase.questions.Count)
            {
                FinishQuiz();
                return;
            }

            ShowQuestion(currentQuestionIndex);
        }

        private void FinishQuiz()
        {
            Debug.Log($"Quiz Completed. Score: {score}");

            PlayerPrefs.SetInt("Score", score);
            PlayerPrefs.Save();

            ChestType chestType = GetChestType();

            ChestSO earnedChest = chestDatabase.GetChest(chestType);

            resultsPanel.Initialize(
                score,
                score,
                questionDatabase.questions.Count - score,
                earnedChest);

            quizPanel.SetActive(false);
            resultsPanel.gameObject.SetActive(true);
        }

        private ChestType GetChestType()
        {
            float percentage =
                (float)score / questionDatabase.questions.Count * 100f;

            if (percentage < 50f)
                return ChestType.Bronze;

            if (percentage <= 80f)
                return ChestType.Silver;

            return ChestType.Gold;
        }
    }
}