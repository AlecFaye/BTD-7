using UnityEngine;

namespace Assets.Game.Enemy
{
    public interface IDamageable
    {
        public void TakeDamage(int damage, Vector2? knockbackSource = null);
        public Transform GetTransform();
    }
}
