using System.Collections.Generic;
using UnityEngine;

namespace GamifiedQuiz.UI.ArrangeSentence.View
{
    public class WordBankUI : MonoBehaviour
    {
        [Header("Rows")]
        [SerializeField] private Transform row1;
        [SerializeField] private Transform row2;

        private readonly List<WordButtonUI> buttons = new();

        public IReadOnlyList<WordButtonUI> Buttons => buttons;

        public void InsertButton(WordButtonUI button)
        {
            if (buttons.Contains(button))
                return;

            buttons.Add(button);

            button.MoveToWordBank(GetParentForIndex(buttons.Count - 1));

            RefreshLayout();
        }

        public void RemoveButton(WordButtonUI button)
        {
            if (!buttons.Remove(button))
                return;

            RefreshLayout();
        }

        public void Clear()
        {
            buttons.Clear();
        }

        private void RefreshLayout()
        {
            for (int i = 0; i < buttons.Count; i++)
            {
                buttons[i].MoveToWordBank(GetParentForIndex(i));
            }
        }

        private Transform GetParentForIndex(int index)
        {
            int firstRowCount = Mathf.CeilToInt(buttons.Count / 2f);

            return index < firstRowCount ? row1 : row2;
        }
    }
}