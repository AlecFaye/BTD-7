using Assets.Game.Core.Pool;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Game.Projectile
{
    public class ProjectilePool
    {
        private readonly ProjectileDefinition _definition;
        private readonly Transform _root;

        private readonly Stack<ProjectileInstance> _inactive = new();
        private readonly List<ProjectileInstance> _active = new();

        private int _created;

        public ProjectilePool(ProjectileDefinition definition, Transform root)
        {
            _definition = definition;
            _root = root;
        }

        public void Prewarm()
        {
            int target = Mathf.Min(_definition.Prewarm, _definition.MaxInstances);

            while (_created < target)
                _inactive.Push(Create());
        }

        public ProjectileInstance Spawn(Vector3 position, Transform target)
        {
            ProjectileInstance instance;

            if (_inactive.Count > 0)
            {
                instance = _inactive.Pop();
            }
            else if (_created < _definition.MaxInstances)
            {
                instance = Create();
            }
            else if (_definition.Overflow == OverflowPolicy.RecycleOldest && _active.Count > 0)
            {
                instance = _active[0];
                _active.RemoveAt(0);
                instance.ResetForPool();
            }
            else
            {
                return null;
            }

            instance.Begin(_definition, position, target);
            _active.Add(instance);
            return instance;
        }

        public void Tick(float deltaTime)
        {
            int count = _active.Count;
            int write = 0;

            for (int read = 0; read < count; read++)
            {
                ProjectileInstance instance = _active[read];
                if (instance.Tick(deltaTime))
                {
                    _active[write++] = instance;
                }
                else
                {
                    instance.ResetForPool();
                    _inactive.Push(instance);
                }
            }

            if (write < count)
                _active.RemoveRange(write, count - write);
        }

        public void StopAll()
        {
            for (int i = 0; i < _active.Count; i++)
                _active[i].Stop();
        }

        private ProjectileInstance Create()
        {
            ProjectileController controller = Object.Instantiate(_definition.Prefab);
            controller.transform.SetParent(_root, false);
            controller.transform.gameObject.SetActive(false);

            _created++;

            return new ProjectileInstance(controller);
        }
    }
}
