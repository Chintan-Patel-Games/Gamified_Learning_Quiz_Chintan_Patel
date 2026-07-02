using GamifiedQuiz.Quiz.Question;
using TMPro;
using UnityEngine;

namespace GamifiedQuiz.UI.ArrangeSentence.View
{
    public class QuestionViewUI : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private TMP_Text headerText;
        [SerializeField] private TMP_Text questionText;

        public void Initialize(int questionNumber, int totalQuestions, QuestionModel question)
        {
            headerText.text = $"Question {questionNumber}/{totalQuestions}";
            questionText.text = question.question;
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