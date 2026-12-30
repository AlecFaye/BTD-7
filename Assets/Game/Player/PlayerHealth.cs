using System;
using Assets.Game.Core.ResourceSystems;
using Assets.Game.Presentation.VFX;
using Assets.Game.UI;
using UnityEngine;

namespace Assets.Game.Player
{
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private PlayerDefinition _definition;
        [SerializeField] private HealthBar _healthBar;
        [SerializeField] private DamageNumberVisual _damageNumberVisual;

        public event EventHandler OnDamaged = delegate { };

        private IntResourceSystem _health;
        private float _regenDelayLeft;
        private float _regenProgress;

        private void Awake()
        {
            if (_definition == null)
                Debug.LogWarning($"{nameof(PlayerHealth)}: no {nameof(PlayerDefinition)} assigned, so it has 1 health.", this);

            _health = new IntResourceSystem(_definition != null ? _definition.MaxHealth : 1);

            if (_healthBar != null)
                _healthBar.Bind(_health);
        }

        private void Update()
        {
            if (_definition == null || _health.Current >= _health.Max)
                return;

            if (_regenDelayLeft > 0f)
            {
                _regenDelayLeft -= Time.deltaTime;
                return;
            }

            // Health is a whole number, so fractions build up here until there is a full point to add.
            _regenProgress += _definition.HealthRegenPerSecond * Time.deltaTime;
            int points = Mathf.FloorToInt(_regenProgress);
            _regenProgress -= points;
            _health.Add(points);
        }

        public void TakeDamage(int damage)
        {
            if (damage <= 0 || _health.Current <= 0)
                return;

            _health.TryWithdraw(Mathf.Min(damage, _health.Current));
            _regenDelayLeft = _definition != null ? _definition.HealthRegenDelay : 0f;
            _regenProgress = 0f;

            if (_damageNumberVisual != null)
                _damageNumberVisual.Show(damage);

            OnDamaged?.Invoke(this, EventArgs.Empty);
        }
    }
}
