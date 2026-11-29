using UnityEngine;

namespace Assets.Game.Tower
{
    public class TowerController : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _spriteRenderer;

        public SpriteRenderer SpriteRenderer => _spriteRenderer;
    }
}
