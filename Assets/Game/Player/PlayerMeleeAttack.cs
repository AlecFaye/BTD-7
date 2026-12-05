using System;
using UnityEngine;

namespace Assets.Game.Player
{
    public class PlayerMeleeAttack : MonoBehaviour
    {
        [SerializeField] private PlayerDefinition _definition;

        public event EventHandler<Vector2> OnAttacked = delegate { };

        private Vector2 _attackDirection = Vector2.right;
        private float _cooldownTimer;
        private float _hitboxTimer;

        public bool CanAttack => enabled && _cooldownTimer <= 0f;
        public bool IsHitboxActive => _hitboxTimer > 0f;
        public Vector2 HitboxCenter => (Vector2)transform.position + _attackDirection * _definition.HitboxOffset;
        public Vector2 HitboxSize => _definition.HitboxSize;
        public float HitboxAngle => Vector2.SignedAngle(Vector2.right, _attackDirection);

        private void Awake()
        {
            if (_definition == null)
            {
                Debug.LogError($"{nameof(PlayerMeleeAttack)}: no {nameof(PlayerDefinition)} assigned.", this);
                enabled = false;
            }
        }

        private void OnDisable()
        {
            _hitboxTimer = 0f;
        }

        private void Update()
        {
            if (_cooldownTimer > 0f)
                _cooldownTimer -= Time.deltaTime;

            if (_hitboxTimer > 0f)
                _hitboxTimer -= Time.deltaTime;
        }

        public bool TryAttack(Vector2 direction)
        {
            if (!CanAttack)
                return false;

            _attackDirection = direction == Vector2.zero ? Vector2.right : direction.normalized;
            _cooldownTimer = _definition.AttackCooldown;
            _hitboxTimer = _definition.HitboxDuration;

            OnAttacked?.Invoke(this, _attackDirection);
            return true;
        }

        private void OnDrawGizmos()
        {
            if (_definition == null || !IsHitboxActive)
                return;

            Gizmos.color = Color.red;
            Gizmos.matrix = Matrix4x4.TRS(HitboxCenter, Quaternion.Euler(0f, 0f, HitboxAngle), Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero, HitboxSize);
        }
    }
}
