using System;

namespace GamifiedQuiz.Rewards
{
    [Serializable]
    public class RewardModel
    {
        public RewardType rewardType;
        public int amount;
    }
}