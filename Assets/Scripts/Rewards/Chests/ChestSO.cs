using System.Collections.Generic;
using UnityEngine;

namespace GamifiedQuiz.Rewards.Chests
{
    [CreateAssetMenu(fileName = "Chest", menuName = "ScriptableObjects/ChestSO")]
    public class ChestSO : ScriptableObject
    {
        public ChestType chestType;

        public Sprite chestIcon;

        public List<RewardModel> rewards;
    }
}