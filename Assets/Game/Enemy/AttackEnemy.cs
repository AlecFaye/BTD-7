using Assets.Game.Core.Movement;
using UnityEngine;

namespace Assets.Game.Enemy
{
    public class AttackEnemy
    {
        private readonly IMovable _movement;
        private readonly ChaseEnemy _chaseEnemy;
        private readonly EnemyMeleeAttack _meleeAttack;

        public AttackEnemy(IMovable movement, ChaseEnemy chaseEnemy, EnemyMeleeAttack meleeAttack)
        {
            _movement = movement;
            _chaseEnemy = chaseEnemy;
            _meleeAttack = meleeAttack;
        }

        public void Attack(Transform player, bool canMove)
        {
            _meleeAttack.TryAttack();

            if (canMove)
                _chaseEnemy.Chase(player);
            else
                _movement.Stop();
        }
    }
}
