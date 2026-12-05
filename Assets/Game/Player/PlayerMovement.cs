using UnityEngine;

namespace Assets.Game.Player
{
    /// <summary>
    /// Top-down 2D movement. Moves the Rigidbody2D in the direction it is given.
    /// Knows nothing about input, so anything (player input, AI, cutscenes) can drive it.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [Tooltip("Movement speed in units per second.")]
        [SerializeField, Min(0f)] private float moveSpeed = 5f;

        private Rigidbody2D body;
        private Vector2 direction;

        public float MoveSpeed
        {
            get => moveSpeed;
            set => moveSpeed = Mathf.Max(0f, value);
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
        }

        /// <summary>Sets the direction to move in. Longer than 1 is clamped, so diagonals are not faster.</summary>
        public void SetDirection(Vector2 direction)
        {
            this.direction = Vector2.ClampMagnitude(direction, 1f);
        }

        private void FixedUpdate()
        {
            body.linearVelocity = direction * moveSpeed;
        }
    }
}
