using GamifiedQuiz.Quiz;
using GamifiedQuiz.Quiz.Question;
using GamifiedQuiz.Rewards.Chests;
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

        private void Start()
        {
            quizService = new QuizService();

            questionDatabase = quizService.LoadQuestions();

            currentQuestionIndex = 0;

            ShowQuestion(currentQuestionIndex);

            for (int i = 0; i < optionToggles.Length; i++)
            {
                int index = i;
                optionToggles[i].onValueChanged.AddListener((isOn) =>
                {
                    if (isOn)
                    {
                        selectedAnswerIndex = index;
                        nextButton.interactable = true;
                    }
                    else
                    {
                        bool anySelected = false;

                        foreach (Toggle toggle in optionToggles)
                        {
                            if (toggle.isOn)
                            {
                                anySelected = true;
                                break;
                            }
                        }

                        if (!anySelected)
                        {
                            selectedAnswerIndex = -1;
                            nextButton.interactable = false;
                        }
                    }
                });
            }

            nextButton.onClick.AddListener(NextQuestion);
        }

        private void ShowQuestion(int index)
        {
            QuestionModel question = questionDatabase.questions[index];

            questionText.text = question.question;

            progressText.text = $"Questions ({index + 1}/{questionDatabase.questions.Count})";

            for (int i = 0; i < optionTexts.Length; i++)
            {
                optionTexts[i].text = question.options[i];
            }

            nextButton.interactable = false;

            selectedAnswerIndex = -1;
            nextButton.interactable = false;

            toggleGroup.SetAllTogglesOff();

            foreach (Toggle toggle in optionToggles)
            {
                toggle.SetIsOnWithoutNotify(false);
            }
        }

        private void NextQuestion()
        {
            CheckAnswer();

            currentQuestionIndex++;

            if (currentQuestionIndex >= questionDatabase.questions.Count)
            {
                FinishQuiz();
                return;
            }

            ShowQuestion(currentQuestionIndex);
        }

        private void CheckAnswer()
        {
            QuestionModel question = questionDatabase.questions[currentQuestionIndex];

            if (selectedAnswerIndex == question.correctAnswer)
            {
                score++;
            }
        }

        private void FinishQuiz()
        {
            Debug.Log($"Quiz Completed. Score: {score}");

            PlayerPrefs.SetInt("Score", score);
            PlayerPrefs.Save();

            ChestType chestType = GetChestType();
            Debug.Log(chestDatabase);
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
            float percentage = (float)score / questionDatabase.questions.Count * 100f;

            if (percentage < 50f)
                return ChestType.Bronze;

            if (percentage <= 80f)
                return ChestType.Silver;

            return ChestType.Gold;
        }
    }
}