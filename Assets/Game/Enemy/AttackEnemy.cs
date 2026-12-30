using Assets.Game.Core.Movement;
using UnityEngine;

namespace Assets.Game.Enemy
{
    public class AttackEnemy
    {
        private readonly IMovable _movement;
        private readonly ChaseEnemy _chaseEnemy;
        private readonly EnemyAttack _attack;

        public AttackEnemy(IMovable movement, ChaseEnemy chaseEnemy, EnemyAttack attack)
        {
            _movement = movement;
            _chaseEnemy = chaseEnemy;
            _attack = attack;
        }

        public void Attack(Transform player, bool canMove)
        {
            _attack.TryAttack();

            if (canMove)
                _chaseEnemy.Chase(player);
            else
                _movement.Stop();
        }
    }
}
