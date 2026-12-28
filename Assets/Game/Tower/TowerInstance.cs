using Assets.Game.Core.Economy;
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

        private const int MAX_TARGETS = 128;
        private const float RETARGET_INTERVAL = 0.1f;
        private const float MOST_AREA = 2f;

        private readonly Tower _tower;
        private readonly Vector3[] _targetPositions = new Vector3[MAX_TARGETS];
        private readonly IDamageable[] _targets = new IDamageable[MAX_TARGETS];

        private TowerDefinition _definition;
        private TowerTier _currentTowerTier;
        private int _currentTowerTierIndex = 0;
        private TargetingStrategyType _currentTargetingStrategy;

        private float _shootTimer;
        private float _nextRetargetTimer;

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
            _currentTargetingStrategy = _definition.DefaultTargetingStrategyType;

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
            _nextRetargetTimer -= deltaTime;

            if (_shootTimer <= 0 && _nextRetargetTimer <= 0)
            {
                IDamageable damageable = Registry<IDamageable>.Get(GetSelectionStrategy(_currentTargetingStrategy));
                if (damageable != null)
                {
                    ProjectileManager.Instance.Play(_currentTowerTier.ProjectileDefinition, _tower.transform.position, damageable.GetTransform());
                    _shootTimer = _currentTowerTier.FireRate;
                    _nextRetargetTimer = 0;
                }
                else
                {
                    _nextRetargetTimer = RETARGET_INTERVAL;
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

            bool hasUpgrade = _definition.HasNextTier(_currentTowerTierIndex);
            TowerTier nextTier = hasUpgrade ? _definition.Tiers[_currentTowerTierIndex + 1] : _currentTowerTier;
            int upgradeCost = hasUpgrade ? nextTier.UpgradeCost : 0;

            EventBus<SelectTowerEvent>.Raise(new()
            {
                Name = _currentTowerTier.TierName,
                Range = _currentTowerTier.Range,
                Damage = _currentTowerTier.Damage,
                FireRate = _currentTowerTier.FireRate,
                CurrentTargetingStrategy = _currentTargetingStrategy,
                AvailableTargetingStrategyList = _definition.AvailableTargetingStategies,
                HasUpgrade = hasUpgrade,
                IsUpgradeable = hasUpgrade && MoneyManager.Instance.CanAfford(upgradeCost),
                UpgradeCost = upgradeCost,
                NextName = nextTier.TierName,
                NextDamage = nextTier.Damage,
                NextRange = nextTier.Range,
                NextFireRate = nextTier.FireRate,
                IsSellable = true,
                SellPrice = GetSellPrice(),
                TotalSpent = GetTotalSpent(),
                RefundRatio = _currentTowerTier.RefundRatio,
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

            TowerTier nextTier = _definition.Tiers[_currentTowerTierIndex + 1];
            if (!MoneyManager.Instance.TrySpend(nextTier.UpgradeCost))
                return;

            _currentTowerTierIndex++;
            _currentTowerTier = _definition.Tiers[_currentTowerTierIndex];

            // TODO: Upgrade tower visuals

            EventBus<UpgradeTowerSuccessEvent>.Raise(new());
        }

        private void HandleTrySellTowerEvent(TrySellTowerEvent e)
        {
            int sellPrice = GetSellPrice();

            Stop();
            MoneyManager.Instance.Add(sellPrice);

            EventBus<SellTowerSuccessEvent>.Raise(new());
        }

        private void HandleSetTargetStrategyEvent(SetTargetingStrategyEvent e)
        {
            _currentTargetingStrategy = e.TargetingStrategy;
        }

        #endregion

        #region Economy

        private int GetTotalSpent()
        {
            int total = 0;
            for (int tierIndex = 0; tierIndex <= _currentTowerTierIndex; tierIndex++)
                total += _definition.Tiers[tierIndex].UpgradeCost;

            return total;
        }

        private int GetSellPrice()
        {
            return Mathf.FloorToInt(GetTotalSpent() * _currentTowerTier.RefundRatio);
        }

        #endregion

        #region Targeting Strategies

        private SelectionStrategy<IDamageable> GetSelectionStrategy(TargetingStrategyType targetingStrategyType)
        {
            return targetingStrategyType switch
            {
                TargetingStrategyType.Closest => GetClosest,
                TargetingStrategyType.Farthest => GetFarthest,
                TargetingStrategyType.Most => GetMost,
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

        private IDamageable GetMost(IEnumerable<IDamageable> candidates)
        {
            int currentCount = 0;
            int bestIndex = -1;
            int bestCount = 0;

            // Gather enemies in range
            foreach (IDamageable candidate in candidates)
            {
                if (currentCount > MAX_TARGETS)
                    break;

                Vector3 candidatePosition = candidate.GetTransform().position;
                if (Vector3.Distance(candidatePosition, _tower.transform.position) <= _currentTowerTier.Range)
                {
                    _targetPositions[currentCount] = candidatePosition;
                    _targets[currentCount] = candidate;
                    currentCount++;
                }
            }
            
            // For each enemy, count how many enemies are within the radius
            for (int i = 0; i < currentCount; i++)
            {
                int count = 0;
                for (int j = 0; j < currentCount; j++)
                {
                    if (Vector3.Distance(_targetPositions[i], _targetPositions[j]) <= MOST_AREA)
                        count++;
                }

                if (count > bestCount)
                {
                    bestCount = count;
                    bestIndex = i;
                }
            }

            if (bestIndex != -1)
                return _targets[bestIndex];

            return null;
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
