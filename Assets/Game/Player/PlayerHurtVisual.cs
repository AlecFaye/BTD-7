using System;
using UnityEngine;

namespace Assets.Game.Player
{
    public class PlayerHurtVisual : MonoBehaviour
    {
        [SerializeField] private PlayerHealth _health;
        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField] private Color _flashColor = new(1f, 0.35f, 0.35f, 1f);

        [Tooltip("Seconds the flash takes to fade back to the normal colour.")]
        [SerializeField, Min(0.01f)] private float _duration = 0.2f;

        private Color _normalColor;
        private float _timeLeft;

        private void Awake()
        {
            if (_health == null || _spriteRenderer == null)
            {
                Debug.LogError($"{nameof(PlayerHurtVisual)}: assign the health and sprite renderer.", this);
                enabled = false;
                return;
            }

            _normalColor = _spriteRenderer.color;
        }

        private void OnEnable()
        {
            if (_health != null)
                _health.OnDamaged += Health_OnDamaged;
        }

        private void OnDisable()
        {
            if (_health != null)
                _health.OnDamaged -= Health_OnDamaged;

            if (_timeLeft > 0f)
            {
                _timeLeft = 0f;
                _spriteRenderer.color = _normalColor;
            }
        }

        private void Update()
        {
            if (_timeLeft <= 0f)
                return;

            _timeLeft = Mathf.Max(0f, _timeLeft - Time.deltaTime);
            _spriteRenderer.color = Color.Lerp(_normalColor, _flashColor, _timeLeft / _duration);
        }

        private void Health_OnDamaged(object sender, EventArgs e)
        {
            _timeLeft = _duration;
            _spriteRenderer.color = _flashColor;
        }
    }
}
