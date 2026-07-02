using DG.Tweening;
using GamifiedQuiz.Core.Utilities;
using System.Collections.Generic;
using UnityEngine;

namespace GamifiedQuiz.UI
{
    public class UIService : GenericMonoSingleton<UIService>
    {
        [Header("Panels")]
        [SerializeField] private GameObject homePanel;
        [SerializeField] private GameObject quizPanel;
        [SerializeField] private GameObject arrangeSentencePanel;
        [SerializeField] private GameObject resultsPanel;

        private Dictionary<UIPanel, GameObject> panels;

        protected override void Awake()
        {
            base.Awake();

            panels = new Dictionary<UIPanel, GameObject>()
            {
                { UIPanel.Home, homePanel },
                { UIPanel.Quiz, quizPanel },
                { UIPanel.ArrangeSentence, arrangeSentencePanel },
                { UIPanel.Results, resultsPanel }
            };
        }

        public void ShowPanel(UIPanel panelType)
        {
            GameObject panel = panels[panelType];

            panel.SetActive(true);
            panel.transform.localScale = Vector3.zero;

            panel.transform
                .DOScale(1f, 0.3f)
                .SetEase(Ease.OutBack);
        }

        public void HidePanel(UIPanel panelType)
        {
            GameObject panel = panels[panelType];

            panel.transform
                .DOScale(0f, 0.2f)
                .SetEase(Ease.InBack)
                .OnComplete(() =>
                {
                    panel.SetActive(false);
                });
        }

        public void SwitchPanel(UIPanel from, UIPanel to)
        {
            GameObject currentPanel = panels[from];
            GameObject nextPanel = panels[to];

            currentPanel.transform
                .DOScale(0f, 0.2f)
                .SetEase(Ease.InBack)
                .OnComplete(() =>
                {
                    currentPanel.SetActive(false);

                    nextPanel.SetActive(true);
                    nextPanel.transform.localScale = Vector3.zero;

                    nextPanel.transform
                        .DOScale(1f, 0.3f)
                        .SetEase(Ease.OutBack);
                });
        }
    }
}