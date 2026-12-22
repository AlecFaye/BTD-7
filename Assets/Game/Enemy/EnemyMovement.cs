using Assets.Game.Core.Movement;
using Assets.Game.Core.Utilities;
using UnityEngine;

namespace Assets.Game.Enemy
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyMovement : MonoBehaviour, IMovable
    {
        [SerializeField] private EnemyDefinition _definition;

        private Rigidbody2D _body;
        private float? _launchSpeed;

        public Vector2 Direction { get; private set; }
        public Vector2 Velocity => _body != null ? _body.linearVelocity : Vector2.zero;
        public Vector2 Position => _body != null ? _body.position : (Vector2)transform.position;
        public float MaxSpeed => _launchSpeed ?? (_definition != null ? _definition.MoveSpeed : 0f);

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _body.freezeRotation = true;

            if (_definition == null)
            {
                Debug.LogError($"{nameof(EnemyMovement)}: no {nameof(EnemyDefinition)} assigned.", this);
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

        // Starts from the body's velocity so pushes from collisions ease out instead of being overwritten or piling up.
        private void FixedUpdate()
        {
            _body.linearVelocity = MovementMath.Accelerate(_body.linearVelocity, Direction * MaxSpeed, _definition.Acceleration, _definition.Deceleration, Time.fixedDeltaTime);
            _body.angularVelocity = 0f;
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
            if (_body != null)
                _body.linearVelocity = velocity;
        }

        public void Stop()
        {
            _launchSpeed = null;
            Direction = Vector2.zero;
            if (_body != null)
            {
                _body.linearVelocity = Vector2.zero;
                _body.angularVelocity = 0f;
            }
        }
    }
}
