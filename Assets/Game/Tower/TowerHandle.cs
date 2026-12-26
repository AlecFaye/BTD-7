using Assets.Game.Core.Targeting;

namespace Assets.Game.Tower
{
    public readonly struct TowerHandle
    {
        private readonly TowerInstance _instance;
        private readonly int _generation;

        public bool IsValid => _instance != null && _instance.Generation == _generation;

        internal TowerHandle(TowerInstance instance)
        {
            _instance = instance;
            _generation = _instance.Generation;
        }
    }
}
