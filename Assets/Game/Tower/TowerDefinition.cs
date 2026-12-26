using Assets.Game.Core.Pool;
using Assets.Game.Core.Targeting;
using UnityEngine;

namespace Assets.Game.Tower
{
    [CreateAssetMenu(fileName = "so_Tower", menuName = "Tower/Tower Definition")]
    public class TowerDefinition : PoolDefinition
    {
        [Header("Tower")]
        [SerializeField] private Tower _prefab;

        public Tower Prefab => _prefab;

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
        [SerializeField] private TargetingStrategyType[] _availableTargetingStrategies;
        [SerializeField] private TowerTier[] _tiers;

        public TargetingStrategyType DefaultTargetingStrategyType => _defaultTargetingStrategyType;
        public TargetingStrategyType[] AvailableTargetingStategies => _availableTargetingStrategies;
        public TowerTier[] Tiers => _tiers;

        public int PlacementCost => _tiers.Length > 0 ? _tiers[0].UpgradeCost : 0;

        public bool HasNextTier(int current) => current + 1 < _tiers.Length;
    }
}
