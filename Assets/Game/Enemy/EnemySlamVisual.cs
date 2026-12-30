using System;
using Assets.Game.Presentation.VFX;
using UnityEngine;

namespace Assets.Game.Enemy
{
    public class EnemySlamVisual : MonoBehaviour
    {
        private const float DropStartTime = 0.85f;

        [SerializeField] private EnemySlamAttack _slamAttack;
        [SerializeField] private DangerZoneVisual _dangerZone;
        [SerializeField] private ParticleVFXDefinition _explosionEffect;

        [Header("Body animation")]
        [Tooltip("Sprite that rears up during the wind-up and squashes when the slam lands.")]
        [SerializeField] private Transform _body;

        [Tooltip("How far the body lifts during the wind-up, in units.")]
        [SerializeField, Min(0f)] private float _liftHeight = 0.35f;

        [Tooltip("How much the body stretches during the wind-up and squashes on impact, as a fraction of its size.")]
        [SerializeField, Range(0f, 0.9f)] private float _stretch = 0.3f;

        [Tooltip("Seconds the body takes to recover its shape after the slam.")]
        [SerializeField, Min(0.01f)] private float _recoverDuration = 0.3f;

        private Vector3 _restPosition;
        private Vector3 _restScale;
        private float _windUpTime;
        private float _recoverTimeLeft;

        private void Awake()
        {
            if (_slamAttack == null || _dangerZone == null || _body == null)
            {
                Debug.LogError($"{nameof(EnemySlamVisual)}: assign the slam attack, danger zone and body.", this);
                enabled = false;
                return;
            }

            _restPosition = _body.localPosition;
            _restScale = _body.localScale;
        }

        private void OnEnable()
        {
            if (_slamAttack == null)
                return;

            _slamAttack.OnWindUpStarted += SlamAttack_OnWindUpStarted;
            _slamAttack.OnSlammed += SlamAttack_OnSlammed;
            _slamAttack.OnCancelled += SlamAttack_OnCancelled;
        }

        private void OnDisable()
        {
            if (_slamAttack == null)
                return;

            _slamAttack.OnWindUpStarted -= SlamAttack_OnWindUpStarted;
            _slamAttack.OnSlammed -= SlamAttack_OnSlammed;
            _slamAttack.OnCancelled -= SlamAttack_OnCancelled;
            ResetBody();
        }

        private void LateUpdate()
        {
            if (_slamAttack.IsWindingUp)
            {
                _windUpTime += Time.deltaTime;
                PoseWindUp(Mathf.Clamp01(_windUpTime / _slamAttack.WindUpDuration));
            }
            else if (_recoverTimeLeft > 0f)
            {
                _recoverTimeLeft = Mathf.Max(0f, _recoverTimeLeft - Time.deltaTime);
                PoseBody(0f, -_stretch * _recoverTimeLeft / _recoverDuration);
            }
        }

        private void PoseWindUp(float progress)
        {
            float raised = progress < DropStartTime
                ? Mathf.SmoothStep(0f, 1f, progress / DropStartTime)
                : 1f - Mathf.InverseLerp(DropStartTime, 1f, progress);
            PoseBody(_liftHeight * raised, _stretch * raised);
        }

        private void PoseBody(float lift, float stretch)
        {
            _body.localPosition = _restPosition + Vector3.up * lift;
            _body.localScale = new Vector3(_restScale.x * (1f - stretch), _restScale.y * (1f + stretch), _restScale.z);
        }

        private void ResetBody()
        {
            _recoverTimeLeft = 0f;
            if (_body != null)
                PoseBody(0f, 0f);
        }

        private void SlamAttack_OnWindUpStarted(object sender, EventArgs e)
        {
            _windUpTime = 0f;
            _recoverTimeLeft = 0f;
            _dangerZone.Show(_slamAttack.SlamCenter, _slamAttack.SlamRadius, _slamAttack.WindUpDuration);
        }

        private void SlamAttack_OnSlammed(object sender, EventArgs e)
        {
            _recoverTimeLeft = _recoverDuration;
            _dangerZone.Explode();

            if (_explosionEffect != null && ParticleVFXManager.Instance != null)
                ParticleVFXManager.Instance.Play(_explosionEffect, _slamAttack.SlamCenter, Vector2.up);
        }

        private void SlamAttack_OnCancelled(object sender, EventArgs e)
        {
            _dangerZone.Hide();
            ResetBody();
        }
    }
}
