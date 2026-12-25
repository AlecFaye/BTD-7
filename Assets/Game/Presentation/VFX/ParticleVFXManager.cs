using System.Collections.Generic;
using UnityEngine;

namespace Assets.Game.Presentation.VFX
{
    [DefaultExecutionOrder(100)]
    public sealed class ParticleVFXManager : MonoBehaviour
    {
        public static ParticleVFXManager Instance { get; private set; }

        [SerializeField] private ParticleVFXDefinition[] _prewarmDefinitions;
        [SerializeField] private bool _dontDestroyOnLoad = true;

        private readonly Dictionary<ParticleVFXDefinition, ParticleVFXPool> _pools = new();
        private readonly List<ParticleVFXPool> _poolList = new();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            if (_dontDestroyOnLoad)
            {
                transform.SetParent(null);
                DontDestroyOnLoad(gameObject);
            }

            if (_prewarmDefinitions != null)
            {
                for (int i = 0; i < _prewarmDefinitions.Length; i++)
                {
                    if (_prewarmDefinitions[i] != null)
                        GetPool(_prewarmDefinitions[i]);
                }
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        private void LateUpdate()
        {
            for (int i = 0; i < _poolList.Count; i++)
                _poolList[i].Tick(Time.deltaTime);
        }

        public ParticleVFXHandle Play(ParticleVFXDefinition definition, Vector3 position, Vector2 direction)
        {
            if (definition == null)
            {
                Debug.LogWarning("ParticleVFXManager.Play: definition is null.", this);
                return default;
            }

            ParticleVFXInstance instance = GetPool(definition).Spawn(position, direction);

            return instance != null
                ? new ParticleVFXHandle(instance)
                : default;
        }

        public void StopAll(ParticleVFXDefinition definition = null)
        {
            if (definition != null)
            {
                if (_pools.TryGetValue(definition, out ParticleVFXPool pool))
                    pool.StopAll();
                return;
            }

            for (int i = 0; i < _poolList.Count; i++)
                _poolList[i].StopAll();
        }

        private ParticleVFXPool GetPool(ParticleVFXDefinition definition)
        {
            if (_pools.TryGetValue(definition, out ParticleVFXPool pool))
                return pool;

            pool = new(definition, transform);
            pool.Prewarm();

            _pools.Add(definition, pool);
            _poolList.Add(pool);

            return pool;
        }
    }
}
