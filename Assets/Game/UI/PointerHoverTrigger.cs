using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Game.UI
{
    public class PointerHoverTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public event EventHandler OnHoverEntered;
        public event EventHandler OnHoverExited;

        public bool IsHovered { get; private set; }

        public void OnPointerEnter(PointerEventData eventData)
        {
            IsHovered = true;
            OnHoverEntered?.Invoke(this, EventArgs.Empty);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            EndHover();
        }

        // The EventSystem does not send a pointer exit when the hovered object is disabled.
        private void OnDisable()
        {
            EndHover();
        }

        private void EndHover()
        {
            if (!IsHovered)
                return;

            IsHovered = false;
            OnHoverExited?.Invoke(this, EventArgs.Empty);
        }
    }
}
