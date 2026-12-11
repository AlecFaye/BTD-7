using Assets.Game.Core.Pool;
using Assets.Game.Hit;
using UnityEngine;

namespace Assets.Game.Projectile
{
    [CreateAssetMenu(fileName = "so_Projectile", menuName = "Projectile/Projectile Definition")]
    public class ProjectileDefinition : PoolDefinition
    {
        [Header("Projectile")]
        [SerializeField] private string _displayName;
        [SerializeField] private ProjectileController _prefab;
        [SerializeField] private float _maxMoveSpeed;
        [SerializeField] private float _maxHeight;
        [SerializeField] private HitDefinition[] _hitDefinitions;

        public string DisplayName => _displayName;
        public ProjectileController Prefab => _prefab;
        public float MaxMoveSpeed => _maxMoveSpeed;
        public float MaxHeight => _maxHeight;
        public HitDefinition[] HitDefinitions => _hitDefinitions;

        [Header("Movement")]
        [SerializeField] private AnimationCurve _trajectoryAnimationCurve;
        [SerializeField] private AnimationCurve _axisCorrectionAnimationCurve;
        [SerializeField] private AnimationCurve _projectileSpeedAnimationCurve;

        public AnimationCurve TrajectoryAnimationCurve => _trajectoryAnimationCurve;
        public AnimationCurve AxisCorrectionAnimationCurve => _axisCorrectionAnimationCurve;
        public AnimationCurve ProjectileSpeedAnimationCurve => _projectileSpeedAnimationCurve;
    }
}
