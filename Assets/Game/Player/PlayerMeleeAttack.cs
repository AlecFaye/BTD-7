using System;
using System.Collections.Generic;
using Assets.Game.Enemy;
using UnityEngine;

namespace Assets.Game.Player
{
    public class PlayerMeleeAttack : MonoBehaviour
    {
        [SerializeField] private PlayerDefinition _definition;

        [Tooltip("Trigger collider used as the attack hitbox. Enabled only while the attack is active.")]
        [SerializeField] private BoxCollider2D _hitbox;

        public event EventHandler<Vector2> OnAttacked = delegate { };

        private Vector2 _attackDirection = Vector2.right;
        private float _cooldownTimer;
        private float _hitboxTimer;

        private readonly HashSet<IDamageable> _hitThisAttack = new();

        public bool CanAttack => enabled && _cooldownTimer <= 0f;
        public bool IsHitboxActive => _hitboxTimer > 0f;
        public Vector2 HitboxCenter => (Vector2)transform.position + _attackDirection * _definition.HitboxOffset;
        public Vector2 HitboxSize => _definition.HitboxSize;
        public float Reach => _definition.HitboxOffset + _definition.HitboxSize.x * 0.5f;
        public float HitboxAngle => Vector2.SignedAngle(Vector2.right, _attackDirection);

        private void Awake()
        {
            if (_definition == null || _hitbox == null)
            {
                Debug.LogError($"{nameof(PlayerMeleeAttack)}: assign the {nameof(PlayerDefinition)} and the hitbox collider.", this);
                enabled = false;
                return;
            }

            _hitbox.isTrigger = true;
            _hitbox.enabled = false;
        }

        private void OnDisable()
        {
            EndAttack();
        }

        private void Update()
        {
            if (_cooldownTimer > 0f)
                _cooldownTimer -= Time.deltaTime;

            if (_hitboxTimer <= 0f)
                return;

            _hitboxTimer -= Time.deltaTime;
            if (_hitboxTimer <= 0f)
                EndAttack();
            else
                PlaceHitbox();
        }

        public bool TryAttack(Vector2 direction)
        {
            if (!CanAttack)
                return false;

            _attackDirection = direction == Vector2.zero ? Vector2.right : direction.normalized;
            _cooldownTimer = _definition.AttackCooldown;
            _hitboxTimer = _definition.HitboxDuration;
            _hitThisAttack.Clear();
            PlaceHitbox();
            _hitbox.enabled = true;

            OnAttacked?.Invoke(this, _attackDirection);
            return true;
        }

        public void Cancel()
        {
            EndAttack();
        }

        private void PlaceHitbox()
        {
            _hitbox.transform.SetPositionAndRotation(HitboxCenter, Quaternion.Euler(0f, 0f, HitboxAngle));
            _hitbox.offset = Vector2.zero;
            _hitbox.size = HitboxSize;
        }

        private void EndAttack()
        {
            _hitboxTimer = 0f;
            if (_hitbox != null)
                _hitbox.enabled = false;
        }

        // Unity also sends a child collider's trigger messages to the object with its Rigidbody2D, which is this one.
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!IsHitboxActive)
                return;

            IDamageable damageable = other.GetComponentInParent<IDamageable>();
            if (damageable != null && _hitThisAttack.Add(damageable))
                DealDamage(damageable);
        }

        private void DealDamage(IDamageable damageable)
        {
            damageable.TakeDamage(_definition.AttackDamage, transform.position);
        }
    }
}
