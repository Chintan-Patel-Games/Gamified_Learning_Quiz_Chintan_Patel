using System;

namespace GamifiedQuiz.Quiz.Question
{
    [Serializable]
    public class QuestionData
    {
        public string question;
        public string[] options;
        public int correctAnswer;
    }
}