using Assets.Game.Player;

namespace Assets.Game.Enemy
{
    public class EnemyMeleeAttack : EnemyAttack
    {
        protected override void PerformAttack(PlayerHealth player)
        {
            player.TakeDamage(Definition.AttackDamage);
        }
    }
}
