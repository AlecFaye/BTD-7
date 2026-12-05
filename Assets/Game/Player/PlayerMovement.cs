using Assets.Game.Core.Movement;
using UnityEngine;

namespace Assets.Game.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MovementBehaviour
    {
        [SerializeField] private PlayerDefinition _definition;

        private Rigidbody2D _body;
        private Vector2 _moveVelocity;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();

            if (_definition == null)
            {
                Debug.LogError($"{nameof(PlayerMovement)}: no {nameof(PlayerDefinition)} assigned.", this);
                enabled = false;
            }
        }

        protected override void Move(float deltaTime)
        {
            Vector2 desiredVelocity = Direction * _definition.MoveSpeed;
            float rate = desiredVelocity == Vector2.zero ? _definition.Deceleration : _definition.Acceleration;

            _moveVelocity = rate <= 0f
                ? desiredVelocity
                : Vector2.MoveTowards(_moveVelocity, desiredVelocity, rate * deltaTime);

            _body.linearVelocity = _moveVelocity;
        }
    }
}
