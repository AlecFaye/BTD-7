using System;
using UnityEngine;

namespace Assets.Game.Core.Selectable
{
    public class Selectable : MonoBehaviour, ISelectable
    {
        public event EventHandler OnSelected = delegate { };
        public event EventHandler OnDeselected = delegate { };

        public void Select()
        {
            OnSelected?.Invoke(this, EventArgs.Empty);
        }

        public void Deselect()
        {
            OnDeselected?.Invoke(this, EventArgs.Empty);
        }
    }
}
