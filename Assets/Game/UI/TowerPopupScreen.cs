using Assets.Game.Core.Events;
using Assets.Game.Core.Targeting;
using System;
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

        [Header("Tooltip")]
        [SerializeField] private TowerActionTooltip _tooltip;
        [SerializeField] private PointerHoverTrigger _upgradeHoverTrigger;
        [SerializeField] private PointerHoverTrigger _sellHoverTrigger;

        private TowerUpgradeDetails _upgradeDetails;
        private TowerSellDetails _sellDetails;
        private bool _isUpgradeable;
        private PointerHoverTrigger _hoveredTrigger;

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

            _upgradeHoverTrigger.OnHoverEntered += HoverTrigger_OnHoverEntered;
            _upgradeHoverTrigger.OnHoverExited += HoverTrigger_OnHoverExited;
            _sellHoverTrigger.OnHoverEntered += HoverTrigger_OnHoverEntered;
            _sellHoverTrigger.OnHoverExited += HoverTrigger_OnHoverExited;
        }

        private void OnDisable()
        {
            _targetingStrategyDropdown.onValueChanged.RemoveListener(TargetingStrategyDropdown_OnValueChanged);

            _upgradeHoverTrigger.OnHoverEntered -= HoverTrigger_OnHoverEntered;
            _upgradeHoverTrigger.OnHoverExited -= HoverTrigger_OnHoverExited;
            _sellHoverTrigger.OnHoverEntered -= HoverTrigger_OnHoverEntered;
            _sellHoverTrigger.OnHoverExited -= HoverTrigger_OnHoverExited;

            _hoveredTrigger = null;
        }

        public override void OnExit()
        {
            _hoveredTrigger = null;
            _tooltip.Hide();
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
            _isUpgradeable = isUpgradeable;
            _upgradeButton.interactable = isUpgradeable;
            RefreshTooltip();
        }

        public void SetUpgradeDetails(TowerUpgradeDetails details)
        {
            _upgradeDetails = details;
            RefreshTooltip();
        }

        public void SetSellable(bool isSellable)
        {
            _sellButton.gameObject.SetActive(isSellable);
        }

        public void SetSellDetails(TowerSellDetails details)
        {
            _sellDetails = details;
            RefreshTooltip();
        }

        private void HoverTrigger_OnHoverEntered(object sender, EventArgs e)
        {
            _hoveredTrigger = (PointerHoverTrigger)sender;
            RefreshTooltip();
        }

        private void HoverTrigger_OnHoverExited(object sender, EventArgs e)
        {
            if (sender as PointerHoverTrigger != _hoveredTrigger)
                return;

            _hoveredTrigger = null;

            // Unity refuses SetActive on a child while this screen is itself being deactivated.
            if (isActiveAndEnabled)
                _tooltip.Hide();
        }

        private void RefreshTooltip()
        {
            if (_hoveredTrigger == null)
                _tooltip.Hide();
            else if (_hoveredTrigger == _upgradeHoverTrigger)
                _tooltip.Show(BuildUpgradeTooltip(), (RectTransform)_upgradeButton.transform);
            else if (_hoveredTrigger == _sellHoverTrigger)
                _tooltip.Show(BuildSellTooltip(), (RectTransform)_sellButton.transform);
        }

        private TooltipContent BuildUpgradeTooltip()
        {
            string details = string.Join("\n",
                FormatStat("Damage", _upgradeDetails.Damage, _upgradeDetails.NextDamage),
                FormatStat("Range", _upgradeDetails.Range, _upgradeDetails.NextRange),
                FormatStat("Attack Speed", 1f / _upgradeDetails.FireRate, 1f / _upgradeDetails.NextFireRate, "/s"));

            string price = _isUpgradeable
                ? $"Cost: ${_upgradeDetails.Cost}"
                : $"Cost: ${_upgradeDetails.Cost}\nNot enough money";

            return new TooltipContent($"Upgrade to {_upgradeDetails.NextTierName}", details, price, !_isUpgradeable);
        }

        private TooltipContent BuildSellTooltip()
        {
            int refundPercent = Mathf.RoundToInt(_sellDetails.RefundRatio * 100f);
            string details = $"Refunds {refundPercent}% of the ${_sellDetails.TotalSpent} spent";

            return new TooltipContent($"Sell {_sellDetails.TowerName}", details, $"Sell for: ${_sellDetails.Price}", false);
        }

        private static string FormatStat(string label, float current, float next, string unit = "")
        {
            if (Mathf.Approximately(current, next))
                return $"{label}: {current:0.##}{unit}";

            return $"{label}: {current:0.##}{unit} → {next:0.##}{unit}";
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
