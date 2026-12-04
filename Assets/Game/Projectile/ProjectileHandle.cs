namespace Assets.Game.Projectile
{
    public readonly struct ProjectileHandle
    {
        private readonly ProjectileInstance _instance;
        private readonly int _generation;

        public bool IsActive => _instance != null && _instance.Generation == _generation && _instance.IsActive;

        internal ProjectileHandle(ProjectileInstance instance)
        {
            _instance = instance;
            _generation = _instance.Generation;
        }

        public void Stop()
        {
            if (IsActive)
                _instance.Stop();
        }
    }
}
