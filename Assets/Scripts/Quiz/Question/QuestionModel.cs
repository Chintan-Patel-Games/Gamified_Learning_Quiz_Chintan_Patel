using System;

namespace GamifiedQuiz.Quiz.Question
{
    [Serializable]
    public class QuestionModel
    {
        public string activityType;
        public string instruction;

        public string question;
        public string[] options;

        public int correctAnswer;
        public int[] correctOrder;
    }
}