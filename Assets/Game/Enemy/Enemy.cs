using Assets.Game.Core.Utilities;
using UnityEngine;

namespace Assets.Game.Enemy
{
    public class Enemy : MonoBehaviour, IDamageable
    {
        public void TakeDamage(int damage)
        {
            Debug.Log($"Took {damage} damage");
        }
        
        public Transform GetTransform() => transform;

        private void OnEnable()
        {
            Registry<IDamageable>.TryAdd(this);
        }

        private void OnDisable()
        {
            Registry<IDamageable>.Remove(this);
        }
    }
}
