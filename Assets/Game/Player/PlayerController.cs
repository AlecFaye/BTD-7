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
        [SerializeField] private PlayerMeleeAttack _meleeAttack;

        [Tooltip("Camera used to turn the mouse position into a world position. Leave empty to use the main camera.")]
        [SerializeField] private Camera _aimCamera;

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

            if (_meleeAttack != null && input.AttackPressed)
            {
                _meleeAttack.TryAttack(GetAimDirection());
            }
        }

        private Vector2 GetAimDirection()
        {
            Camera aimCamera = _aimCamera != null ? _aimCamera : Camera.main;
            if (aimCamera == null)
                return Vector2.zero;

            Vector2 pointerWorld = aimCamera.ScreenToWorldPoint(input.PointerScreenPosition);
            return pointerWorld - (Vector2)transform.position;
        }
    }
}
