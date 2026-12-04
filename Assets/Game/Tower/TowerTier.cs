using Assets.Game.Projectile;
using UnityEngine;

namespace Assets.Game.Tower
{
    [System.Serializable]
    public class TowerTier
    {
        [SerializeField] private string _tierName;
        [SerializeField, Min(0)] private int _upgradeCost;
        [SerializeField, Range(0f, 1f)] private float _refundRatio = 0.7f;
        [SerializeField, Min(0.1f)] private float _range = 5f;
        [SerializeField, Min(0.01f)] private float _fireRate = 1f;
        [SerializeField, Min(0)] private float _damage = 10f;
        [SerializeField] private ProjectileDefinition _projectileDefinition;
        [SerializeField] private GameObject _visualPrefab;
        [SerializeField] private AnimatorOverrideController _animatorOverride;

        // TODO: Add ability definitions

        public string TierName => _tierName;
        public int UpgradeCost => _upgradeCost;
        public float RefundRatio => _refundRatio;
        public float Range => _range;
        public float FireRate => _fireRate;
        public float Damage => _damage;
        public ProjectileDefinition ProjectileDefinition => _projectileDefinition;
        public GameObject VisualPrefab => _visualPrefab;
        public AnimatorOverrideController AnimatorOverride => _animatorOverride;
    }
}
