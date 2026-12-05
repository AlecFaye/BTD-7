using Assets.Game.Core.Utilities;
using UnityEngine;

namespace Assets.Game.Core.Movement
{
    public abstract class MovementBehaviour : MonoBehaviour
    {
        public Vector2 Direction { get; private set; }
        public Vector2 Position => transform.position;

        public void SetDirection(Vector2 direction)
        {
            Direction = Vector2.ClampMagnitude(direction, 1f);
        }

        protected abstract void Move(float deltaTime);

        // Overrides must call base.OnEnable() and base.OnDisable().
        protected virtual void OnEnable()
        {
            Registry<MovementBehaviour>.TryAdd(this);
        }

        protected virtual void OnDisable()
        {
            Registry<MovementBehaviour>.Remove(this);
            Direction = Vector2.zero;
        }

        private void FixedUpdate()
        {
            Move(Time.fixedDeltaTime);
        }
    }
}
