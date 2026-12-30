using Assets.Game.Core.Animation;
using UnityEngine;
using UnityEngine.Serialization;

namespace Assets.Game.Player
{
    public class PlayerSpriteAnimator : MonoBehaviour
    {
        [Tooltip("Leave empty to use the PlayerController on this object or a parent.")]
        [SerializeField] private PlayerController _controller;

        [Tooltip("Should sit on a child object. Its sprite and scale in the Editor set the size every clip is matched to.")]
        [SerializeField] private SpriteRenderer _spriteRenderer;

        [Header("Clips")]
        [Tooltip("Played in the Idle state. Leave empty to keep showing the last frame.")]
        [SerializeField] private SpriteAnimationClip _idleClip;

        [Tooltip("Played in the Move state. Leave empty to keep showing the last frame.")]
        [FormerlySerializedAs("_runClip")]
        [SerializeField] private SpriteAnimationClip _moveClip;

        [Tooltip("Played in the Attack state, restarting on every attack. Leave empty to keep showing the last frame.")]
        [SerializeField] private SpriteAnimationClip _attackClip;

        [Tooltip("Played in the Stunned state. Leave empty to keep showing the last frame.")]
        [SerializeField] private SpriteAnimationClip _stunnedClip;

        private SpriteAnimationClip _currentClip;
        private SpriteAnimationClip _sizedClip;
        private Vector3 _referenceScale;
        private Vector2 _referenceSize;
        private float _frameTime;

        private void Awake()
        {
            if (_controller == null)
                _controller = GetComponentInParent<PlayerController>();

            if (_controller == null || _spriteRenderer == null)
            {
                Debug.LogError($"{nameof(PlayerSpriteAnimator)}: assign the controller and sprite renderer.", this);
                enabled = false;
                return;
            }

            _referenceScale = _spriteRenderer.transform.localScale;
            _referenceSize = _spriteRenderer.sprite != null ? _spriteRenderer.sprite.bounds.size : FindLargestClipFrameSize();
        }

        private void OnEnable()
        {
            if (_controller != null)
                _controller.OnStateChanged += Controller_OnStateChanged;
        }

        private void OnDisable()
        {
            if (_controller != null)
                _controller.OnStateChanged -= Controller_OnStateChanged;
        }

        private void LateUpdate()
        {
            SpriteAnimationClip clip = GetClip(_controller.State);
            if (clip != null && clip.FrameCount > 0)
                Play(clip);
        }

        private void Controller_OnStateChanged(object sender, PlayerState state)
        {
            _currentClip = null;
        }

        private SpriteAnimationClip GetClip(PlayerState state)
        {
            return state switch
            {
                PlayerState.Idle => _idleClip,
                PlayerState.Move => _moveClip,
                PlayerState.Attack => _attackClip,
                PlayerState.Stunned => _stunnedClip,
                _ => null
            };
        }

        private void Play(SpriteAnimationClip clip)
        {
            if (_currentClip != clip)
            {
                _currentClip = clip;
                _frameTime = 0f;
            }

            MatchReferenceSize(clip);

            _frameTime += Time.deltaTime * clip.FramesPerSecond;
            if (clip.Loop)
                _frameTime %= clip.FrameCount;
            _spriteRenderer.sprite = clip.GetFrame(_frameTime);
        }

        private Vector2 FindLargestClipFrameSize()
        {
            Vector2 largest = Vector2.zero;
            foreach (SpriteAnimationClip clip in new[] { _idleClip, _moveClip, _attackClip, _stunnedClip })
            {
                if (clip != null)
                    largest = Vector2.Max(largest, clip.LargestFrameSize);
            }

            return largest;
        }

        // Sized from the clip's largest frame, not each frame, so the character doesn't pulse when slices differ in size.
        private void MatchReferenceSize(SpriteAnimationClip clip)
        {
            if (_sizedClip == clip)
                return;

            _sizedClip = clip;
            Vector2 frameSize = clip.LargestFrameSize;
            if (frameSize.x <= 0f || frameSize.y <= 0f)
                return;

            float widthRatio = _referenceSize.x / frameSize.x;
            float heightRatio = _referenceSize.y / frameSize.y;
            _spriteRenderer.transform.localScale = new Vector3(_referenceScale.x * widthRatio, _referenceScale.y * heightRatio, _referenceScale.z);
        }
    }
}
