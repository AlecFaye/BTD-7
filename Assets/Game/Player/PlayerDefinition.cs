using UnityEngine;

namespace Assets.Game.Player
{
    [CreateAssetMenu(fileName = "so_Player", menuName = "Player/Player Definition")]
    public class PlayerDefinition : ScriptableObject
    {
        [Header("UI")]
        [SerializeField] private string _displayName;

        public string DisplayName => _displayName;

        [Header("Health")]
        [Tooltip("Hit points it starts with.")]
        [SerializeField, Min(1)] private int _maxHealth = 10;

        [Tooltip("Hit points regained per second. 0 turns regeneration off.")]
        [SerializeField, Min(0f)] private float _healthRegenPerSecond = 1f;

        [Tooltip("Seconds without taking damage before regeneration starts.")]
        [SerializeField, Min(0f)] private float _healthRegenDelay = 3f;

        public int MaxHealth => _maxHealth;
        public float HealthRegenPerSecond => _healthRegenPerSecond;
        public float HealthRegenDelay => _healthRegenDelay;

        [Header("Aggro")]
        [Tooltip("Most enemies that can chase or attack the player at once. The rest ignore the player until one of them loses aggro or dies.")]
        [SerializeField, Min(0)] private int _maxAggro = 3;

        public int MaxAggro => _maxAggro;

        [Header("Movement")]
        [Tooltip("Top speed in units per second.")]
        [SerializeField, Min(0f)] private float _moveSpeed = 5f;

        [Tooltip("How fast it speeds up and turns, in units per second squared. 0 means it reaches full speed instantly.")]
        [SerializeField, Min(0f)] private float _acceleration = 40f;

        [Tooltip("How fast it slows down with no input, in units per second squared. 0 means it stops instantly.")]
        [SerializeField, Min(0f)] private float _deceleration = 60f;

        public float MoveSpeed => _moveSpeed;
        public float Acceleration => _acceleration;
        public float Deceleration => _deceleration;

        [Header("Melee Attack")]
        [Tooltip("Hit points an enemy loses each time an attack hits it.")]
        [SerializeField, Min(1)] private int _attackDamage = 2;

        [Tooltip("Hitbox size in units. X is how far it reaches forward, Y is how wide it is.")]
        [SerializeField] private Vector2 _hitboxSize = new(1f, 1.5f);

        [Tooltip("Distance from the player's centre to the hitbox's centre, in units.")]
        [SerializeField, Min(0f)] private float _hitboxOffset = 1f;

        [Tooltip("Seconds the hitbox stays active after an attack.")]
        [SerializeField, Min(0f)] private float _hitboxDuration = 0.15f;

        [Tooltip("Seconds between attacks, counted from when the attack starts.")]
        [SerializeField, Min(0f)] private float _attackCooldown = 0.4f;

        public int AttackDamage => _attackDamage;
        public Vector2 HitboxSize => _hitboxSize;
        public float HitboxOffset => _hitboxOffset;
        public float HitboxDuration => _hitboxDuration;
        public float AttackCooldown => _attackCooldown;
    }
}
