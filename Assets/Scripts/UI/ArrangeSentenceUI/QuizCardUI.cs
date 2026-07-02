using System;
using DG.Tweening;
using UnityEngine;

namespace GamifiedQuiz.UI.ArrangeSentence.View
{
    public class QuizCardUI : MonoBehaviour
    {
        [Header("Animation")]
        [SerializeField] private float flipDuration = 0.2f;
        [SerializeField] private float punchScale = 0.08f;
        [SerializeField] private float punchDuration = 0.2f;

        private RectTransform rectTransform;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
        }

        public void PlayFlip(Action onHalfFlip)
        {
            Sequence sequence = DOTween.Sequence();

            sequence.Append(
                rectTransform.DOScaleX(0f, flipDuration));

            sequence.AppendCallback(() =>
            {
                onHalfFlip?.Invoke();
            });

            sequence.Append(
                rectTransform.DOScaleX(1f, flipDuration));

            sequence.Append(
                rectTransform.DOPunchScale(
                    Vector3.one * punchScale,
                    punchDuration));

            sequence.Play();
        }

        public void ResetCard()
        {
            rectTransform.localScale = Vector3.one;
        }
    }
}