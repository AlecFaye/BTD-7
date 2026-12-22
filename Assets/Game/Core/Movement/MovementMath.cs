using UnityEngine;

namespace Assets.Game.Core.Movement
{
    public static class MovementMath
    {
        public static Vector2 Accelerate(Vector2 velocity, Vector2 desiredVelocity, float acceleration, float deceleration, float deltaTime)
        {
            float rate = desiredVelocity == Vector2.zero ? deceleration : acceleration;

            return rate <= 0f
                ? desiredVelocity
                : Vector2.MoveTowards(velocity, desiredVelocity, rate * deltaTime);
        }
    }
}
