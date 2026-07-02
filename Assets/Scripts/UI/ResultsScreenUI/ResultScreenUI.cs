using DG.Tweening;
using GamifiedQuiz.Rewards;
using GamifiedQuiz.Rewards.Chests;
using GamifiedQuiz.Sound;
using GamifiedQuiz.UI.Home.view;
using GamifiedQuiz.UI.Quiz.view;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GamifiedQuiz.UI.Results.view
{
    public class ResultScreenUI : MonoBehaviour
    {
        [Header("UI Panels")]
        [SerializeField] private QuizScreenUI quizScreenUI;
        [SerializeField] private HomeScreenUI homePanel;

        [Header("Results")]
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text correctText;
        [SerializeField] private TMP_Text wrongText;

        [Header("Stars")]
        [SerializeField] private Image[] stars;

        [Header("Chest")]
        [SerializeField] private Image chestImage;
        [SerializeField] private TMP_Text chestNameText;
        [SerializeField] private Button openChestButton;

        [Header("Rewards")]
        [SerializeField] private GameObject rewardsPanel;
        [SerializeField] private CanvasGroup rewardsCanvasGroup;
        [SerializeField] private TMP_Text rewardsText;

        [Header("Buttons")]
        [SerializeField] private Button restartButton;
        [SerializeField] private Button homeButton;
        [SerializeField] private Button closeButton;

        private ChestSO earnedChest;
        private RewardService rewardService;

        private bool chestOpened;

        private void Awake()
        {
            rewardService = new RewardService();
        }

        private void Start()
        {
            rewardsPanel.SetActive(false);

            openChestButton.onClick.AddListener(OpenChest);
            restartButton.onClick.AddListener(RestartQuiz);
            homeButton.onClick.AddListener(ReturnToHome);
            closeButton.onClick.AddListener(CloseRewardsScreen);

            foreach (Image star in stars)
            {
                star.transform.localScale = Vector3.zero;
            }

            chestImage.transform.localScale = Vector3.zero;
            openChestButton.interactable = false;
        }

        public void Initialize(
            int score,
            int correctAnswers,
            int wrongAnswers,
            int totalQuestions,
            ChestSO chest)
        {
            earnedChest = chest;
            chestOpened = false;

            scoreText.text = $"Score : {score}";
            correctText.text = $"Correct : {correctAnswers}";
            wrongText.text = $"Wrong : {wrongAnswers}";

            chestImage.sprite = chest.closedChestIcon;
            chestNameText.text = $"{chest.chestType} Chest";

            rewardsPanel.SetActive(false);
            rewardsCanvasGroup.alpha = 1f;

            foreach (Image star in stars)
            {
                star.transform.localScale = Vector3.zero;
            }

            chestImage.transform.localScale = Vector3.zero;
            openChestButton.interactable = false;

            int starCount = GetStarCount(score, totalQuestions);

            PlayResultAnimation(starCount);
        }

        private int GetStarCount(int score, int totalQuestions)
        {
            if (score == totalQuestions)
                return 3;

            if (score >= totalQuestions * 0.6f)
                return 2;

            if (score > 0)
                return 1;

            return 0;
        }

        private void PlayResultAnimation(int starCount)
        {
            Sequence sequence = DOTween.Sequence();

            transform.localScale = Vector3.zero;

            sequence.Append(
                transform.DOScale(1f, 0.5f)
                    .SetEase(Ease.OutBack));

            for (int i = 0; i < starCount; i++)
            {
                int index = i;

                sequence.AppendCallback(() =>
                {
                    stars[index].transform.localScale = Vector3.zero;

                    stars[index].transform
                        .DOScale(1.2f, 0.3f)
                        .SetEase(Ease.OutBack)
                        .OnComplete(() =>
                        {
                            stars[index].transform
                                .DOScale(1f, 0.1f);
                        });

                    SoundService.Instance.PlaySoundEffects(
                        SoundType.UI_BUTTON_CLICK);
                });

                sequence.AppendInterval(0.3f);
            }

            sequence.AppendCallback(() =>
            {
                chestImage.transform.localScale = Vector3.zero;

                chestImage.transform
                    .DOScale(1f, 0.4f)
                    .SetEase(Ease.OutBack);

                SoundService.Instance.PlaySoundEffects(
                    SoundType.UI_BUTTON_CLICK);
            });

            sequence.AppendInterval(0.5f);

            sequence.AppendCallback(() =>
            {
                openChestButton.interactable = true;
            });
        }

        private void OpenChest()
        {
            if (chestOpened)
                return;

            chestOpened = true;
            openChestButton.interactable = false;

            Sequence chestSequence = DOTween.Sequence();

            chestSequence.Append(
                chestImage.transform
                    .DOScale(0f, 0.15f));

            chestSequence.AppendCallback(() =>
            {
                chestImage.sprite = earnedChest.openChestIcon;
            });

            chestSequence.Append(
                chestImage.transform
                    .DOScale(1f, 0.25f)
                    .SetEase(Ease.OutBack));

            chestSequence.OnComplete(() =>
            {
                rewardService.GrantRewards(earnedChest);

                rewardsText.text = "";

                foreach (RewardModel reward in earnedChest.rewards)
                {
                    rewardsText.text +=
                        $"{reward.rewardType} : {reward.amount}\n";
                }

                rewardsPanel.SetActive(true);

                rewardsCanvasGroup.alpha = 0f;

                rewardsCanvasGroup
                    .DOFade(1f, 0.5f);

                SoundService.Instance.PlaySoundEffects(
                    SoundType.CHEST_OPEN);
            });
        }

        private void RestartQuiz()
        {
            SoundService.Instance.PlaySoundEffects(SoundType.UI_BUTTON_CLICK);

            quizScreenUI.RestartQuiz();

            UIService.Instance.SwitchPanel(UIPanel.Results, UIPanel.ArrangeSentence);
        }

        private void ReturnToHome()
        {
            quizScreenUI.RestartQuiz();

            SoundService.Instance.PlaySoundEffects(SoundType.UI_BUTTON_CLICK);

            homePanel.Refresh();

            UIService.Instance.SwitchPanel(UIPanel.Results, UIPanel.Home);
        }

        private void CloseRewardsScreen()
        {
            SoundService.Instance.PlaySoundEffects(SoundType.UI_BUTTON_CLICK);

            rewardsCanvasGroup
                .DOFade(0f, 0.3f)
                .OnComplete(() =>
                {
                    rewardsPanel.SetActive(false);
                });
        }
    }
}