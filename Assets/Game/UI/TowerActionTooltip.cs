using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.UI
{
    [RequireComponent(typeof(RectTransform))]
    public class TowerActionTooltip : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private TextMeshProUGUI _detailsText;
        [SerializeField] private TextMeshProUGUI _priceText;

        [Header("Placement")]
        [Tooltip("Space between the tooltip and the hovered element, in the parent's local units.")]
        [SerializeField, Min(0f)] private float _gap = 10f;
        [Tooltip("Place the tooltip left of the hovered element, unless that would put it off screen.")]
        [SerializeField] private bool _preferLeft = true;

        [Header("Colors")]
        [SerializeField] private Color _priceColor = new(1f, 0.85f, 0.3f, 1f);
        [SerializeField] private Color _warningColor = new(1f, 0.4f, 0.4f, 1f);

        private readonly Vector3[] _corners = new Vector3[4];
        private RectTransform _rectTransform;
        private Canvas _canvas;

        private void Awake()
        {
            _rectTransform = (RectTransform)transform;
            _canvas = GetComponentInParent<Canvas>();
        }

        public void Show(TooltipContent content, RectTransform target)
        {
            gameObject.SetActive(true);
            transform.SetAsLastSibling();

            _titleText.text = content.Title;
            _detailsText.text = content.Details;
            _detailsText.gameObject.SetActive(!string.IsNullOrEmpty(content.Details));
            _priceText.text = content.Price;
            _priceText.color = content.IsPriceWarning ? _warningColor : _priceColor;

            LayoutRebuilder.ForceRebuildLayoutImmediate(_rectTransform);

            PlaceBeside(target, _preferLeft);
            if (!IsInsideScreen())
                PlaceBeside(target, !_preferLeft);
        }

        public void Hide()
        {
            if (gameObject.activeSelf)
                gameObject.SetActive(false);
        }

        private void PlaceBeside(RectTransform target, bool onLeft)
        {
            target.GetWorldCorners(_corners);
            Vector3 edgeMiddle = onLeft
                ? (_corners[0] + _corners[1]) * 0.5f
                : (_corners[2] + _corners[3]) * 0.5f;

            Vector3 localPosition = _rectTransform.parent.InverseTransformPoint(edgeMiddle);
            localPosition.x += onLeft ? -_gap : _gap;
            localPosition.z = 0f;

            _rectTransform.pivot = new Vector2(onLeft ? 1f : 0f, 0.5f);
            _rectTransform.localPosition = localPosition;
        }

        private bool IsInsideScreen()
        {
            Camera eventCamera = _canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _canvas.worldCamera;

            _rectTransform.GetWorldCorners(_corners);
            float left = RectTransformUtility.WorldToScreenPoint(eventCamera, _corners[0]).x;
            float right = RectTransformUtility.WorldToScreenPoint(eventCamera, _corners[2]).x;

            return left >= 0f && right <= Screen.width;
        }
    }
}
