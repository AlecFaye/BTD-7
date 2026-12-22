using Assets.Game.Core.Movement;
using UnityEngine;

namespace Assets.Game.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : Movable
    {
        [SerializeField] private PlayerDefinition _definition;

        public override float MaxSpeed => _definition != null ? _definition.MoveSpeed : 0f;
        protected override float Acceleration => _definition.Acceleration;
        protected override float Deceleration => _definition.Deceleration;

        protected override void Awake()
        {
            base.Awake();

            if (_definition == null)
            {
                Debug.LogError($"{nameof(PlayerMovement)}: no {nameof(PlayerDefinition)} assigned.", this);
                enabled = false;
            }
        }
    }
}
