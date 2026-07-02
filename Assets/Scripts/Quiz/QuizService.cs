using GamifiedQuiz.Quiz.Question;
using UnityEngine;

namespace GamifiedQuiz.Quiz
{
    public class QuizService
    {
        public QuestionDatabase LoadQuestions(string resourcePath)
        {
            TextAsset jsonFile = Resources.Load<TextAsset>(resourcePath);

            if (jsonFile == null)
            {
                Debug.LogError($"JSON file not found at Resources/{resourcePath}");
                return null;
            }

            return JsonUtility.FromJson<QuestionDatabase>(jsonFile.text);
        }
    }
}