using Assets.Game.Core.Movement;
using Assets.Game.Core.ResourceSystems;
using Assets.Game.Core.Utilities;
using Assets.Game.Player;
using UnityEngine;

namespace Assets.Game.Enemy
{
    public class EnemyController : MonoBehaviour, IDamageable
    {
        [SerializeField] private EnemyDefinition _definition;

        [Tooltip("Leave empty to chase the player in the scene.")]
        [SerializeField] private Transform _target;

        [Tooltip("Stops moving once this close to the target, in units.")]
        [SerializeField, Min(0f)] private float _stoppingDistance = 0.5f;

        public EnemyDefinition Definition => _definition;
        public EnemyState State { get; private set; } = EnemyState.Chase;

        private IMovable _movement;
        private DisplaceEnemy _displaceEnemy;
        private EnemyBleedVisual _bleedVisual;
        private EnemyDeathVisual _deathVisual;
        private EnemyHealthBar _healthBar;
        private float _displacedTimer;
        private IntResourceSystem _health;

        private bool IsDead => _health == null || _health.Current <= 0;

        private void Awake()
        {
            _movement = GetComponent<IMovable>();
            _displaceEnemy = GetComponent<DisplaceEnemy>();
            _bleedVisual = GetComponentInChildren<EnemyBleedVisual>();
            _deathVisual = GetComponentInChildren<EnemyDeathVisual>();
            _healthBar = GetComponentInChildren<EnemyHealthBar>();

            if (_movement == null)
                Debug.LogWarning($"{nameof(EnemyController)}: no {nameof(IMovable)} found on this object, so it won't move.", this);

            if (_definition == null)
                Debug.LogWarning($"{nameof(EnemyController)}: no {nameof(EnemyDefinition)} assigned, so it has 1 health and displacement won't last.", this);
        }

        private void Start()
        {
            if (_target == null)
            {
                PlayerController player = FindAnyObjectByType<PlayerController>();
                if (player != null)
                    _target = player.transform;
            }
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
            State = EnemyState.Chase;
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

                State = EnemyState.Chase;
            }

            _movement.SetDirection(GetDirectionToTarget());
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

        private Vector2 GetDirectionToTarget()
        {
            if (_target == null)
                return Vector2.zero;

            Vector2 toTarget = (Vector2)_target.position - _movement.Position;
            return toTarget.sqrMagnitude > _stoppingDistance * _stoppingDistance ? toTarget.normalized : Vector2.zero;
        }
    }
}
