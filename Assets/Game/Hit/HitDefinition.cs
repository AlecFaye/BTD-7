using UnityEngine;

namespace Assets.Game.Hit
{
    public abstract class HitDefinition : ScriptableObject
    {
        public abstract void Apply(GameObject target, GameObject instigator, Vector3 hitPoint);
    }
}
