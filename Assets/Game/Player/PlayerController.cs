using System;
using Assets.Game.Core.Movement;
using Assets.Game.Platform.Inputs;
using UnityEngine;
using UnityEngine.Serialization;

namespace Assets.Game.Player
{
    public class PlayerController : MonoBehaviour
    {
        [Tooltip("Leave empty to use the PlayerInputSystem in the scene.")]
        [FormerlySerializedAs("input")]
        [SerializeField] private PlayerInputSystem _input;

        [SerializeField] private PlayerMeleeAttack _meleeAttack;

        [Tooltip("Camera used to turn the mouse position into a world position. Leave empty to use the main camera.")]
        [SerializeField] private Camera _aimCamera;

        public event EventHandler<PlayerState> OnStateChanged = delegate { };

        public PlayerState State { get; private set; } = PlayerState.Idle;

        private IMovable _movement;

        private void Awake()
        {
            _movement = GetComponent<IMovable>();

            if (_input == null)
            {
                _input = FindAnyObjectByType<PlayerInputSystem>();
            }

            if (_input == null || _movement == null)
            {
                Debug.LogError($"{nameof(PlayerController)}: needs a {nameof(PlayerInputSystem)}, and an {nameof(IMovable)} on this object.", this);
                enabled = false;
            }
        }

        private void OnDisable()
        {
            if (_movement != null)
                _movement.Stop();

            SetState(PlayerState.Idle);
        }

        private void Update()
        {
            if (State == PlayerState.Attack && _meleeAttack.IsHitboxActive)
                return;

            if (_input.AttackPressed && TryStartAttack())
                return;

            Vector2 moveInput = _input.Move;
            _movement.SetDirection(moveInput);
            SetState(moveInput != Vector2.zero ? PlayerState.Move : PlayerState.Idle);
        }

        private bool TryStartAttack()
        {
            if (_meleeAttack == null || !_meleeAttack.TryAttack(GetAimDirection()))
                return false;

            _movement.Stop();
            SetState(PlayerState.Attack);
            return true;
        }

        private void SetState(PlayerState state)
        {
            if (State == state)
                return;

            State = state;
            OnStateChanged?.Invoke(this, state);
        }

        private Vector2 GetAimDirection()
        {
            Camera aimCamera = _aimCamera != null ? _aimCamera : Camera.main;
            if (aimCamera == null)
                return Vector2.zero;

            Vector2 pointerWorld = aimCamera.ScreenToWorldPoint(_input.PointerScreenPosition);
            return pointerWorld - (Vector2)transform.position;
        }
    }
}
