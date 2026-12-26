using Assets.Game.Core.Economy;
using Assets.Game.Core.Events;
using TMPro;
using UnityEngine;

namespace Assets.Game.UI
{
    public class MoneyDisplay : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _moneyText;

        private EventBinding<MoneyChangedEvent> _moneyChangedEventBinding;

        private void OnEnable()
        {
            _moneyChangedEventBinding = new EventBinding<MoneyChangedEvent>(HandleMoneyChangedEvent);
            EventBus<MoneyChangedEvent>.Register(_moneyChangedEventBinding);

            if (MoneyManager.Instance != null)
                SetMoney(MoneyManager.Instance.Current);
        }

        private void OnDisable()
        {
            EventBus<MoneyChangedEvent>.Deregister(_moneyChangedEventBinding);
        }

        private void HandleMoneyChangedEvent(MoneyChangedEvent e)
        {
            SetMoney(e.Current);
        }

        private void SetMoney(int money)
        {
            _moneyText.text = $"${money}";
        }
    }
}
