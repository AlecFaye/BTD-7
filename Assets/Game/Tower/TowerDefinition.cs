using UnityEngine;

namespace Assets.Game.Tower
{
    public enum TowerOverflowPolicy
    {
        RecycleOldest,
        DropNew,
    }

    [CreateAssetMenu(fileName = "so_Tower", menuName = "Tower/Tower Definition")]
    public class TowerDefinition : ScriptableObject
    {
        [Header("Prefab")]
        [SerializeField] private TowerController _prefab; // TODO: Replace with a Tower script later to let the TowerInstance configure it

        public TowerController Prefab => _prefab;

        [Header("Cost")]
        [SerializeField, Min(0)] private int _cost;
        [SerializeField, Range(0.1f, 1f)] private float _sellRatio = 0.8f;

        public int Cost => _cost;
        public float SellRatio => _sellRatio;

        [Header("Ranged")]
        [SerializeField, Min(1f)] private float _range = 1;
        [SerializeField, Min(0.1f)] private float _fireRate = 0.1f;

        public float Range => _range;
        public float FireRate => _fireRate;

        [Header("Pool")]
        [SerializeField, Min(0)] private int _prewarm = 8;
        [SerializeField, Min(1)] private int _maxInstances = 256;
        [SerializeField] private TowerOverflowPolicy _overflow = TowerOverflowPolicy.RecycleOldest;

        public int Prewarm => _prewarm;
        public int MaxInstances => _maxInstances;
        public TowerOverflowPolicy Overflow => _overflow;

        private void OnValidate()
        {
            if (_maxInstances < 1) _maxInstances = 1;
            if (_prewarm > _maxInstances) _prewarm = _maxInstances;
        }

        // TODO: Add damage profile
        // TODO: Add upgrade tree
        // TODO: add tags
    }
}
