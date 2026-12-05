using Assets.Game.Platform.Inputs;
using UnityEngine;

namespace Assets.Game.Player
{
    /// <summary>
    /// Connects the player's input to its movement. This is the only script
    /// that knows about both, so each side can be changed or reused on its own.
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private PlayerMoveInput input;
        [SerializeField] private PlayerMovement movement;

        private void Update()
        {
            movement.SetDirection(input.Move);
        }
    }
}
