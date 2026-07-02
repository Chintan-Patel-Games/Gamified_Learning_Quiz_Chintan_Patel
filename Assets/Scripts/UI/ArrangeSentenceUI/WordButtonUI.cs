using DG.Tweening;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GamifiedQuiz.UI.ArrangeSentence.View
{
    [RequireComponent(typeof(Button))]
    public class WordButtonUI : MonoBehaviour
    {
        public enum WordButtonState
        {
            WordBank,
            AnswerArea
        }

        public enum ValidationState
        {
            Default,
            Correct,
            Wrong
        }

        [Header("References")]
        [SerializeField] private TMP_Text wordText;
        [SerializeField] private Button button;

        [Header("References")]
        [SerializeField] private Image buttonImage;

        [Header("Sprites")]
        [SerializeField] private Sprite defaultSprite;
        [SerializeField] private Sprite correctSprite;
        [SerializeField] private Sprite wrongSprite;

        [Header("Layout")]
        [SerializeField] private float horizontalPadding = 40f;
        [SerializeField] private float buttonHeight = 70f;

        [Header("Animation")]
        [SerializeField] private float clickScale = 0.9f;
        [SerializeField] private float clickDuration = 0.08f;
        [SerializeField] private float arrivalScale = 0.9f;
        [SerializeField] private float arrivalDuration = 0.20f;
        [SerializeField] private Ease arrivalEase = Ease.OutBack;

        public string Word { get; private set; }

        public int OptionIndex { get; private set; }

        public WordButtonState CurrentState { get; private set; }

        public Action<WordButtonUI> OnClicked;

        private RectTransform rectTransform;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();

            if (button == null)
                button = GetComponent<Button>();

            button.onClick.AddListener(HandleClick);
        }

        /// <summary>
        /// Initializes the button.
        /// </summary>
        public void Initialize(string word, int optionIndex)
        {
            Word = word;
            OptionIndex = optionIndex;

            CurrentState = WordButtonState.WordBank;

            wordText.text = word;

            ResizeButton();
        }

        public void SetValidationState(ValidationState state)
        {
            switch (state)
            {
                case ValidationState.Default:
                    buttonImage.sprite = defaultSprite;
                    break;

                case ValidationState.Correct:
                    buttonImage.sprite = correctSprite;
                    break;

                case ValidationState.Wrong:
                    buttonImage.sprite = wrongSprite;
                    break;
            }

            PlayValidationAnimation();
        }

        private void PlayValidationAnimation()
        {
            transform.DOKill();

            transform.localScale = Vector3.one;

            transform
                .DOPunchScale(Vector3.one * 0.1f, 0.2f);
        }

        /// <summary>
        /// Resize according to text.
        /// </summary>
        private void ResizeButton()
        {
            Vector2 preferredSize = wordText.GetPreferredValues(Word);

            rectTransform.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Horizontal,
                preferredSize.x + horizontalPadding);

            rectTransform.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Vertical,
                buttonHeight);
        }

        /// <summary>
        /// Move to Word Bank.
        /// </summary>
        public void MoveToWordBank(Transform parent)
        {
            transform.SetParent(parent, false);

            CurrentState = WordButtonState.WordBank;

            PlayArrivalAnimation();
        }

        /// <summary>
        /// Move to Answer Area.
        /// </summary>
        public void MoveToAnswerArea(Transform parent)
        {
            transform.SetParent(parent, false);

            CurrentState = WordButtonState.AnswerArea;

            PlayArrivalAnimation();
        }

        /// <summary>
        /// Small pop animation after moving.
        /// </summary>
        private void PlayArrivalAnimation()
        {
            transform.DOKill();

            transform.localScale = Vector3.one * arrivalScale;

            transform
                .DOScale(1f, arrivalDuration)
                .SetEase(arrivalEase);
        }

        /// <summary>
        /// Enable/Disable interaction.
        /// </summary>
        public void SetInteractable(bool interactable)
        {
            button.interactable = interactable;
        }

        /// <summary>
        /// Button click animation.
        /// </summary>
        private void HandleClick()
        {
            transform.DOKill();

            Sequence sequence = DOTween.Sequence();

            sequence.Append(
                transform.DOScale(clickScale, clickDuration));

            sequence.Append(
                transform.DOScale(1f, clickDuration));

            sequence.OnComplete(() =>
            {
                OnClicked?.Invoke(this);
            });
        }

        private void OnDestroy()
        {
            button.onClick.RemoveListener(HandleClick);

            transform.DOKill();
        }
    }
}