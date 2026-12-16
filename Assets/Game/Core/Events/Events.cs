using Assets.Game.Core.Targeting;

namespace Assets.Game.Core.Events
{
    public interface IEvent { }

    public struct SelectTowerEvent : IEvent
    {
        public string Name;
        public float Damage;
        public float Range;
        public TargetingStrategyType CurrentTargetingStrategy;
        public TargetingStrategyType[] AvailableTargetingStrategyList;

        public bool HasUpgrade;
        public bool IsUpgradeable;
        public int UpgradeCost;

        public bool IsSellable;
        public int SellPrice;

        public UnityEngine.Vector2 WorldPosition;
    }

    public struct DeselectEvent : IEvent { }
    public struct TryUpgradeTowerEvent : IEvent { }
    public struct TrySellTowerEvent : IEvent { }
    public struct UpgradeTowerSuccessEvent : IEvent { }
    public struct SellTowerSuccessEvent : IEvent { }
    public struct SetTargetingStrategyEvent : IEvent
    {
        public TargetingStrategyType TargetingStrategy;
    }
}
