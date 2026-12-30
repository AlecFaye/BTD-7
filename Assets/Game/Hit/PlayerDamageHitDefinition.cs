using Assets.Game.Player;
using UnityEngine;

namespace Assets.Game.Hit
{
    [CreateAssetMenu(fileName = "so_Hit_PlayerDamage", menuName = "Hit/Player Damage")]
    public class PlayerDamageHitDefinition : HitDefinition
    {
        [SerializeField, Min(0)] private int _damage = 1;

        public override void Apply(GameObject target, GameObject instigator, Vector3 hitPoint)
        {
            if (target.TryGetComponent(out PlayerHealth player))
                player.TakeDamage(_damage);
        }
    }
}
