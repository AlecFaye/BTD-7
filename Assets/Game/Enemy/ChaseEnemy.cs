using Assets.Game.Core.Movement;
using UnityEngine;

namespace Assets.Game.Enemy
{
    public class ChaseEnemy
    {
        private readonly IMovable _movement;
        private readonly EnemyPathfinder _pathfinder;

        public ChaseEnemy(IMovable movement, EnemyPathfinder pathfinder)
        {
            _movement = movement;
            _pathfinder = pathfinder;
        }

        public void Chase(Transform player)
        {
            _pathfinder.SetTarget(player);
            _movement.SetDirection(_pathfinder.DesiredDirection);
        }
    }
}
