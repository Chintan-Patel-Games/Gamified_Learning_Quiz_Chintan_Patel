using GamifiedQuiz.Quiz.Question;
using UnityEngine;

namespace GamifiedQuiz.Quiz
{
    public class QuizService
    {
        public QuestionDatabase LoadQuestions()
        {
            TextAsset jsonFile = Resources.Load<TextAsset>("Data/Questions");

            if (jsonFile == null)
            {
                Debug.LogError("Questions.json not found");
                return null;
            }

            return JsonUtility.FromJson<QuestionDatabase>(jsonFile.text);
        }
    }
}