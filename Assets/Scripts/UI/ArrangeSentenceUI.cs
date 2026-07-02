using GamifiedQuiz.Quiz;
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

        [Header("Option Rows")]
        [SerializeField] private Transform row1;
        [SerializeField] private Transform row2;
        [SerializeField] private float horizontalPadding = 40f;
        [SerializeField] private float buttonHeight = 70f;

        [Header("Buttons")]
        [SerializeField] private Button wordButtonPrefab;
        [SerializeField] private Button switchCardButton;
        [SerializeField] private Button checkButton;
        [SerializeField] private Button returnButton;

        private ArrangeQuestionManager questionManager;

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
            QuestionModel question = questionManager.GetCurrentQuestion();

            if (question == null)
            {
                Debug.LogError("No question found.");
                return;
            }

            headerText.text = $"Question {questionManager.CurrentQuestionNumber}/{questionManager.TotalQuestions}";
            questionText.text = question.question;
            instructionText.text = question.instruction;

            PopulateOptions(question.options);

            ShowQuestionView();
        }

        private void PopulateOptions(string[] options)
        {
            ClearRows();

            int firstRowCount = Mathf.CeilToInt(options.Length / 2f);

            for (int i = 0; i < options.Length; i++)
            {
                Transform parent = i < firstRowCount ? row1 : row2;

                Button button = Instantiate(wordButtonPrefab, parent);

                TMP_Text text = button.GetComponentInChildren<TMP_Text>();
                text.text = options[i];

                // Force TMP to calculate preferred size
                text.ForceMeshUpdate();

                RectTransform rect = button.GetComponent<RectTransform>();

                Vector2 size = text.GetPreferredValues(options[i]);

                rect.SetSizeWithCurrentAnchors(
                    RectTransform.Axis.Horizontal,
                    size.x + horizontalPadding);

                rect.SetSizeWithCurrentAnchors(
                    RectTransform.Axis.Vertical,
                    buttonHeight);

                int index = i;
                button.onClick.AddListener(() => OnOptionSelected(index));
            }
        }

        private void ClearRows()
        {
            foreach (Transform child in row1)
                Destroy(child.gameObject);

            foreach (Transform child in row2)
                Destroy(child.gameObject);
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