using Assets.Game.Core.Movement;
using Assets.Game.Core.ResourceSystems;
using Assets.Game.Core.Utilities;
using Assets.Game.Player;
using Assets.Game.Presentation.VFX;
using Assets.Game.UI;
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
        private IdleEnemy _idleEnemy;
        private ChaseEnemy _chaseEnemy;
        private AttackEnemy _attackEnemy;
        private EnemyAttack _attack;
        private DisplaceEnemy _displaceEnemy;
        private EnemyBleedVisual _bleedVisual;
        private EnemyDeathVisual _deathVisual;
        private DamageNumberVisual _damageNumberVisual;
        private HealthBar _healthBar;
        private Transform _player;
        private PlayerAggro _playerAggro;
        private bool _hasAggro;
        private float _displacedTimer;
        private IntResourceSystem _health;

        private float MoveSpeed => _definition != null ? _definition.MoveSpeed : 0f;
        private float SightRange => _definition != null ? _definition.SightRange : 0f;
        private bool IsDead => _health == null || _health.Current <= 0;

        private void Awake()
        {
            _movement = GetComponent<IMovable>();
            _pathfinder = GetComponentInChildren<EnemyPathfinder>();
            _idleEnemy = new IdleEnemy(_movement, _pathfinder);
            _chaseEnemy = new ChaseEnemy(_movement, _pathfinder);
            _attack = GetComponentInChildren<EnemyAttack>();
            _attackEnemy = new AttackEnemy(_movement, _chaseEnemy, _attack);
            _displaceEnemy = GetComponent<DisplaceEnemy>();
            _bleedVisual = GetComponentInChildren<EnemyBleedVisual>();
            _deathVisual = GetComponentInChildren<EnemyDeathVisual>();
            _damageNumberVisual = GetComponentInChildren<DamageNumberVisual>();
            _healthBar = GetComponentInChildren<HealthBar>();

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
            {
                _player = player.transform;
                _playerAggro = player.GetComponent<PlayerAggro>();
            }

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
            LoseAggro();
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

            if (_pathfinder == null)
            {
                _movement.Stop();
                return;
            }

            UpdateAggro();
            State = GetNextState();

            switch (State)
            {
                case EnemyState.Attack:
                    _attackEnemy.Attack(_player, _definition != null && _definition.CanMoveWhileAttacking);
                    break;
                case EnemyState.Chase:
                    if (_attack != null && _attack.ShouldHoldPosition)
                        _movement.Stop();
                    else
                        _chaseEnemy.Chase(_player);
                    break;
                default:
                    _idleEnemy.Idle(_finalTarget);
                    break;
            }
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

            if (_attack != null)
                _attack.Cancel();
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

            if (_damageNumberVisual != null)
                _damageNumberVisual.Show(damage);

            if (knockbackSource.HasValue)
            {
                if (_bleedVisual != null)
                    _bleedVisual.Bleed((Vector2)transform.position - knockbackSource.Value);

                if (_displaceEnemy != null && (_attack == null || _attack.CanBeInterrupted))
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

        private EnemyState GetNextState()
        {
            if (_attack != null && (_attack.IsAttacking || (_hasAggro && _attack.CanAttack)))
                return EnemyState.Attack;

            return _hasAggro ? EnemyState.Chase : EnemyState.Idle;
        }

        private void UpdateAggro()
        {
            if (!CanSeePlayer())
                LoseAggro();
            else if (!_hasAggro)
                _hasAggro = _playerAggro == null || _playerAggro.TryTake();
        }

        private void LoseAggro()
        {
            if (_hasAggro && _playerAggro != null)
                _playerAggro.Release();

            _hasAggro = false;
        }

        private bool CanSeePlayer()
        {
            if (_player == null || !_player.gameObject.activeInHierarchy)
                return false;

            Vector2 toPlayer = (Vector2)_player.position - _movement.Position;
            return toPlayer.sqrMagnitude <= SightRange * SightRange;
        }
    }
}
