using UnityEngine;

namespace Assets.Game.Presentation.VFX
{
    internal sealed class ParticleVFXInstance
    {
        public int Generation { get; private set; }
        public bool IsPlaying { get; private set; }

        private readonly ParticleSystem _particles;

        private float _remainingTime;

        public ParticleVFXInstance(ParticleSystem particles)
        {
            _particles = particles;
        }

        public void Begin(ParticleVFXDefinition definition, Vector3 position, Vector2 direction)
        {
            Generation++;
            IsPlaying = true;
            _remainingTime = definition.LifetimeRange.y;

            _particles.gameObject.SetActive(true);

            for (int i = 0; i < definition.ParticleCount; i++)
            {
                Quaternion turn = Quaternion.Euler(0f, 0f, Random.Range(-definition.Spread, definition.Spread));
                float speed = Random.Range(definition.SpeedRange.x, definition.SpeedRange.y);

                ParticleSystem.EmitParams particle = new()
                {
                    position = position,
                    velocity = turn * direction.normalized * speed,
                    startSize = Random.Range(definition.SizeRange.x, definition.SizeRange.y),
                    startLifetime = Random.Range(definition.LifetimeRange.x, definition.LifetimeRange.y)
                };
                _particles.Emit(particle, 1);
            }
        }

        public bool Tick(float deltaTime)
        {
            if (!IsPlaying)
                return false;

            _remainingTime -= deltaTime;
            return _remainingTime > 0f;
        }

        public void Stop()
        {
            if (!IsPlaying)
                return;

            IsPlaying = false;
            _particles.Clear();
        }

        public void ResetForPool()
        {
            Stop();
            _particles.gameObject.SetActive(false);
        }
    }
}
