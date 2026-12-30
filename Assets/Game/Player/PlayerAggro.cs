using Assets.Game.Core.ResourceSystems;
using UnityEngine;

namespace Assets.Game.Player
{
    public class PlayerAggro : MonoBehaviour
    {
        [SerializeField] private PlayerDefinition _definition;

        public int Current => _aggro.Current;

        private IntResourceSystem _aggro;

        private void Awake()
        {
            if (_definition == null)
                Debug.LogWarning($"{nameof(PlayerAggro)}: no {nameof(PlayerDefinition)} assigned, so no enemy will chase the player.", this);

            _aggro = new IntResourceSystem(_definition != null ? _definition.MaxAggro : 0);
        }

        public bool TryTake()
        {
            return _aggro.TryWithdraw(1);
        }

        public void Release()
        {
            _aggro.Add(1);
        }
    }
}
