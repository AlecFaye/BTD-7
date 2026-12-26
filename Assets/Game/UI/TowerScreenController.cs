using Assets.Game.Core.Events;
using UnityEngine;

namespace Assets.Game.UI
{
    public class TowerScreenController : MonoBehaviour
    {
        [SerializeField] private ScreenManager _infoScreenManager;
        [SerializeField] private ScreenManager _popupScreenManager;

        private EventBinding<SelectTowerEvent> _selectTowerEventBinding;
        private EventBinding<DeselectEvent> _deselectEventBinding;
        private EventBinding<MoneyChangedEvent> _moneyChangedEventBinding;

        private TowerPopupScreen _openPopupScreen;
        private SelectTowerEvent _selectedTower;

        private void OnEnable()
        {
            _selectTowerEventBinding = new EventBinding<SelectTowerEvent>(HandleSelectTowerEvent);
            _deselectEventBinding = new EventBinding<DeselectEvent>(HandleDeselectEvent);
            _moneyChangedEventBinding = new EventBinding<MoneyChangedEvent>(HandleMoneyChangedEvent);

            EventBus<SelectTowerEvent>.Register(_selectTowerEventBinding);
            EventBus<DeselectEvent>.Register(_deselectEventBinding);
            EventBus<MoneyChangedEvent>.Register(_moneyChangedEventBinding);
        }

        private void OnDisable()
        {
            EventBus<SelectTowerEvent>.Deregister(_selectTowerEventBinding);
            EventBus<DeselectEvent>.Deregister(_deselectEventBinding);
            EventBus<MoneyChangedEvent>.Deregister(_moneyChangedEventBinding);
        }

        private void HandleSelectTowerEvent(SelectTowerEvent e)
        {
            _selectedTower = e;

            TowerInfoScreen towerInfoScreen = _infoScreenManager.Push<TowerInfoScreen>();
            towerInfoScreen.SetTowerName(e.Name);
            towerInfoScreen.SetTowerRange(e.Range);
            towerInfoScreen.SetTowerDamage(e.Damage);

            TowerPopupScreen towerPopupScreen = _popupScreenManager.Push<TowerPopupScreen>();
            towerPopupScreen.SetPosition(e.WorldPosition);
            towerPopupScreen.SetTargetingStrategyList(e.AvailableTargetingStrategyList);
            towerPopupScreen.SetTargetingStrategy(e.CurrentTargetingStrategy);
            towerPopupScreen.SetUpgradeButtonEnabled(e.HasUpgrade);
            towerPopupScreen.SetUpgradeDetails(new TowerUpgradeDetails
            {
                NextTierName = e.NextName,
                Cost = e.UpgradeCost,
                Damage = e.Damage,
                NextDamage = e.NextDamage,
                Range = e.Range,
                NextRange = e.NextRange,
                FireRate = e.FireRate,
                NextFireRate = e.NextFireRate,
            });
            towerPopupScreen.SetIsUpgradeable(e.IsUpgradeable);
            towerPopupScreen.SetSellable(e.IsSellable);
            towerPopupScreen.SetSellDetails(new TowerSellDetails
            {
                TowerName = e.Name,
                Price = e.SellPrice,
                TotalSpent = e.TotalSpent,
                RefundRatio = e.RefundRatio,
            });

            _openPopupScreen = towerPopupScreen;
        }

        private void HandleDeselectEvent(DeselectEvent e)
        {
            ResetScreens();
        }

        private void HandleMoneyChangedEvent(MoneyChangedEvent e)
        {
            if (_openPopupScreen == null || !_selectedTower.HasUpgrade)
                return;

            _openPopupScreen.SetIsUpgradeable(e.Current >= _selectedTower.UpgradeCost);
        }

        private void ResetScreens()
        {
            _openPopupScreen = null;

            _infoScreenManager.PopToRoot();
            _infoScreenManager.Pop();

            _popupScreenManager.PopToRoot();
            _popupScreenManager.Pop();
        }
    }
}
