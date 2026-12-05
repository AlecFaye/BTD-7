using Assets.Game.Core.Pool;
using Assets.Game.Core.Targeting;
using UnityEngine;

namespace Assets.Game.Tower
{
    [CreateAssetMenu(fileName = "so_Tower", menuName = "Tower/Tower Definition")]
    public class TowerDefinition : PoolDefinition
    {
        [Header("Tower")]
        [SerializeField] private TowerController _prefab;

        public TowerController Prefab => _prefab;

        [Header("UI")]
        [SerializeField] private string _displayName;
        [SerializeField] private Sprite _icon;

        public string DisplayName => _displayName;
        public Sprite Icon => _icon;

        [Header("Animation")]
        [SerializeField] private RuntimeAnimatorController _baseAnimatorController;

        public RuntimeAnimatorController BaseAnimatorController => _baseAnimatorController;

        [Header("Configuration")]
        [SerializeField] private TargetingStrategyType _defaultTargetingStrategyType = TargetingStrategyType.Closest;
        [SerializeField] private TowerTier[] _tiers;

        public TowerTier[] Tiers => _tiers;
        public TargetingStrategyType DefaultTargetingStrategyType => _defaultTargetingStrategyType;

        // TODO: Add damage profile
        // TODO: Add tags

        public bool HasNextTier(int current) => current + 1 < _tiers.Length;
    }
}
