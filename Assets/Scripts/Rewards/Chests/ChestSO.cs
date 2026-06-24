using System.Collections.Generic;
using UnityEngine;

namespace GamifiedQuiz.Rewards.Chests
{
    [CreateAssetMenu(fileName = "Chest", menuName = "ScriptableObjects/ChestSO")]
    public class ChestSO : ScriptableObject
    {
        public ChestType chestType;

        public Sprite closedChestIcon;

        public Sprite openChestIcon;

        public List<RewardModel> rewards;
    }
}