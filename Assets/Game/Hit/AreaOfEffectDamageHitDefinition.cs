using Assets.Game.Core.Utilities;
using Assets.Game.Enemy;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Game.Hit
{
    [CreateAssetMenu(fileName = "so_Hit_AreaOfEffectDamage", menuName = "Hit/Area Of Effect Damage")]
    public class AreaOfEffectDamageHitDefinition : HitDefinition
    {
        [SerializeField, Range(1, 1000)] private int _damage = 1;
        [SerializeField, Range(1, 10)] private int _area = 1;

        public override void Apply(GameObject target, GameObject instigator, Vector3 hitPoint)
        {
            // Copied because an enemy that dies leaves the registry while this loops over it.
            List<IDamageable> allDamageables = new(Registry<IDamageable>.All);
            Vector3 targetPosition = target.transform.position;

            foreach (IDamageable damageable in allDamageables)
            {
                if (Vector3.Distance(targetPosition, damageable.GetTransform().position) <= _area)
                    damageable.TakeDamage(_damage);
            }
        }
    }
}
