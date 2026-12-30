using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Assets.Game.Presentation.VFX
{
    public sealed class DamageNumberManager : MonoBehaviour
    {
        private const int MaxInstances = 64;
        private const int SortingOrder = 20;

        private static DamageNumberManager _instance;

        private readonly Stack<DamageNumberInstance> _inactive = new();
        private readonly List<DamageNumberInstance> _active = new();

        public static void Play(int amount, Vector3 position, DamageNumberStyle style)
        {
            if (_instance == null)
            {
                _instance = new GameObject(nameof(DamageNumberManager)).AddComponent<DamageNumberManager>();
                DontDestroyOnLoad(_instance.gameObject);
            }

            _instance.Spawn(amount, position, style);
        }

        private void LateUpdate()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                if (!_active[i].Tick(Time.deltaTime))
                    Release(i);
            }
        }

        private void Spawn(int amount, Vector3 position, DamageNumberStyle style)
        {
            if (_active.Count >= MaxInstances)
                Release(0);

            DamageNumberInstance instance = _inactive.Count > 0 ? _inactive.Pop() : Create();
            instance.Begin(amount, position, style);
            _active.Add(instance);
        }

        private void Release(int index)
        {
            DamageNumberInstance instance = _active[index];
            _active.RemoveAt(index);
            instance.End();
            _inactive.Push(instance);
        }

        private DamageNumberInstance Create()
        {
            GameObject textObject = new("Damage Number");
            textObject.transform.SetParent(transform, false);

            TextMeshPro text = textObject.AddComponent<TextMeshPro>();
            text.alignment = TextAlignmentOptions.Center;
            text.fontStyle = FontStyles.Bold;
            text.sortingOrder = SortingOrder;

            return new DamageNumberInstance(text);
        }
    }
}
