using Assets.Game.Enemy;
using UnityEngine;

namespace Assets.Game.Hit
{
    [CreateAssetMenu(fileName = "so_Hit_SingleTargetDamage", menuName = "Hit/Single Target Damage")]
    public class SingleTargetDamageHitDefinition : HitDefinition
    {
        [SerializeField] private int _damage;

        public override void Apply(GameObject target, GameObject instigator, Vector3 hitPoint)
        {
            if (!target.TryGetComponent(out IDamageable damageable))
                return;

            damageable.TakeDamage(_damage);
        }
    }
}
