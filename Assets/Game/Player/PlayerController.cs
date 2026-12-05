using Assets.Game.Core.Movement;
using Assets.Game.Platform.Inputs;
using UnityEngine;

namespace Assets.Game.Player
{
    public class PlayerController : MonoBehaviour
    {
        [Tooltip("Leave empty to use the PlayerInputSystem in the scene.")]
        [SerializeField] private PlayerInputSystem input;
        [SerializeField] private MovementBehaviour movement;

        private void Awake()
        {
            if (input == null)
            {
                input = FindAnyObjectByType<PlayerInputSystem>();
            }

            if (input == null)
            {
                Debug.LogError($"{nameof(PlayerController)}: no {nameof(PlayerInputSystem)} assigned or found in the scene.", this);
                enabled = false;
            }
        }

        private void Update()
        {
            movement.SetDirection(input.Move);
        }
    }
}
