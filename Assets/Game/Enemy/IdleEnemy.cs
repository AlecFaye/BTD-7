using Assets.Game.Core.Movement;
using UnityEngine;

namespace Assets.Game.Enemy
{
    public class IdleEnemy
    {
        private readonly IMovable _movement;
        private readonly EnemyPathfinder _pathfinder;

        public IdleEnemy(IMovable movement, EnemyPathfinder pathfinder)
        {
            _movement = movement;
            _pathfinder = pathfinder;
        }

        public void Idle(Transform finalTarget)
        {
            _pathfinder.SetTarget(finalTarget);
            _movement.SetDirection(_pathfinder.DesiredDirection);
        }
    }
}
