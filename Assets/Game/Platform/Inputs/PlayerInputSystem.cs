using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Game.Platform.Inputs
{
    public class PlayerInputSystem : MonoBehaviour
    {
        [SerializeField] private InputActionReference _moveActionReference;

        public event EventHandler<Vector2> OnSelected = delegate { };

        private InputAction _moveAction;

        public Vector2 Move => _moveAction != null ? _moveAction.ReadValue<Vector2>() : Vector2.zero;

        private void Awake()
        {
            PlayerInput playerInput = GetComponent<PlayerInput>();
            if (playerInput == null || playerInput.actions == null)
            {
                Debug.LogError($"{nameof(PlayerInputSystem)}: needs a PlayerInput component with an actions asset on the same GameObject.", this);
                return;
            }

            if (_moveActionReference == null || _moveActionReference.action == null)
            {
                Debug.LogError($"{nameof(PlayerInputSystem)}: no move action assigned.", this);
                return;
            }

            // PlayerInput may use a copy of the actions asset, so look the action up by id in its copy.
            // It also only enables the current map, so the move action is enabled by hand.
            _moveAction = playerInput.actions.FindAction(_moveActionReference.action.id);
        }

        private void OnEnable()
        {
            _moveAction?.Enable();
        }

        private void OnDisable()
        {
            _moveAction?.Disable();
        }

        public void OnSelect(InputAction.CallbackContext context)
        {
            if (context.canceled)
                OnSelected?.Invoke(this, Mouse.current.position.ReadValue());
        }
    }
}
