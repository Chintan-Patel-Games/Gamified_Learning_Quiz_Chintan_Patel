using GamifiedQuiz.Rewards;
using GamifiedQuiz.Rewards.Chests;
using GamifiedQuiz.Sound;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GamifiedQuiz.UI
{
    public class ResultScreenUI : MonoBehaviour
    {
        [Header("Results")]
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text correctText;
        [SerializeField] private TMP_Text wrongText;

        [Header("Chest")]
        [SerializeField] private Image chestImage;
        [SerializeField] private TMP_Text chestNameText;
        [SerializeField] private Button openChestButton;

        [Header("Rewards")]
        [SerializeField] private GameObject rewardsPanel;
        [SerializeField] private TMP_Text rewardsText;

        [Header("Buttons")]
        [SerializeField] private Button restartButton;
        [SerializeField] private Button closeButton;

        [SerializeField] private GameObject rewardsUI;

        private ChestSO earnedChest;
        private RewardService rewardService;

        private void Awake()
        {
            rewardService = new RewardService();
        }

        private void Start()
        {
            rewardsPanel.SetActive(false);

            openChestButton.onClick.AddListener(OpenChest);
            restartButton.onClick.AddListener(RestartQuiz);
            closeButton.onClick.AddListener(CloseRewardsSreen);
        }

        public void Initialize(int score, int correctAnswers, int wrongAnswers, ChestSO chest)
        {
            earnedChest = chest;

            scoreText.text = $"Score : {score}";
            correctText.text = $"Correct : {correctAnswers}";
            wrongText.text = $"Wrong : {wrongAnswers}";

            chestImage.sprite = chest.chestIcon;
            chestNameText.text = chest.chestType.ToString();

            rewardsPanel.SetActive(false);
            openChestButton.interactable = true;
        }

        private void OpenChest()
        {
            rewardService.GrantRewards(earnedChest);

            rewardsPanel.SetActive(true);

            rewardsText.text = "";

            foreach (RewardModel reward in earnedChest.rewards)
            {
                rewardsText.text += $"{reward.rewardType} : {reward.amount}\n";
            }

            SoundService.Instance.PlaySoundEffects(SoundType.CHEST_OPEN);

            openChestButton.interactable = false;
        }

        private void RestartQuiz()
        {
            SoundService.Instance.PlaySoundEffects(SoundType.UI_BUTTON_CLICK);

            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        }

        private void CloseRewardsSreen()
        {
            SoundService.Instance.PlaySoundEffects(SoundType.UI_BUTTON_CLICK);

            rewardsPanel.SetActive(false);
        }
    }
}