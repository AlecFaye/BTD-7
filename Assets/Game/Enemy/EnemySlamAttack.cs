using System;
using Assets.Game.Player;
using UnityEngine;

namespace Assets.Game.Enemy
{
    public class EnemySlamAttack : EnemyAttack
    {
        [Header("Slam")]
        [Tooltip("Seconds the danger zone is shown before the slam lands.")]
        [SerializeField, Min(0.05f)] private float _windUpDuration = 0.9f;

        [Tooltip("Radius of the danger zone, in units. Anything inside it when the slam lands is hit.")]
        [SerializeField, Min(0.1f)] private float _slamRadius = 1.5f;

        [Tooltip("How far in front of the enemy the danger zone is centred, in units.")]
        [SerializeField, Min(0f)] private float _slamOffset = 1f;

        [Header("On hit")]
        [Tooltip("Seconds the player can't move or attack after being hit.")]
        [SerializeField, Min(0f)] private float _stunDuration = 1f;

        [Tooltip("Speed the player is thrown away at, in units per second.")]
        [SerializeField, Min(0f)] private float _knockbackSpeed = 10f;

        [Tooltip("Seconds the player is thrown for. Never lasts longer than the stun.")]
        [SerializeField, Min(0f)] private float _knockbackDuration = 0.2f;

        public event EventHandler OnWindUpStarted = delegate { };
        public event EventHandler OnSlammed = delegate { };
        public event EventHandler OnCancelled = delegate { };

        private PlayerHealth _target;
        private float _windUpTimer;

        public Vector2 SlamCenter { get; private set; }
        public float SlamRadius => _slamRadius;
        public float WindUpDuration => _windUpDuration;
        public bool IsWindingUp => _windUpTimer > 0f;

        public override bool IsAttacking => IsWindingUp || base.IsAttacking;
        public override bool CanBeInterrupted => !IsAttacking;
        public override bool ShouldHoldPosition => IsPlayerInRange();

        protected override void Update()
        {
            base.Update();

            if (!IsWindingUp)
                return;

            _windUpTimer -= Time.deltaTime;
            if (!IsWindingUp)
                Slam();
        }

        public override void Cancel()
        {
            base.Cancel();

            if (!IsWindingUp)
                return;

            _windUpTimer = 0f;
            OnCancelled?.Invoke(this, EventArgs.Empty);
        }

        protected override void PerformAttack(PlayerHealth player)
        {
            _target = player;
            _windUpTimer = _windUpDuration;

            Vector2 toPlayer = player.transform.position - transform.position;
            SlamCenter = (Vector2)transform.position + toPlayer.normalized * _slamOffset;
            OnWindUpStarted?.Invoke(this, EventArgs.Empty);
        }

        private void Slam()
        {
            OnSlammed?.Invoke(this, EventArgs.Empty);

            if (!IsPlayerWithin(SlamCenter, _slamRadius))
                return;

            _target.TakeDamage(Definition.AttackDamage);

            if (_target.TryGetComponent(out PlayerController controller))
                controller.Stun(GetKnockbackDirection() * _knockbackSpeed, _knockbackDuration, _stunDuration);
        }

        private Vector2 GetKnockbackDirection()
        {
            Vector2 away = _target.transform.position - transform.position;
            return away == Vector2.zero ? Vector2.right : away.normalized;
        }
    }
}
