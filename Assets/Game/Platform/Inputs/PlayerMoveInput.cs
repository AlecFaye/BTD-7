using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Game.Platform.Inputs
{
    /// <summary>
    /// Reads the player's movement input (WASD) from the Player/Move action.
    /// The action is enabled here directly, so it works no matter which action
    /// map a PlayerInput component in the scene has active.
    /// </summary>
    public class PlayerMoveInput : MonoBehaviour
    {
        private const string MoveActionPath = "Player/Move";

        [SerializeField] private InputActionAsset actions;

        private InputAction moveAction;

        /// <summary>Current movement input, each axis in [-1, 1]. Zero when nothing is held.</summary>
        public Vector2 Move => moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;

        private void Awake()
        {
            if (actions == null)
            {
                Debug.LogError($"{nameof(PlayerMoveInput)}: no input actions asset assigned.", this);
                enabled = false;
                return;
            }

            moveAction = actions.FindAction(MoveActionPath, throwIfNotFound: true);
        }

        private void OnEnable()
        {
            moveAction?.Enable();
        }

        private void OnDisable()
        {
            moveAction?.Disable();
        }
    }
}
