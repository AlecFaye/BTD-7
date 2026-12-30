using UnityEngine;

namespace Assets.Game.Enemy
{
    [CreateAssetMenu(fileName = "so_Enemy", menuName = "Enemy/Enemy Definition")]
    public class EnemyDefinition : ScriptableObject
    {
        [Header("UI")]
        [SerializeField] private string _displayName;

        public string DisplayName => _displayName;

        [Header("Health")]
        [Tooltip("Hit points it starts with.")]
        [SerializeField, Min(1)] private int _maxHealth = 10;

        public int MaxHealth => _maxHealth;

        [Header("Movement")]
        [Tooltip("Top speed in units per second.")]
        [SerializeField, Min(0f)] private float _moveSpeed = 1.5f;

        [Tooltip("How fast it speeds up and turns, in units per second squared. 0 means it reaches full speed instantly.")]
        [SerializeField, Min(0f)] private float _acceleration = 10f;

        [Tooltip("How fast it slows down with no direction, in units per second squared. 0 means it stops instantly.")]
        [SerializeField, Min(0f)] private float _deceleration = 10f;

        public float MoveSpeed => _moveSpeed;
        public float Acceleration => _acceleration;
        public float Deceleration => _deceleration;

        [Header("Sight")]
        [Tooltip("Chases the player while they are within this many units. Otherwise it heads for its final target.")]
        [SerializeField, Min(0f)] private float _sightRange = 4f;

        public float SightRange => _sightRange;

        [Header("Attack")]
        [Tooltip("Hit points the player loses each time a melee or slam attack hits them. Ranged attacks use the damage of their projectile instead.")]
        [SerializeField, Min(0)] private int _attackDamage = 1;

        [Tooltip("How far the attack reaches past the edge of the enemy's collider, in units.")]
        [SerializeField, Min(0f)] private float _attackRange = 0.2f;

        [Tooltip("Seconds between attacks, counted from when the attack starts. It chases or idles in between.")]
        [SerializeField, Min(0f)] private float _attackCooldown = 2f;

        [Tooltip("Seconds it stays in the Attack state each time it attacks.")]
        [SerializeField, Min(0f)] private float _attackDuration = 0.4f;

        [Tooltip("Keeps chasing the player during an attack instead of standing still.")]
        [SerializeField] private bool _canMoveWhileAttacking;

        public int AttackDamage => _attackDamage;
        public float AttackRange => _attackRange;
        public float AttackCooldown => _attackCooldown;
        public float AttackDuration => _attackDuration;
        public bool CanMoveWhileAttacking => _canMoveWhileAttacking;

        [Header("Displacement")]
        [Tooltip("Seconds it moves away from the player after being hit, before it chases again.")]
        [SerializeField, Min(0f)] private float _displacedDuration = 0.4f;

        [Tooltip("Speed it is pushed away at while displaced, in units per second.")]
        [SerializeField, Min(0f)] private float _displaceSpeed = 4f;

        [Tooltip("Most degrees the push direction can turn left or right at random. 0 pushes straight away from the player.")]
        [SerializeField, Range(0f, 180f)] private float _displaceAngleVariance = 5f;

        [Tooltip("How much of the push is ignored. 0 takes the full push, 1 can't be knocked back at all.")]
        [SerializeField, Range(0f, 1f)] private float _knockbackResistance;

        public float DisplacedDuration => _displacedDuration;
        public float DisplaceSpeed => _displaceSpeed;
        public float DisplaceAngleVariance => _displaceAngleVariance;
        public float KnockbackResistance => _knockbackResistance;
    }
}
