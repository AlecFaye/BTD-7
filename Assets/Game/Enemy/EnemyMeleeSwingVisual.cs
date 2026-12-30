using Assets.Game.Presentation.VFX;
using UnityEngine;

namespace Assets.Game.Enemy
{
    public class EnemyMeleeSwingVisual : MeleeSwingVisual
    {
        [Tooltip("Leave empty to use the EnemyMeleeAttack on this object or a parent.")]
        [SerializeField] private EnemyMeleeAttack _meleeAttack;

        protected override void Awake()
        {
            base.Awake();

            if (_meleeAttack == null)
                _meleeAttack = GetComponentInParent<EnemyMeleeAttack>();

            if (_meleeAttack == null)
            {
                Debug.LogError($"{nameof(EnemyMeleeSwingVisual)}: needs an {nameof(EnemyMeleeAttack)} on this object or a parent.", this);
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
