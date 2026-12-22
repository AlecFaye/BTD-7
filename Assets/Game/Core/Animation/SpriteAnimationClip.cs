using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Game.Core.Animation
{
    [CreateAssetMenu(fileName = "anim_", menuName = "Animation/Sprite Animation Clip")]
    public class SpriteAnimationClip : ScriptableObject
    {
        [Tooltip("The action's sheet, sliced in the Sprite Editor. Every slice is played in order.")]
        [SerializeField] private Texture2D _sheet;

        [SerializeField, Min(0f)] private float _framesPerSecond = 30f;

        [SerializeField] private bool _loop = true;

        [SerializeField, HideInInspector] private Sprite[] _frames = Array.Empty<Sprite>();

        public int FrameCount => Frames.Length;

        public Vector2 LargestFrameSize
        {
            get
            {
                Vector2 largest = Vector2.zero;
                foreach (Sprite frame in Frames)
                {
                    if (frame != null)
                        largest = Vector2.Max(largest, frame.bounds.size);
                }

                return largest;
            }
        }
        public float FramesPerSecond => _framesPerSecond;
        public bool Loop => _loop;

        private Sprite[] Frames
        {
            get
            {
#if UNITY_EDITOR
                RefreshFrames();
#endif
                return _frames;
            }
        }

        public Sprite GetFrame(float frameTime)
        {
            Sprite[] frames = Frames;
            if (frames.Length == 0)
                return null;

            int index = (int)frameTime;
            index = _loop ? index % frames.Length : Mathf.Min(index, frames.Length - 1);
            return frames[index];
        }

#if UNITY_EDITOR
        private bool _refreshedThisSession;

        private void OnEnable()
        {
            _refreshedThisSession = false;
        }

        private void OnValidate()
        {
            _refreshedThisSession = false;
        }

        [ContextMenu("Refresh Frames")]
        private void ForceRefreshFrames()
        {
            _refreshedThisSession = false;
            RefreshFrames();
        }

        private void RefreshFrames()
        {
            if (_refreshedThisSession)
                return;

            _refreshedThisSession = true;
            Sprite[] slices = LoadSheetSlices();
            if (AreSame(slices, _frames))
                return;

            _frames = slices;
            UnityEditor.EditorUtility.SetDirty(this);
        }

        private Sprite[] LoadSheetSlices()
        {
            if (_sheet == null)
                return Array.Empty<Sprite>();

            string path = UnityEditor.AssetDatabase.GetAssetPath(_sheet);
            var slices = new List<Sprite>();
            foreach (UnityEngine.Object asset in UnityEditor.AssetDatabase.LoadAllAssetRepresentationsAtPath(path))
            {
                if (asset is Sprite sprite)
                    slices.Add(sprite);
            }

            if (slices.Count == 0)
                Debug.LogWarning($"{nameof(SpriteAnimationClip)}: '{_sheet.name}' has no slices. Set its Sprite Mode to Multiple and slice it in the Sprite Editor.", this);

            slices.Sort(CompareBySliceIndex);
            return slices.ToArray();
        }

        private static int CompareBySliceIndex(Sprite a, Sprite b)
        {
            int indexComparison = GetSliceIndex(a.name).CompareTo(GetSliceIndex(b.name));
            return indexComparison != 0 ? indexComparison : string.CompareOrdinal(a.name, b.name);
        }

        private static int GetSliceIndex(string sliceName)
        {
            int underscore = sliceName.LastIndexOf('_');
            return underscore >= 0 && int.TryParse(sliceName[(underscore + 1)..], out int index) ? index : int.MaxValue;
        }

        private static bool AreSame(Sprite[] a, Sprite[] b)
        {
            if (a.Length != (b?.Length ?? 0))
                return false;

            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i])
                    return false;
            }

            return true;
        }
#endif
    }
}
