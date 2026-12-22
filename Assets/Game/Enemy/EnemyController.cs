using Assets.Game.Core.Movement;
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
        private float _displacedTimer;

        private void Awake()
        {
            _movement = GetComponent<IMovable>();

            if (_movement == null)
                Debug.LogWarning($"{nameof(EnemyController)}: no {nameof(IMovable)} found on this object, so it won't move.", this);

            if (_definition == null)
                Debug.LogWarning($"{nameof(EnemyController)}: no {nameof(EnemyDefinition)} assigned, so displacement won't last.", this);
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

        public void TakeDamage(int damage)
        {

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
