using UnityEngine;

namespace Assets.Game.Core.Movement
{
    public interface IMovable
    {
        public Vector2 Direction { get; }
        public Vector2 Velocity { get; }
        public Vector2 Position { get; }
        public float MaxSpeed { get; }

        public void SetDirection(Vector2 direction);
        public void Launch(Vector2 velocity);
        public void Stop();
    }
}
