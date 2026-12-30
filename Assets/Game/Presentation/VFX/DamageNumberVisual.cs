using UnityEngine;

namespace Assets.Game.Presentation.VFX
{
    public class DamageNumberVisual : MonoBehaviour
    {
        [Tooltip("Where the number appears, relative to this object.")]
        [SerializeField] private Vector2 _offset = new(0f, 0.55f);

        [SerializeField] private DamageNumberStyle _style = new();

        public void Show(int amount)
        {
            DamageNumberManager.Play(amount, transform.position + (Vector3)_offset, _style);
        }
    }
}
