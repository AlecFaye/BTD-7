using TMPro;
using UnityEngine;

namespace Assets.Game.Presentation.VFX
{
    internal sealed class DamageNumberInstance
    {
        private const float PopTime = 0.2f;
        private const float FadeStartTime = 0.5f;

        private readonly TextMeshPro _text;

        private DamageNumberStyle _style;
        private Vector3 _startPosition;
        private float _elapsed;

        public DamageNumberInstance(TextMeshPro text)
        {
            _text = text;
            _text.gameObject.SetActive(false);
        }

        public void Begin(int amount, Vector3 position, DamageNumberStyle style)
        {
            _style = style;
            _startPosition = position + Vector3.right * Random.Range(-style.HorizontalSpread, style.HorizontalSpread);
            _elapsed = 0f;

            _text.fontSize = style.FontSize;
            _text.SetText("{0}", amount);
            _text.gameObject.SetActive(true);
            Draw(0f);
        }

        public bool Tick(float deltaTime)
        {
            _elapsed += deltaTime;
            if (_elapsed >= _style.Duration)
                return false;

            Draw(_elapsed / _style.Duration);
            return true;
        }

        public void End()
        {
            _text.gameObject.SetActive(false);
        }

        private void Draw(float progress)
        {
            float rise = 1f - (1f - progress) * (1f - progress);
            _text.transform.position = _startPosition + Vector3.up * (_style.RiseDistance * rise);
            _text.transform.localScale = Vector3.one * Mathf.Lerp(_style.PopScale, 1f, progress / PopTime);

            Color color = _style.Color;
            color.a *= 1f - Mathf.InverseLerp(FadeStartTime, 1f, progress);
            _text.color = color;
        }
    }
}
