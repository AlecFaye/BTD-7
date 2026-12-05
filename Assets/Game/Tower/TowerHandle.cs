using Assets.Game.Core.Targeting;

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

        public void SetTargetingStrategy(TargetingStrategyType targetingStrategyType)
        {
            if (_instance == null)
                throw new System.Exception("The TowerInstance is not set up.");

            _instance.SetTargetingStrategy(targetingStrategyType);
        }
    }
}
