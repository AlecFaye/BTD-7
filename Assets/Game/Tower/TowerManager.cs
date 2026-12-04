using System.Collections.Generic;
using UnityEngine;

namespace Assets.Game.Tower
{
    [DefaultExecutionOrder(100)]
    public class TowerManager : MonoBehaviour
    {
        public static TowerManager Instance { get; private set; }

        [SerializeField] private TowerDefinition[] _prewarmDefinitions;
        [SerializeField] private bool _dontDestroyOnLoad = true;

        private readonly Dictionary<TowerDefinition, TowerPool> _pools = new();
        private readonly List<TowerPool> _poolList = new();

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

        public TowerHandle Play(
            TowerDefinition definition,
            Vector2 position)
        {
            if (definition == null)
            {
                Debug.LogWarning("TowerManager.Play: definition is null.", definition);
                return default;
            }

            TowerInstance instance = GetPool(definition).Spawn(position);

            return instance != null
                ? new TowerHandle(instance)
                : default;
        }

        public void StopAll(TowerDefinition definition = null)
        {
            if (definition != null)
            {
                if (_pools.TryGetValue(definition, out TowerPool pool))
                    pool.StopAll();
                return;
            }

            for (int i = 0; i < _poolList.Count; i++)
                _poolList[i].StopAll();
        }

        private TowerPool GetPool(TowerDefinition definition)
        {
            if (_pools.TryGetValue(definition, out TowerPool pool))
                return pool;

            pool = new(definition, transform);
            pool.Prewarm();

            _pools.Add(definition, pool);
            _poolList.Add(pool);

            return pool;
        }
    }
}
