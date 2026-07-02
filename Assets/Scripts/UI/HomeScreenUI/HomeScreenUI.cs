using DG.Tweening;
using GamifiedQuiz.Sound;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GamifiedQuiz.UI.Home.view
{
    public class HomeScreenUI : MonoBehaviour
    {
        [SerializeField] private TMP_InputField nameInput;
        [SerializeField] private TMP_Text coinsText;
        [SerializeField] private TMP_Text gemsText;

        [Header("Buttons")]
        [SerializeField] private Button startButton;
        [SerializeField] private Button quitButton;

        private void Start()
        {
            nameInput.text = PlayerPrefs.GetString("StudentName", "");
            coinsText.text = PlayerPrefs.GetInt("Coins", 0).ToString();
            gemsText.text = PlayerPrefs.GetInt("Gems", 0).ToString();

            startButton.onClick.AddListener(StartQuiz);
            quitButton.onClick.AddListener(QuitGame);

            PlayIntroAnimation();
        }

        private void PlayIntroAnimation()
        {
            RectTransform inputRect = nameInput.GetComponent<RectTransform>();
            RectTransform coinsRect = coinsText.GetComponent<RectTransform>();
            RectTransform gemsRect = gemsText.GetComponent<RectTransform>();
            RectTransform buttonRect = startButton.GetComponent<RectTransform>();

            Vector2 inputTargetPos = inputRect.anchoredPosition;
            Vector2 coinsTargetPos = coinsRect.anchoredPosition;
            Vector2 gemsTargetPos = gemsRect.anchoredPosition;
            gameObject.transform.localScale = Vector3.zero;

            inputRect.anchoredPosition = inputTargetPos + Vector2.left * 800f;
            coinsRect.anchoredPosition = coinsTargetPos + Vector2.right * 800f;
            gemsRect.anchoredPosition = gemsTargetPos + Vector2.right * 800f;
            buttonRect.localScale = Vector3.zero;

            Sequence sequence = DOTween.Sequence();

            sequence.Append(
                gameObject.transform
                    .DOScale(1f, 0.5f)
                    .SetEase(Ease.OutBack));

            sequence.Join(
                inputRect.DOAnchorPos(inputTargetPos, 0.5f)
                    .SetEase(Ease.OutCubic));

            sequence.Join(
                coinsRect.DOAnchorPos(coinsTargetPos, 0.5f)
                    .SetEase(Ease.OutCubic));

            sequence.Join(
                gemsRect.DOAnchorPos(gemsTargetPos, 0.5f)
                    .SetEase(Ease.OutCubic));

            sequence.Append(
                buttonRect.DOScale(1f, 0.3f)
                    .SetEase(Ease.OutBack));

            sequence.OnComplete(() =>
            {
                buttonRect
                    .DOScale(1.05f, 0.8f)
                    .SetLoops(-1, LoopType.Yoyo)
                    .SetEase(Ease.InOutSine);
            });
        }

        private void StartQuiz()
        {
            SoundService.Instance.PlaySoundEffects(SoundType.UI_BUTTON_CLICK);

            startButton.transform.DOKill();

            Sequence sequence = DOTween.Sequence();

            sequence.Append(
                startButton.transform
                    .DOScale(0.9f, 0.1f));

            sequence.Append(
                gameObject.transform
                    .DOScale(0f, 0.3f)
                    .SetEase(Ease.InBack));

            sequence.OnComplete(() =>
            {
                PlayerPrefs.SetString("StudentName", nameInput.text);
                PlayerPrefs.Save();

                UIService.Instance.SwitchPanel(UIPanel.Home, UIPanel.ArrangeSentence);
            });
        }

        public void Refresh()
        {
            nameInput.text = PlayerPrefs.GetString("StudentName", "");
            coinsText.text = PlayerPrefs.GetInt("Coins", 0).ToString();
            gemsText.text = PlayerPrefs.GetInt("Gems", 0).ToString();
        }

        private void QuitGame()
        {
            SoundService.Instance.PlaySoundEffects(SoundType.UI_BUTTON_CLICK);
            Application.Quit();
        }
    }
}