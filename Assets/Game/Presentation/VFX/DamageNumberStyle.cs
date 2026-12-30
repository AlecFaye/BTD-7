using System;
using UnityEngine;

namespace Assets.Game.Presentation.VFX
{
    [Serializable]
    public sealed class DamageNumberStyle
    {
        [SerializeField] private Color _color = Color.white;

        [Tooltip("Text size. 10 is roughly 1 unit tall.")]
        [SerializeField, Min(0.1f)] private float _fontSize = 4f;

        [Tooltip("Seconds the number stays on screen.")]
        [SerializeField, Min(0.05f)] private float _duration = 0.7f;

        [Tooltip("How far it floats up over its lifetime, in units.")]
        [SerializeField, Min(0f)] private float _riseDistance = 0.5f;

        [Tooltip("Size it pops in at before settling, as a multiple of its normal size.")]
        [SerializeField, Min(1f)] private float _popScale = 1.5f;

        [Tooltip("Most units it can start to the left or right, so quick hits don't overlap.")]
        [SerializeField, Min(0f)] private float _horizontalSpread = 0.2f;

        public Color Color => _color;
        public float FontSize => _fontSize;
        public float Duration => _duration;
        public float RiseDistance => _riseDistance;
        public float PopScale => _popScale;
        public float HorizontalSpread => _horizontalSpread;
    }
}
