namespace Assets.Game.Presentation.VFX
{
    public readonly struct ParticleVFXHandle
    {
        private readonly ParticleVFXInstance _instance;
        private readonly int _generation;

        internal ParticleVFXHandle(ParticleVFXInstance instance)
        {
            _instance = instance;
            _generation = instance.Generation;
        }

        public bool IsPlaying => _instance != null && _instance.Generation == _generation && _instance.IsPlaying;

        public void Stop()
        {
            if (IsPlaying)
                _instance.Stop();
        }
    }
}
