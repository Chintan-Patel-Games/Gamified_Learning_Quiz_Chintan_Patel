using System.Collections.Generic;
using UnityEngine;
using static GamifiedQuiz.UI.ArrangeSentence.View.WordButtonUI;

namespace GamifiedQuiz.UI.ArrangeSentence.View
{
    public class AnswerAreaUI : MonoBehaviour
    {
        [SerializeField] private Transform answerRow;

        private readonly List<WordButtonUI> buttons = new();

        public IReadOnlyList<WordButtonUI> Buttons => buttons;

        public void InsertButton(WordButtonUI button)
        {
            if (buttons.Contains(button))
                return;

            buttons.Add(button);

            button.MoveToAnswerArea(answerRow);
        }

        public void RemoveButton(WordButtonUI button)
        {
            buttons.Remove(button);
        }

        public void Clear()
        {
            buttons.Clear();
        }

        public string GetSentence()
        {
            return string.Join(" ",
                buttons.ConvertAll(button => button.Word));
        }

        public List<string> GetWords()
        {
            List<string> words = new();

            foreach (WordButtonUI button in buttons)
            {
                words.Add(button.Word);
            }

            return words;
        }

        public bool ValidateAnswer(int[] correctOrder)
        {
            if (buttons.Count != correctOrder.Length)
                return false;

            bool allCorrect = true;

            for (int i = 0; i < buttons.Count; i++)
            {
                WordButtonUI button = buttons[i];

                if (button.OptionIndex == correctOrder[i])
                {
                    button.SetValidationState(ValidationState.Correct);
                }
                else
                {
                    button.SetValidationState(ValidationState.Wrong);
                    allCorrect = false;
                }
            }

            return allCorrect;
        }

        public void ResetValidation()
        {
            foreach (WordButtonUI button in buttons)
            {
                button.SetValidationState(ValidationState.Default);
            }
        }
    }
}