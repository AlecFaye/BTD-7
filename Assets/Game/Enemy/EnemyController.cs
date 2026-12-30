using Assets.Game.Core.Movement;
using Assets.Game.Core.ResourceSystems;
using Assets.Game.Core.Utilities;
using Assets.Game.Player;
using UnityEngine;
using UnityEngine.Serialization;

namespace Assets.Game.Enemy
{
    public class EnemyController : MonoBehaviour, IDamageable
    {
        [SerializeField] private EnemyDefinition _definition;

        [Tooltip("Where it heads while the player is out of sight. Leave empty to stand still until it sees the player.")]
        [FormerlySerializedAs("_target")]
        [SerializeField] private Transform _finalTarget;

        [Tooltip("Stops moving once this close to the target, in units.")]
        [SerializeField, Min(0f)] private float _stoppingDistance = 0.5f;

        public EnemyDefinition Definition => _definition;
        public EnemyState State { get; private set; } = EnemyState.Idle;

        private IMovable _movement;
        private EnemyPathfinder _pathfinder;
        private DisplaceEnemy _displaceEnemy;
        private EnemyBleedVisual _bleedVisual;
        private EnemyDeathVisual _deathVisual;
        private EnemyHealthBar _healthBar;
        private Transform _player;
        private Transform _currentTarget;
        private float _displacedTimer;
        private IntResourceSystem _health;

        private float MoveSpeed => _definition != null ? _definition.MoveSpeed : 0f;
        private float SightRange => _definition != null ? _definition.SightRange : 0f;
        private bool IsDead => _health == null || _health.Current <= 0;

        private void Awake()
        {
            _movement = GetComponent<IMovable>();
            _pathfinder = GetComponentInChildren<EnemyPathfinder>();
            _displaceEnemy = GetComponent<DisplaceEnemy>();
            _bleedVisual = GetComponentInChildren<EnemyBleedVisual>();
            _deathVisual = GetComponentInChildren<EnemyDeathVisual>();
            _healthBar = GetComponentInChildren<EnemyHealthBar>();

            if (_movement == null)
                Debug.LogWarning($"{nameof(EnemyController)}: no {nameof(IMovable)} found on this object, so it won't move.", this);

            if (_pathfinder == null)
                Debug.LogWarning($"{nameof(EnemyController)}: no {nameof(EnemyPathfinder)} found on a child object, so it can't follow a path.", this);

            if (_definition == null)
                Debug.LogWarning($"{nameof(EnemyController)}: no {nameof(EnemyDefinition)} assigned, so it has 1 health and displacement won't last.", this);
        }

        private void Start()
        {
            PlayerController player = FindAnyObjectByType<PlayerController>();
            if (player != null)
                _player = player.transform;

            if (_pathfinder != null)
                _pathfinder.Configure(MoveSpeed, _stoppingDistance);
        }

        private void OnEnable()
        {
            _health = new IntResourceSystem(_definition != null ? _definition.MaxHealth : 1);
            if (_healthBar != null)
                _healthBar.Bind(_health);

            Registry<IDamageable>.TryAdd(this);
        }

        private void OnDisable()
        {
            Registry<IDamageable>.Remove(this);
            _displacedTimer = 0f;
            State = EnemyState.Idle;
        }

        private void Update()
        {
            if (_movement == null)
                return;

            if (State == EnemyState.Displaced)
            {
                _displacedTimer -= Time.deltaTime;
                if (_displacedTimer > 0f)
                    return;
            }

            UpdateTarget();
            _movement.SetDirection(GetPathDirection());
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, SightRange);
        }

        public void SetFinalTarget(Transform finalTarget)
        {
            _finalTarget = finalTarget;
        }

        public void StartDisplaced()
        {
            _displacedTimer = _definition != null ? _definition.DisplacedDuration : 0f;
            State = EnemyState.Displaced;
        }

        public void TakeDamage(int damage, Vector2? knockbackSource = null)
        {
            HandleDamage(damage, knockbackSource);
        }

        private void HandleDamage(int damage, Vector2? knockbackSource)
        {
            if (IsDead || damage <= 0)
                return;

            _health.TryWithdraw(Mathf.Min(damage, _health.Current));

            if (knockbackSource.HasValue)
            {
                if (_bleedVisual != null)
                    _bleedVisual.Bleed((Vector2)transform.position - knockbackSource.Value);

                if (_displaceEnemy != null)
                    _displaceEnemy.Displace(knockbackSource.Value);
            }

            if (IsDead)
                Die();
        }

        private void Die()
        {
            if (_deathVisual != null)
                _deathVisual.PlayDeath();

            // Deactivated rather than destroyed, because projectiles in flight still read this transform.
            gameObject.SetActive(false);
        }

        public Transform GetTransform() => transform;

        private void UpdateTarget()
        {
            bool canSeePlayer = CanSeePlayer();
            State = canSeePlayer ? EnemyState.Chase : EnemyState.Idle;
            _currentTarget = canSeePlayer ? _player : _finalTarget;

            if (_pathfinder != null)
                _pathfinder.SetTarget(_currentTarget);
        }

        private bool CanSeePlayer()
        {
            if (_player == null || !_player.gameObject.activeInHierarchy)
                return false;

            Vector2 toPlayer = (Vector2)_player.position - _movement.Position;
            return toPlayer.sqrMagnitude <= SightRange * SightRange;
        }

        private Vector2 GetPathDirection()
        {
            if (_currentTarget == null || _pathfinder == null || MoveSpeed <= 0f)
                return Vector2.zero;

            return _pathfinder.DesiredVelocity / MoveSpeed;
        }
    }
}
