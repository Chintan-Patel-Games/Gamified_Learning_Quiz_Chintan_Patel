using GamifiedQuiz.Quiz;
using GamifiedQuiz.Quiz.Question;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GamifiedQuiz.UI
{
    public class QuizScreenView : MonoBehaviour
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
            QuestionData question = questionDatabase.questions[index];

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

        private void SelectAnswer(int index)
        {
            Debug.Log($"SelectAnswer called: {index}");

            selectedAnswerIndex = index;

            nextButton.interactable = true;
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
            QuestionData question = questionDatabase.questions[currentQuestionIndex];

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

            // Later:
            // UIManager.Instance.ShowResultScreen();
        }
    }
}