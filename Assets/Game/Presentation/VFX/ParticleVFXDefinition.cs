using Assets.Game.Core.Pool;
using UnityEngine;

namespace Assets.Game.Presentation.VFX
{
    [CreateAssetMenu(fileName = "Particle VFX", menuName = "VFX/Particle VFX Definition")]
    public sealed class ParticleVFXDefinition : PoolDefinition
    {
        [Header("Burst")]
        [Tooltip("Particles thrown out each time the effect plays.")]
        [SerializeField, Min(1)] private int _particleCount = 16;

        [Tooltip("Slowest and fastest starting speed, in units per second.")]
        [SerializeField] private Vector2 _speedRange = new(2f, 8f);

        [Tooltip("Most degrees a particle can stray from the direction the effect is played in. 180 sprays all around.")]
        [SerializeField, Range(0f, 180f)] private float _spread = 40f;

        [Tooltip("How quickly particles slow down after being thrown.")]
        [SerializeField, Min(0f)] private float _drag = 8f;

        public int ParticleCount => _particleCount;
        public Vector2 SpeedRange => _speedRange;
        public float Spread => _spread;
        public float Drag => _drag;

        [Header("Particles")]
        [Tooltip("Smallest and largest particle size, in units.")]
        [SerializeField] private Vector2 _sizeRange = new(0.06f, 0.18f);

        [Tooltip("Shortest and longest time a particle stays visible, in seconds.")]
        [SerializeField] private Vector2 _lifetimeRange = new(0.8f, 1.6f);

        [SerializeField] private Gradient _colourOverLifetime = new();

        public Vector2 SizeRange => _sizeRange;
        public Vector2 LifetimeRange => _lifetimeRange;
        public Gradient ColourOverLifetime => _colourOverLifetime;

        [Header("Rendering")]
        [SerializeField] private Material _material;

        [Tooltip("Shape of each particle. Leave empty for squares.")]
        [SerializeField] private Sprite _sprite;

        [SerializeField] private string _sortingLayerName = "Default";
        [SerializeField] private int _sortingOrder;

        public Material Material => _material;
        public Sprite Sprite => _sprite;
        public string SortingLayerName => _sortingLayerName;
        public int SortingOrder => _sortingOrder;

        protected override void OnValidate()
        {
            base.OnValidate();

            if (_speedRange.y < _speedRange.x) _speedRange.y = _speedRange.x;
            if (_sizeRange.y < _sizeRange.x) _sizeRange.y = _sizeRange.x;
            if (_lifetimeRange.y < _lifetimeRange.x) _lifetimeRange.y = _lifetimeRange.x;
        }
    }
}
