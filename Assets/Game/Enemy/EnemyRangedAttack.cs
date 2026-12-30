using Assets.Game.Player;
using Assets.Game.Projectile;
using UnityEngine;

namespace Assets.Game.Enemy
{
    public class EnemyRangedAttack : EnemyAttack
    {
        [Tooltip("Fired at the player. Its hit definitions decide the damage.")]
        [SerializeField] private ProjectileDefinition _projectile;

        public override bool ShouldHoldPosition => IsPlayerInRange();

        protected override void Awake()
        {
            base.Awake();

            if (_projectile == null)
            {
                Debug.LogError($"{nameof(EnemyRangedAttack)}: no {nameof(ProjectileDefinition)} assigned.", this);
                enabled = false;
            }
        }

        protected override void PerformAttack(PlayerHealth player)
        {
            if (ProjectileManager.Instance == null)
            {
                Debug.LogWarning($"{nameof(EnemyRangedAttack)}: no {nameof(ProjectileManager)} in the scene, so it can't shoot.", this);
                return;
            }

            ProjectileManager.Instance.Play(_projectile, transform.position, player.transform);
        }
    }
}
