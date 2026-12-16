using System.Collections.Generic;
using System.Linq;

namespace Assets.Game.Core.Events
{ 
    public static class EventBus<T> where T : IEvent
    {
        private static readonly HashSet<IEventBinding<T>> _bindings = new();

        public static void Register(EventBinding<T> binding) => _bindings.Add(binding);
        public static void Deregister(EventBinding<T> binding) => _bindings.Remove(binding);

        public static void Raise(T raisedEvent)
        {
            for (int index = 0; index < _bindings.Count; index++)
            {
                IEventBinding<T> binding = _bindings.ElementAt(index);
                binding.OnEvent.Invoke(raisedEvent);
                binding.OnEventNoArgs.Invoke();
            }
        }

        private static void Clear()
        {
            _bindings.Clear();
        }
    }
}
