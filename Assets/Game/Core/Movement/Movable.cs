using Assets.Game.Core.Utilities;
using UnityEngine;

namespace Assets.Game.Core.Movement
{
    public abstract class Movable : MonoBehaviour
    {
        private Rigidbody2D _body;

        public Vector2 Direction { get; private set; }
        public Vector2 Velocity { get; protected set; }
        public Vector2 Position => transform.position;
        public bool IsMoving => Velocity != Vector2.zero;

        public abstract float MaxSpeed { get; }
        protected virtual float Acceleration => 0f;
        protected virtual float Deceleration => 0f;

        public void SetDirection(Vector2 direction)
        {
            Direction = Vector2.ClampMagnitude(direction, 1f);
        }

        public void Stop()
        {
            Direction = Vector2.zero;
            Velocity = Vector2.zero;
            ApplyVelocity(0f);
        }

        // Overrides must call base.Awake(), base.OnEnable() and base.OnDisable().
        protected virtual void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
        }

        protected virtual void OnEnable()
        {
            Registry<Movable>.TryAdd(this);
        }

        protected virtual void OnDisable()
        {
            Registry<Movable>.Remove(this);
            Stop();
        }

        protected virtual void Move(float deltaTime)
        {
            Vector2 desiredVelocity = Direction * MaxSpeed;
            float rate = desiredVelocity == Vector2.zero ? Deceleration : Acceleration;

            Velocity = rate <= 0f
                ? desiredVelocity
                : Vector2.MoveTowards(Velocity, desiredVelocity, rate * deltaTime);

            ApplyVelocity(deltaTime);
        }

        protected void ApplyVelocity(float deltaTime)
        {
            if (_body != null)
                _body.linearVelocity = Velocity;
            else
                transform.position += (Vector3)(Velocity * deltaTime);
        }

        private void FixedUpdate()
        {
            Move(Time.fixedDeltaTime);
        }
    }
}
