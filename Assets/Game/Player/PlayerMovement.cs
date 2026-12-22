using Assets.Game.Core.Movement;
using Assets.Game.Core.Utilities;
using UnityEngine;

namespace Assets.Game.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour, IMovable
    {
        [SerializeField] private PlayerDefinition _definition;

        private Rigidbody2D _body;
        private float? _launchSpeed;

        public Vector2 Direction { get; private set; }
        public Vector2 Velocity { get; private set; }
        public Vector2 Position => transform.position;
        public float MaxSpeed => _launchSpeed ?? (_definition != null ? _definition.MoveSpeed : 0f);

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();

            if (_definition == null)
            {
                Debug.LogError($"{nameof(PlayerMovement)}: no {nameof(PlayerDefinition)} assigned.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            Registry<IMovable>.TryAdd(this);
        }

        private void OnDisable()
        {
            Registry<IMovable>.Remove(this);
            Stop();
        }

        private void FixedUpdate()
        {
            Velocity = MovementMath.Accelerate(Velocity, Direction * MaxSpeed, _definition.Acceleration, _definition.Deceleration, Time.fixedDeltaTime);
            _body.linearVelocity = Velocity;
        }

        public void SetDirection(Vector2 direction)
        {
            _launchSpeed = null;
            Direction = Vector2.ClampMagnitude(direction, 1f);
        }

        public void Launch(Vector2 velocity)
        {
            _launchSpeed = velocity.magnitude;
            Direction = velocity.normalized;
            Velocity = velocity;
            if (_body != null)
                _body.linearVelocity = velocity;
        }

        public void Stop()
        {
            _launchSpeed = null;
            Direction = Vector2.zero;
            Velocity = Vector2.zero;
            if (_body != null)
                _body.linearVelocity = Vector2.zero;
        }
    }
}
