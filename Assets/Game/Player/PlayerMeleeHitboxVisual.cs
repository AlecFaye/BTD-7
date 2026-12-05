using UnityEngine;

namespace Assets.Game.Player
{
    public class PlayerMeleeHitboxVisual : MonoBehaviour
    {
        [SerializeField] private PlayerMeleeAttack _meleeAttack;

        [Tooltip("Colour of the hitbox highlight. Keep alpha below 1 so enemies show through.")]
        [SerializeField] private Color _highlightColor = new(1f, 0.2f, 0.2f, 0.4f);

        [SerializeField] private int _sortingOrder = 11;

        private SpriteRenderer _highlightRenderer;

        private void Awake()
        {
            if (_meleeAttack == null)
            {
                Debug.LogError($"{nameof(PlayerMeleeHitboxVisual)}: no {nameof(PlayerMeleeAttack)} assigned.", this);
                enabled = false;
                return;
            }

            _highlightRenderer = CreateHighlightRenderer();
        }

        private void OnDisable()
        {
            if (_highlightRenderer != null)
                _highlightRenderer.enabled = false;
        }

        private void LateUpdate()
        {
            bool isActive = _meleeAttack.IsHitboxActive;
            _highlightRenderer.enabled = isActive;

            if (!isActive)
                return;

            Transform highlight = _highlightRenderer.transform;
            highlight.SetPositionAndRotation(_meleeAttack.HitboxCenter, Quaternion.Euler(0f, 0f, _meleeAttack.HitboxAngle));
            Vector2 size = _meleeAttack.HitboxSize;
            highlight.localScale = new Vector3(size.x, size.y, 1f);
        }

        private SpriteRenderer CreateHighlightRenderer()
        {
            var highlight = new GameObject("MeleeHitboxHighlight");
            highlight.transform.SetParent(transform, false);

            // whiteTexture is 4x4, so 4 pixels per unit makes a 1x1 unit square that scales to the hitbox size.
            Texture2D texture = Texture2D.whiteTexture;
            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), texture.width);

            var spriteRenderer = highlight.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = sprite;
            spriteRenderer.color = _highlightColor;
            spriteRenderer.sortingOrder = _sortingOrder;
            spriteRenderer.enabled = false;
            return spriteRenderer;
        }
    }
}
