using Assets.Game.Core.Events;
using Assets.Game.Core.Targeting;
using Assets.Game.Core.Utilities;
using Assets.Game.Enemy;
using Assets.Game.Projectile;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Game.Tower
{
    public class TowerInstance : IDisposable
    {
        public int Generation { get; private set; }

        public bool IsActive => _tower != null && _tower.transform.gameObject.activeSelf; 

        private readonly Tower _tower; 

        private TowerDefinition _definition;
        private TowerTier _currentTowerTier;
        private int _currentTowerTierIndex = 0;
        private float _shootTimer;
        private TargetingStrategyType _targetingStrategyType;

        private readonly EventBinding<TryUpgradeTowerEvent> _tryUpgradeTowerEventBinding;
        private readonly EventBinding<TrySellTowerEvent> _trySellTowerEventBinding;
        private readonly EventBinding<SetTargetingStrategyEvent> _setTargetingStrategyEventBinding;

        public TowerInstance(Tower tower)
        {
            _tower = tower;

            _tryUpgradeTowerEventBinding = new EventBinding<TryUpgradeTowerEvent>(HandleTryUpgradeTowerEvent);
            _trySellTowerEventBinding = new EventBinding<TrySellTowerEvent>(HandleTrySellTowerEvent);
            _setTargetingStrategyEventBinding = new EventBinding<SetTargetingStrategyEvent>(HandleSetTargetStrategyEvent);

            _tower.OnSelected += Tower_OnSelected;
            _tower.OnDeselected += Tower_OnDeselected;
        }

        #region Pool

        public void Begin(TowerDefinition definition, Vector3 position)
        {
            _definition = definition;
            _currentTowerTierIndex = 0;
            _shootTimer = 0f;
            
            _currentTowerTier = _definition.Tiers[_currentTowerTierIndex];
            _targetingStrategyType = _definition.DefaultTargetingStrategyType;

            Generation++;

            // TODO: Set up inital tower stuff here
            // TODO: Turn on colliders and sprites

            _tower.transform.position = position;
            _tower.transform.gameObject.SetActive(true);
        }

        public bool Tick(float deltaTime)
        {
            if (!IsActive)
                return false;

            _shootTimer -= deltaTime;

            // Ready to shoot projectile
            if (_shootTimer <= 0)
            {
                // Find closest target
                IDamageable damageable = Registry<IDamageable>.Get(GetSelectionStrategy(_targetingStrategyType));
                if (damageable != null)
                {
                    ProjectileManager.Instance.Play(_currentTowerTier.ProjectileDefinition, _tower.transform.position, damageable.GetTransform());
                    _shootTimer = _currentTowerTier.FireRate;
                }
            }

            return IsActive;
        }
        
        public void Stop()
        {
            if (!IsActive)
                return;

            _tower.transform.gameObject.SetActive(false);

            // TODO: Turn off colliders and sprites
        }

        public void ResetForPool()
        {
            if (IsActive)
                _tower.transform.gameObject.SetActive(false);

            _definition = null;
        }

        #endregion

        #region Events

        private void Tower_OnSelected(object sender, EventArgs e)
        {
            if (_tower == null)
                return;

            if (_definition == null)
                return;

            EventBus<SelectTowerEvent>.Raise(new()
            {
                Name = _currentTowerTier.TierName,
                Range = _currentTowerTier.Range,
                Damage = _currentTowerTier.Damage,
                CurrentTargetingStrategy = _targetingStrategyType,
                AvailableTargetingStrategyList = new TargetingStrategyType[] 
                { 
                    TargetingStrategyType.Closest, 
                    TargetingStrategyType.Farthest 
                },
                HasUpgrade = _definition.HasNextTier(_currentTowerTierIndex),
                IsUpgradeable = true, // Check if has upgrade and has enough money
                IsSellable = true,
                WorldPosition = _tower.gameObject.transform.position,
            });

            EventBus<TryUpgradeTowerEvent>.Register(_tryUpgradeTowerEventBinding);
            EventBus<TrySellTowerEvent>.Register(_trySellTowerEventBinding);
            EventBus<SetTargetingStrategyEvent>.Register(_setTargetingStrategyEventBinding);
        }

        private void Tower_OnDeselected(object sender, EventArgs e)
        {
            EventBus<TryUpgradeTowerEvent>.Deregister(_tryUpgradeTowerEventBinding);
            EventBus<TrySellTowerEvent>.Deregister(_trySellTowerEventBinding);
            EventBus<SetTargetingStrategyEvent>.Deregister(_setTargetingStrategyEventBinding);
        }

        private void HandleTryUpgradeTowerEvent(TryUpgradeTowerEvent e)
        {
            if (!_definition.HasNextTier(_currentTowerTierIndex))
                return;

            _currentTowerTierIndex++;
            _currentTowerTier = _definition.Tiers[_currentTowerTierIndex];

            // TODO: Upgrade tower visuals

            EventBus<UpgradeTowerSuccessEvent>.Raise(new());
        }

        private void HandleTrySellTowerEvent(TrySellTowerEvent e)
        {
            Stop();

            // TODO: Sell tower for money

            EventBus<SellTowerSuccessEvent>.Raise(new());
        }

        private void HandleSetTargetStrategyEvent(SetTargetingStrategyEvent e)
        {
            _targetingStrategyType = e.TargetingStrategy;
        }

        #endregion

        #region Targeting Strategies

        private SelectionStrategy<IDamageable> GetSelectionStrategy(TargetingStrategyType targetingStrategyType)
        {
            return targetingStrategyType switch
            {
                TargetingStrategyType.Closest => GetClosest,
                TargetingStrategyType.Farthest => GetFarthest,
                _ => GetClosest,
            };
        }

        private IDamageable GetClosest(IEnumerable<IDamageable> candidates)
        {
            IDamageable closest = null;
            float minDistance = float.MaxValue;

            foreach (IDamageable candidate in candidates)
            {
                if (candidate == null) continue;

                float distance = Vector3.Distance(_tower.transform.position, candidate.GetTransform().position);
                if (distance <= _currentTowerTier.Range && distance < minDistance)
                {
                    minDistance = distance;
                    closest = candidate;
                }
            }

            return closest;
        }

        private IDamageable GetFarthest(IEnumerable<IDamageable> candidates)
        {
            IDamageable farthest = null;
            float maxDistance = float.MinValue;

            foreach (IDamageable candidate in candidates)
            {
                if (candidate == null) continue;

                float distance = Vector3.Distance(_tower.transform.position, candidate.GetTransform().position);
                if (distance <= _currentTowerTier.Range && distance > maxDistance)
                {
                    maxDistance = distance;
                    farthest = candidate;
                }
            }

            return farthest;
        }

        #endregion

        public void Dispose()
        {
            _tower.OnSelected -= Tower_OnSelected;
            _tower.OnDeselected -= Tower_OnDeselected;

            EventBus<TryUpgradeTowerEvent>.Deregister(_tryUpgradeTowerEventBinding);
            EventBus<TrySellTowerEvent>.Deregister(_trySellTowerEventBinding);
        }
    }
}
