namespace Assets.Game.Tower
{
    public readonly struct TowerHandle
    {
        private readonly TowerInstance _instance;
        private readonly int _generation;

        internal TowerHandle(TowerInstance instance)
        {
            _instance = instance;
            _generation = _instance.Generation;
        }

        public bool IsActive => _instance != null && _instance.Generation == _generation && _instance.IsActive;
    
        public void Stop()
        {
            if (IsActive)
                _instance.Stop();
        }
    }
}
