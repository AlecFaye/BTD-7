using Assets.Game.Core.Events;
using Assets.Game.Core.Targeting;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.UI
{
    public class TowerPopupScreen : UIScreen
    {
        [SerializeField] private Button _upgradeButton;
        [SerializeField] private Button _sellButton;
        [SerializeField] private TMP_Dropdown _targetingStrategyDropdown;

        private void Start()
        {
            _upgradeButton.onClick.AddListener(() =>
            {
                EventBus<TryUpgradeTowerEvent>.Raise(new());
            });

            _sellButton.onClick.AddListener(() =>
            {
                EventBus<TrySellTowerEvent>.Raise(new());
            });
        }

        private void OnEnable()
        {
            _targetingStrategyDropdown.onValueChanged.AddListener(TargetingStrategyDropdown_OnValueChanged);
        }

        private void OnDisable()
        {
            _targetingStrategyDropdown.onValueChanged.RemoveListener(TargetingStrategyDropdown_OnValueChanged);
        }

        public void SetPosition(Vector2 position)
        {
            transform.position = position;
        }

        public void SetTargetingStrategyList(TargetingStrategyType[] strategies)
        {
            _targetingStrategyDropdown.ClearOptions();
            _targetingStrategyDropdown.AddOptions(strategies.Select(s => s.ToString()).ToList());
            _targetingStrategyDropdown.RefreshShownValue();
        }

        public void SetTargetingStrategy(TargetingStrategyType strategy)
        {
            for (int targetIndex = 0; targetIndex < _targetingStrategyDropdown.options.Count; targetIndex++)
            {
                TMP_Dropdown.OptionData data = _targetingStrategyDropdown.options[targetIndex];
                if (data.text.Equals(strategy.ToString(), System.StringComparison.OrdinalIgnoreCase))
                {
                    _targetingStrategyDropdown.SetValueWithoutNotify(targetIndex);
                    _targetingStrategyDropdown.RefreshShownValue();
                    return;
                }
            }

            _targetingStrategyDropdown.SetValueWithoutNotify(0);
            _targetingStrategyDropdown.RefreshShownValue();
        }

        public void SetUpgradeButtonEnabled(bool hasUpgrade)
        {
            _upgradeButton.gameObject.SetActive(hasUpgrade);
        }

        public void SetIsUpgradeable(bool isUpgradeable)
        {
            _upgradeButton.interactable = isUpgradeable;
        }

        public void SetUpgradeCost(int upgradeCost)
        {
            
        }

        public void SetSellable(bool isSellable)
        {
            _sellButton.gameObject.SetActive(isSellable);
        }

        public void SetSellPrice(int sellPrice)
        {

        }

        private void TargetingStrategyDropdown_OnValueChanged(int selectedIndex)
        {
            string selectedText = _targetingStrategyDropdown.options[selectedIndex].text;

            if (!System.Enum.TryParse(selectedText, out TargetingStrategyType targetingStrategy))
            {
                Debug.LogError($"{targetingStrategy} is not a valid targeting strategy type.");
                return;
            }

            EventBus<SetTargetingStrategyEvent>.Raise(new()
            {
                TargetingStrategy = targetingStrategy,
            });
        }
    }
}
