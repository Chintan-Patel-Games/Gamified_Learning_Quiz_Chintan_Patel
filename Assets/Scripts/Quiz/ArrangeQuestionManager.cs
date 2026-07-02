using GamifiedQuiz.Quiz.Question;

namespace GamifiedQuiz.Quiz
{
    public class ArrangeQuestionManager
    {
        private readonly QuizService quizService = new QuizService();

        private QuestionDatabase database;
        private int currentQuestionIndex;

        public void LoadQuestions()
        {
            database = quizService.LoadQuestions("Data/ArrangeSentenceQuestions");
            currentQuestionIndex = 0;
        }

        public QuestionModel GetCurrentQuestion()
        {
            if (database == null || database.questions.Count == 0)
                return null;

            return database.questions[currentQuestionIndex];
        }

        public int CurrentQuestionNumber => currentQuestionIndex + 1;

        public int TotalQuestions => database.questions.Count;

        public bool HasNextQuestion()
        {
            return currentQuestionIndex < database.questions.Count - 1;
        }

        public void NextQuestion()
        {
            if (HasNextQuestion())
                currentQuestionIndex++;
        }

        public void Restart()
        {
            currentQuestionIndex = 0;
        }
    }
}