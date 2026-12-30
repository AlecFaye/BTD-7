using System;
using Assets.Game.Player;
using UnityEngine;

namespace Assets.Game.Enemy
{
    public abstract class EnemyAttack : MonoBehaviour
    {
        [SerializeField] private EnemyDefinition _definition;

        public event EventHandler<Vector2> OnAttacked = delegate { };

        private Collider2D _bodyCollider;
        private PlayerHealth _player;
        private Collider2D _playerCollider;
        private float _cooldownTimer;
        private float _attackTimer;

        public virtual bool IsAttacking => _attackTimer > 0f;
        public bool CanAttack => enabled && _cooldownTimer <= 0f && IsPlayerInRange();
        public float Reach => _bodyCollider.bounds.extents.x + _definition.AttackRange;

        public virtual bool ShouldHoldPosition => false;
        public virtual bool CanBeInterrupted => true;

        protected EnemyDefinition Definition => _definition;

        protected virtual void Awake()
        {
            _bodyCollider = GetComponentInParent<Collider2D>();

            if (_definition == null || _bodyCollider == null)
            {
                Debug.LogError($"{GetType().Name}: needs an {nameof(EnemyDefinition)}, and a {nameof(Collider2D)} on a parent.", this);
                enabled = false;
            }
        }

        private void Start()
        {
            _player = FindAnyObjectByType<PlayerHealth>();
            if (_player != null)
                _playerCollider = _player.GetComponent<Collider2D>();
        }

        private void OnDisable()
        {
            Cancel();
        }

        protected virtual void Update()
        {
            if (_cooldownTimer > 0f)
                _cooldownTimer -= Time.deltaTime;

            if (_attackTimer > 0f)
                _attackTimer -= Time.deltaTime;
        }

        private void OnDrawGizmosSelected()
        {
            Collider2D bodyCollider = GetComponentInParent<Collider2D>();
            if (_definition == null || bodyCollider == null)
                return;

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(bodyCollider.bounds.center, bodyCollider.bounds.extents.x + _definition.AttackRange);
        }

        public bool TryAttack()
        {
            if (IsAttacking || !CanAttack)
                return false;

            _cooldownTimer = _definition.AttackCooldown;
            _attackTimer = _definition.AttackDuration;

            Vector2 toPlayer = _player.transform.position - transform.position;
            OnAttacked?.Invoke(this, toPlayer == Vector2.zero ? Vector2.right : toPlayer.normalized);
            PerformAttack(_player);
            return true;
        }

        public virtual void Cancel()
        {
            _attackTimer = 0f;
        }

        protected abstract void PerformAttack(PlayerHealth player);

        protected bool IsPlayerInRange()
        {
            if (_playerCollider == null || !_playerCollider.isActiveAndEnabled)
                return false;

            ColliderDistance2D gap = _bodyCollider.Distance(_playerCollider);
            return gap.isValid && gap.distance <= _definition.AttackRange;
        }

        protected bool IsPlayerWithin(Vector2 center, float radius)
        {
            if (_playerCollider == null || !_playerCollider.isActiveAndEnabled)
                return false;

            return Vector2.Distance(_playerCollider.ClosestPoint(center), center) <= radius;
        }
    }
}
