using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Game.Platform.Inputs
{
    public class PlayerInputSystem : MonoBehaviour
    {
        private const string MoveActionPath = "Player/Move";
        private const string AttackActionPath = "Player/Attack";

        [Tooltip("Leave empty to use Player/Move.")]
        [SerializeField] private InputActionReference _moveActionReference;
        [Tooltip("Leave empty to use Player/Attack.")]
        [SerializeField] private InputActionReference _attackActionReference;

        public event EventHandler<Vector2> OnSelected = delegate { };
        public event EventHandler<Vector2> OnDeselected = delegate { };

        private InputAction _moveAction;
        private InputAction _attackAction;

        public Vector2 Move => _moveAction != null ? _moveAction.ReadValue<Vector2>() : Vector2.zero;
        public bool AttackPressed => _attackAction != null && _attackAction.WasPressedThisFrame();
        public Vector2 PointerScreenPosition => Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;

        private void Awake()
        {
            PlayerInput playerInput = GetComponent<PlayerInput>();
            if (playerInput == null || playerInput.actions == null)
            {
                Debug.LogError($"{nameof(PlayerInputSystem)}: needs a PlayerInput component with an actions asset on the same GameObject.", this);
                return;
            }

            // PlayerInput may use a copy of the actions asset, so look actions up by id in its copy.
            // It also only enables the current map, so these actions are enabled by hand.
            _moveAction = FindAction(playerInput, _moveActionReference, MoveActionPath);
            _attackAction = FindAction(playerInput, _attackActionReference, AttackActionPath);
        }

        private void OnEnable()
        {
            _moveAction?.Enable();
            _attackAction?.Enable();
        }

        private void OnDisable()
        {
            _moveAction?.Disable();
            _attackAction?.Disable();
        }

        public void OnSelect(InputAction.CallbackContext context)
        {
            if (context.canceled)
                OnSelected?.Invoke(this, Mouse.current.position.ReadValue());
        }

        public void OnDeselect(InputAction.CallbackContext context)
        {
            if (context.canceled)
                OnDeselected?.Invoke(this, Mouse.current.position.ReadValue());
        }

        private InputAction FindAction(PlayerInput playerInput, InputActionReference reference, string fallbackPath)
        {
            InputAction action = reference != null && reference.action != null
                ? playerInput.actions.FindAction(reference.action.id)
                : playerInput.actions.FindAction(fallbackPath);

            if (action == null)
                Debug.LogError($"{nameof(PlayerInputSystem)}: no action assigned and none found at '{fallbackPath}'.", this);

            return action;
        }
    }
}
