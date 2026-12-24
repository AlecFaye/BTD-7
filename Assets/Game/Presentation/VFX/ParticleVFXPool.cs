using Assets.Game.Core.Pool;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Game.Presentation.VFX
{
    internal sealed class ParticleVFXPool
    {
        private readonly ParticleVFXDefinition _definition;
        private readonly Transform _root;

        private readonly Stack<ParticleVFXInstance> _inactive = new();
        private readonly List<ParticleVFXInstance> _active = new();

        private int _created;

        public ParticleVFXPool(ParticleVFXDefinition definition, Transform root)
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

        public ParticleVFXInstance Spawn(Vector3 position, Vector2 direction)
        {
            ParticleVFXInstance instance;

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

            instance.Begin(_definition, position, direction);
            _active.Add(instance);
            return instance;
        }

        public void Tick(float deltaTime)
        {
            int count = _active.Count;
            int write = 0;

            for (int read = 0; read < count; read++)
            {
                ParticleVFXInstance instance = _active[read];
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

        private ParticleVFXInstance Create()
        {
            GameObject go = new(_definition.name);
            go.transform.SetParent(_root, false);

            ParticleSystem particles = go.AddComponent<ParticleSystem>();

            ParticleSystem.MainModule main = particles.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = _definition.ParticleCount;
            main.startColor = Color.white;

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.enabled = false;

            ParticleSystem.ShapeModule shape = particles.shape;
            shape.enabled = false;

            // Drag makes the particles skid to a stop, so they read as landing on the ground in a top-down view.
            ParticleSystem.LimitVelocityOverLifetimeModule limitVelocity = particles.limitVelocityOverLifetime;
            limitVelocity.enabled = true;
            limitVelocity.limit = _definition.SpeedRange.y;
            limitVelocity.dampen = 0f;
            limitVelocity.drag = _definition.Drag;
            limitVelocity.multiplyDragByParticleSize = false;
            limitVelocity.multiplyDragByParticleVelocity = false;

            ParticleSystem.ColorOverLifetimeModule colorOverLifetime = particles.colorOverLifetime;
            colorOverLifetime.enabled = true;
            colorOverLifetime.color = _definition.ColourOverLifetime;

            if (_definition.Sprite != null)
            {
                ParticleSystem.TextureSheetAnimationModule textureSheet = particles.textureSheetAnimation;
                textureSheet.enabled = true;
                textureSheet.mode = ParticleSystemAnimationMode.Sprites;
                textureSheet.AddSprite(_definition.Sprite);
            }

            ParticleSystemRenderer particleRenderer = go.GetComponent<ParticleSystemRenderer>();
            particleRenderer.sharedMaterial = _definition.Material;
            particleRenderer.sortingLayerID = SortingLayer.NameToID(_definition.SortingLayerName);
            particleRenderer.sortingOrder = _definition.SortingOrder;

            go.SetActive(false);

            _created++;

            return new ParticleVFXInstance(particles);
        }
    }
}
