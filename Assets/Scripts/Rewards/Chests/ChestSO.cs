using System.Collections.Generic;
using UnityEngine;

namespace GamifiedQuiz.Rewards.Chests
{
    [CreateAssetMenu(fileName = "Chest", menuName = "Gamified Quiz/Chest")]
    public class ChestSO : ScriptableObject
    {
        public ChestType chestType;

        public Sprite chestIcon;

        public List<RewardModel> rewards;
    }
}