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

        private void OnEnable()
        {
            _selectTowerEventBinding = new EventBinding<SelectTowerEvent>(HandleSelectTowerEvent);
            _deselectEventBinding = new EventBinding<DeselectEvent>(HandleDeselectEvent);
            
            EventBus<SelectTowerEvent>.Register(_selectTowerEventBinding);
            EventBus<DeselectEvent>.Register(_deselectEventBinding);
        }

        private void OnDisable()
        {
            EventBus<SelectTowerEvent>.Deregister(_selectTowerEventBinding);
            EventBus<DeselectEvent>.Deregister(_deselectEventBinding);
        }

        private void HandleSelectTowerEvent(SelectTowerEvent e)
        {
            TowerInfoScreen towerInfoScreen = _infoScreenManager.Push<TowerInfoScreen>();
            towerInfoScreen.SetTowerName(e.Name);
            towerInfoScreen.SetTowerRange(e.Range);
            towerInfoScreen.SetTowerDamage(e.Damage);

            TowerPopupScreen towerPopupScreen = _popupScreenManager.Push<TowerPopupScreen>();
            towerPopupScreen.SetPosition(e.WorldPosition);
            towerPopupScreen.SetTargetingStrategyList(e.AvailableTargetingStrategyList);
            towerPopupScreen.SetTargetingStrategy(e.CurrentTargetingStrategy);
            towerPopupScreen.SetUpgradeButtonEnabled(e.HasUpgrade);
            towerPopupScreen.SetIsUpgradeable(e.IsUpgradeable);
            towerPopupScreen.SetSellable(e.IsSellable);
        }

        private void HandleDeselectEvent(DeselectEvent e)
        {
            ResetScreens();
        }

        private void ResetScreens()
        {
            _infoScreenManager.PopToRoot();
            _infoScreenManager.Pop();

            _popupScreenManager.PopToRoot();
            _popupScreenManager.Pop();
        }
    }
}
