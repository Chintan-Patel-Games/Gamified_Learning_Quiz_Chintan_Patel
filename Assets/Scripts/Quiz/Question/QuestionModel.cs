using System;

namespace GamifiedQuiz.Quiz.Question
{
    [Serializable]
    public class QuestionModel
    {
        public string question;
        public string[] options;
        public int correctAnswer;
    }
}