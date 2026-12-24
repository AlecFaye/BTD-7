using Assets.Game.Core.ResourceSystems;
using UnityEngine;

namespace Assets.Game.Enemy
{
    public class EnemyHealthBar : MonoBehaviour
    {
        [Tooltip("Shrinks towards its left edge as health drops. Its sprite needs a centred pivot and a width of 1 unit.")]
        [SerializeField] private Transform _fill;

        private IResourceSystem _health;

        private void OnDestroy()
        {
            Unbind();
        }

        public void Bind(IResourceSystem health)
        {
            Unbind();
            _health = health;
            _health.OnChanged += Health_OnChanged;
            Refresh();
        }

        private void Unbind()
        {
            if (_health != null)
                _health.OnChanged -= Health_OnChanged;

            _health = null;
        }

        private void Health_OnChanged()
        {
            Refresh();
        }

        private void Refresh()
        {
            float normalized = _health.Normalized;
            _fill.localScale = new Vector3(normalized, 1f, 1f);
            _fill.localPosition = new Vector3((normalized - 1f) * 0.5f, 0f, 0f);
        }
    }
}
