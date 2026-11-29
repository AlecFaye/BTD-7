using Assets.Game.Core.Pool;
using UnityEngine;

namespace Assets.Game.Tower
{
    [CreateAssetMenu(fileName = "so_Tower", menuName = "Tower/Tower Definition")]
    public class TowerDefinition : PoolDefinition
    {
        [Header("Tower")]
        [SerializeField] private TowerController _prefab;
        [SerializeField] private string _displayName;
        [SerializeField] private Sprite _icon;
        [SerializeField] private RuntimeAnimatorController _baseAnimatorController;
        [SerializeField] private TowerTier[] _tiers;

        public TowerController Prefab => _prefab;
        public string DisplayName => _displayName;
        public Sprite Icon => _icon;
        public RuntimeAnimatorController BaseAnimatorController => _baseAnimatorController;
        public TowerTier[] Tiers => _tiers;

        // TODO: Add damage profile
        // TODO: Add tags

        public bool HasNextTier(int current) => current + 1 < _tiers.Length;
    }
}
