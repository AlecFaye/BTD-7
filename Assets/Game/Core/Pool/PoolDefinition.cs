using UnityEngine;

namespace Assets.Game.Core.Pool
{
    public enum OverflowPolicy
    {
        RecycleOldest,
        DropNew,
    }

    public class PoolDefinition : ScriptableObject
    {

        [Header("Pool")]
        [SerializeField, Min(0)] private int _prewarm = 8;
        [SerializeField, Min(1)] private int _maxInstances = 256;
        [SerializeField] private OverflowPolicy _overflow = OverflowPolicy.RecycleOldest;

        public int Prewarm => _prewarm;
        public int MaxInstances => _maxInstances;
        public OverflowPolicy Overflow => _overflow;

        protected virtual void OnValidate()
        {
            if (_maxInstances < 1) _maxInstances = 1;
            if (_prewarm > _maxInstances) _prewarm = _maxInstances;
        }
    }
}
