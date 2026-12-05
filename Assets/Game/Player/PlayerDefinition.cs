using UnityEngine;

namespace Assets.Game.Player
{
    [CreateAssetMenu(fileName = "so_Player", menuName = "Player/Player Definition")]
    public class PlayerDefinition : ScriptableObject
    {
        [Header("UI")]
        [SerializeField] private string _displayName;

        public string DisplayName => _displayName;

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
    }
}
