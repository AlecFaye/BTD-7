using Assets.Game.Player;
using UnityEngine;

namespace Assets.Game.Enemy
{
    [RequireComponent(typeof(Collider2D))]
    public class EnemyAttack : MonoBehaviour
    {
        [SerializeField] private EnemyDefinition _definition;

        private Collider2D _bodyCollider;
        private PlayerHealth _player;
        private Collider2D _playerCollider;
        private float _nextAttackTime;

        private void Awake()
        {
            _bodyCollider = GetComponent<Collider2D>();

            if (_definition == null)
            {
                Debug.LogError($"{nameof(EnemyAttack)}: no {nameof(EnemyDefinition)} assigned.", this);
                enabled = false;
            }
        }

        private void Start()
        {
            _player = FindAnyObjectByType<PlayerHealth>();
            if (_player != null)
                _playerCollider = _player.GetComponent<Collider2D>();
        }

        private void Update()
        {
            if (Time.time < _nextAttackTime || !IsPlayerInRange())
                return;

            _player.TakeDamage(_definition.AttackDamage);
            _nextAttackTime = Time.time + _definition.AttackCooldown;
        }

        private void OnDrawGizmosSelected()
        {
            if (_definition == null || !TryGetComponent(out Collider2D bodyCollider))
                return;

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(bodyCollider.bounds.center, bodyCollider.bounds.extents.x + _definition.AttackRange);
        }

        private bool IsPlayerInRange()
        {
            if (_playerCollider == null || !_playerCollider.isActiveAndEnabled)
                return false;

            ColliderDistance2D gap = _bodyCollider.Distance(_playerCollider);
            return gap.isValid && gap.distance <= _definition.AttackRange;
        }
    }
}
