using Assets.Game.Core.Utilities;
using Assets.Game.Enemy;
using Assets.Game.Projectile;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Game.Tower
{
    public class TowerInstance
    {
        public int Generation { get; private set; }

        // Used to see when to move the troop back to inactive
        // TODO: Change this to see if they are alive
        public bool IsActive => _controller != null && _controller.transform.gameObject.activeSelf; 

        private readonly TowerController _controller; 

        private TowerDefinition _definition;
        private TowerTier _currentTowerTier;
        private int _currentTowerTierIndex = 0;
        private float _shootTimer;

        public TowerInstance(TowerController controller)
        {
            _controller = controller;
        }

        public void Begin(TowerDefinition definition, Vector3 position)
        {
            _definition = definition;
            _currentTowerTierIndex = 0;
            _currentTowerTier = _definition.Tiers[_currentTowerTierIndex];

            Generation++;

            // TODO: Set up inital tower stuff here
            // TODO: Turn on colliders and sprites
            _controller.transform.position = position;
            _controller.transform.gameObject.SetActive(true);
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
                IDamageable damageable = Registry<IDamageable>.Get(GetClosest);
                if (damageable != null)
                {
                    ProjectileManager.Instance.Play(_currentTowerTier.ProjectileDefinition, _controller.transform.position, damageable.GetTransform());
                    _shootTimer = _currentTowerTier.FireRate;
                }
            }

            return IsActive;
        }
        
        public void Stop()
        {
            if (!IsActive)
                return;

            _controller.transform.gameObject.SetActive(false);

            // TODO: Turn off colliders and sprites
        }

        public void ResetForPool()
        {
            if (IsActive)
                _controller.transform.gameObject.SetActive(false);

            _definition = null;
        }

        private IDamageable GetClosest(IEnumerable<IDamageable> candidates)
        {
            IDamageable closest = null;
            float minDistance = float.MaxValue;

            foreach (IDamageable candidate in candidates)
            {
                if (candidate == null) continue;

                float distance = Vector3.Distance(_controller.transform.position, candidate.GetTransform().position);
                if (distance <= _currentTowerTier.Range && distance < minDistance)
                {
                    minDistance = distance;
                    closest = candidate;
                }
            }

            return closest;
        }
    }
}
