using System.Collections.Generic;
using UnityEngine;

namespace Assets.Game.Projectile
{
    [DefaultExecutionOrder(100)]
    public class ProjectileManager : MonoBehaviour
    {
        public static ProjectileManager Instance { get; private set; }

        [SerializeField] private ProjectileDefinition[] _prewarmDefinitions;
        [SerializeField] private bool _dontDestroyOnLoad = true;

        private readonly Dictionary<ProjectileDefinition, ProjectilePool> _pools = new();
        private readonly List<ProjectilePool> _poolList = new();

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

        public ProjectileHandle Play(
            ProjectileDefinition definition,
            Vector2 position,
            Transform target)
        {
            if (definition == null)
            {
                Debug.LogWarning("ProjectileManager.Play: definition is null.", definition);
                return default;
            }

            ProjectileInstance instance = GetPool(definition).Spawn(position, target);

            return instance != null
                ? new ProjectileHandle(instance)
                : default;
        }

        public void StopAll(ProjectileDefinition definition = null)
        {
            if (definition != null)
            {
                if (_pools.TryGetValue(definition, out ProjectilePool pool))
                    pool.StopAll();
                return;
            }

            for (int i = 0; i < _poolList.Count; i++)
                _poolList[i].StopAll();
        }

        private ProjectilePool GetPool(ProjectileDefinition definition)
        {
            if (_pools.TryGetValue(definition, out ProjectilePool pool))
                return pool;

            pool = new(definition, transform);
            pool.Prewarm();

            _pools.Add(definition, pool);
            _poolList.Add(pool);

            return pool;
        }
    }
}
