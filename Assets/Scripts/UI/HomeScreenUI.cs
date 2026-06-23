using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GamifiedQuiz.UI
{
    public class HomeScreenUI : MonoBehaviour
    {
        [SerializeField] private TMP_InputField nameInput;
        [SerializeField] private TMP_Text coinsText;
        [SerializeField] private Button startButton;

        [SerializeField] private GameObject homePanel;
        [SerializeField] private GameObject quizPanel;

        private void Start()
        {
            nameInput.text = PlayerPrefs.GetString("StudentName", "");
            coinsText.text = "Total Coins : " + PlayerPrefs.GetInt("Coins", 0).ToString();
            startButton.onClick.AddListener(StartQuiz);
        }

        private void StartQuiz()
        {
            PlayerPrefs.SetString("StudentName", nameInput.text);
            PlayerPrefs.Save();
            homePanel.SetActive(false);
            quizPanel.SetActive(true);
        }
    }
}