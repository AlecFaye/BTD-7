using UnityEngine;

namespace Assets.Game.Tower
{
    public class TowerInstance
    {
        public int Generation { get; private set; }

        // Used to see when to move the troop back to inactive
        // TODO: Change this to see if they are alive
        public bool IsActive => _controller != null && _controller.transform.gameObject.activeSelf; 

        private readonly TowerController _controller; 

        private TowerDefinition _definition;

        public TowerInstance(TowerController controller)
        {
            _controller = controller;
        }

        public void Begin(TowerDefinition definition, Vector3 position)
        {
            _definition = definition;

            Generation++;

            // TODO: Set up inital tower stuff here
            // TODO: Turn on colliders and sprites
            _controller.transform.position = position;
            _controller.transform.gameObject.SetActive(true);
        }

        public bool Tick()
        {
            return IsActive;
        }
        
        public void Stop()
        {
            if (!IsActive)
                return;

            _controller.transform.gameObject.SetActive(false);

            // TODO: Turn off colliders and sprites
        }

        public void ResetForPool()
        {
            if (IsActive)
                _controller.transform.gameObject.SetActive(true);

            _definition = null;
        }
    }
}
