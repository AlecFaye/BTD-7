using Assets.Game.Core.Events;
using Assets.Game.Core.ResourceSystems;
using UnityEngine;

namespace Assets.Game.Core.Economy
{
    [DefaultExecutionOrder(-100)]
    public class MoneyManager : MonoBehaviour
    {
        public static MoneyManager Instance { get; private set; }

        [SerializeField, Min(0)] private int _startingMoney = 500;

        private IntResourceSystem _money;

        public int Current => _money.Current;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            _money = new IntResourceSystem(_startingMoney, int.MaxValue);
            _money.OnChanged += Money_OnChanged;
        }

        private void OnDestroy()
        {
            if (Instance != this)
                return;

            _money.OnChanged -= Money_OnChanged;
            Instance = null;
        }

        public bool CanAfford(int amount)
        {
            return amount <= _money.Current;
        }

        public bool TrySpend(int amount)
        {
            return _money.TryWithdraw(amount);
        }

        public void Add(int amount)
        {
            _money.Add(amount);
        }

        private void Money_OnChanged()
        {
            EventBus<MoneyChangedEvent>.Raise(new()
            {
                Current = _money.Current,
            });
        }
    }
}
