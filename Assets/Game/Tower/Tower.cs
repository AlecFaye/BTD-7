using Assets.Game.Core.Selectable;
using System;
using UnityEngine;

namespace Assets.Game.Tower
{
    public class Tower : MonoBehaviour
    {
        public event EventHandler OnSelected = delegate { };
        public event EventHandler OnDeselected = delegate { };

        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField] private Selectable _selectable;

        public SpriteRenderer SpriteRenderer => _spriteRenderer;

        private void OnEnable()
        {
            _selectable.OnSelected += Selectable_OnSelected;
            _selectable.OnDeselected += Selectable_OnDeselected;
        }

        private void OnDisable()
        {
            _selectable.OnSelected -= Selectable_OnSelected;
            _selectable.OnDeselected -= Selectable_OnDeselected;
        }

        private void Selectable_OnSelected(object sender, EventArgs e)
        {
            OnSelected?.Invoke(this, EventArgs.Empty);
        }

        private void Selectable_OnDeselected(object sender, EventArgs e)
        {
            OnDeselected?.Invoke(this, EventArgs.Empty);
        }
    }
}
