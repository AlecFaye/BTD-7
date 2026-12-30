using Assets.Game.Presentation.VFX;
using UnityEngine;

namespace Assets.Game.Player
{
    public class PlayerMeleeSwingVisual : MeleeSwingVisual
    {
        [Tooltip("Leave empty to use the PlayerMeleeAttack on this object or a parent.")]
        [SerializeField] private PlayerMeleeAttack _meleeAttack;

        protected override void Awake()
        {
            base.Awake();

            if (_meleeAttack == null)
                _meleeAttack = GetComponentInParent<PlayerMeleeAttack>();

            if (_meleeAttack == null)
            {
                Debug.LogError($"{nameof(PlayerMeleeSwingVisual)}: needs a {nameof(PlayerMeleeAttack)} on this object or a parent.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (_meleeAttack != null)
                _meleeAttack.OnAttacked += MeleeAttack_OnAttacked;
        }

        protected override void OnDisable()
        {
            if (_meleeAttack != null)
                _meleeAttack.OnAttacked -= MeleeAttack_OnAttacked;

            base.OnDisable();
        }

        private void MeleeAttack_OnAttacked(object sender, Vector2 direction)
        {
            Swing(direction, _meleeAttack.Reach);
        }
    }
}
