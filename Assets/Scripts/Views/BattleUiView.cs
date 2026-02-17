using System;
using UnityEngine;
using UnityEngine.UI;

namespace ArmyClash.Views
{
    public sealed class BattleUiView : MonoBehaviour
    {
        public event Action RandomizeClicked;
        public event Action StartBattleClicked;
        public event Action ReturnToMenuClicked;

        [SerializeField] private Button randomizeButton;
        [SerializeField] private Button startBattleButton;
        [SerializeField] private Button returnToMenuButton;
        [SerializeField] private RectTransform hpBarsRoot;

        private void Awake()
        {
            if (randomizeButton != null) randomizeButton.onClick.AddListener(OnRandomizeClick);
            if (startBattleButton != null) startBattleButton.onClick.AddListener(OnStartBattleClick);
            if (returnToMenuButton != null) returnToMenuButton.onClick.AddListener(OnReturnToMenuClick);
        }

        private void OnDestroy()
        {
            if (randomizeButton != null) randomizeButton.onClick.RemoveListener(OnRandomizeClick);
            if (startBattleButton != null) startBattleButton.onClick.RemoveListener(OnStartBattleClick);
            if (returnToMenuButton != null) returnToMenuButton.onClick.RemoveListener(OnReturnToMenuClick);
        }

        public bool HasReferences()
        {
            return randomizeButton != null
                   && startBattleButton != null
                   && returnToMenuButton != null;
        }

        public RectTransform GetHpBarsRoot()
        {
            if (hpBarsRoot != null)
            {
                return hpBarsRoot;
            }

            return transform as RectTransform;
        }

        public void SetMenuState()
        {
            randomizeButton.gameObject.SetActive(true);
            startBattleButton.gameObject.SetActive(true);
            returnToMenuButton.gameObject.SetActive(false);
        }

        public void SetBattleState()
        {
            randomizeButton.gameObject.SetActive(false);
            startBattleButton.gameObject.SetActive(false);
            returnToMenuButton.gameObject.SetActive(false);
        }

        public void SetFinishState()
        {
            returnToMenuButton.gameObject.SetActive(true);
            randomizeButton.gameObject.SetActive(false);
            startBattleButton.gameObject.SetActive(false);
        }

        private void OnRandomizeClick()
        {
            RandomizeClicked?.Invoke();
        }

        private void OnStartBattleClick()
        {
            StartBattleClicked?.Invoke();
        }

        private void OnReturnToMenuClick()
        {
            ReturnToMenuClicked?.Invoke();
        }
    }
}
