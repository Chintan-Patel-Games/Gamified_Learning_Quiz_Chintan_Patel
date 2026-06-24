using UnityEngine;

namespace GamifiedQuiz.Rewards.Chests
{
    [CreateAssetMenu(fileName = "ChestDatabase", menuName = "ScriptableObjects/Chest Database")]
    public class ChestDatabaseSO : ScriptableObject
    {
        public ChestSO bronzeChest;
        public ChestSO silverChest;
        public ChestSO goldChest;

        public ChestSO GetChest(ChestType type)
        {
            return type switch
            {
                ChestType.Bronze => bronzeChest,
                ChestType.Silver => silverChest,
                ChestType.Gold => goldChest,
                _ => null
            };
        }
    }
}