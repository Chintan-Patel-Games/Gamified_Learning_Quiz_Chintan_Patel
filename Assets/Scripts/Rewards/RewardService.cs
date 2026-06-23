using GamifiedQuiz.Rewards.Chests;
using UnityEngine;

namespace GamifiedQuiz.Rewards
{
    public class RewardService
    {
        public void GrantRewards(ChestSO chest)
        {
            foreach (RewardModel reward in chest.rewards)
            {
                switch (reward.rewardType)
                {
                    case RewardType.Coins:
                        AddCoins(reward.amount);
                        break;

                    case RewardType.Gems:
                        AddGems(reward.amount);
                        break;

                    case RewardType.Stars:
                        AddStars(reward.amount);
                        break;
                }
            }
        }

        private void AddCoins(int amount)
        {
            int total = PlayerPrefs.GetInt("Coins", 0);

            PlayerPrefs.SetInt("Coins", total + amount);
        }

        private void AddGems(int amount)
        {
            int total = PlayerPrefs.GetInt("Gems", 0);

            PlayerPrefs.SetInt("Gems", total + amount);
        }

        private void AddStars(int amount)
        {
            int total = PlayerPrefs.GetInt("Stars", 0);

            PlayerPrefs.SetInt("Stars", total + amount);
        }
    }
}