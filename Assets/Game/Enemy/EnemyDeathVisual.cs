using Assets.Game.Presentation.VFX;
using UnityEngine;

namespace Assets.Game.Enemy
{
    public class EnemyDeathVisual : MonoBehaviour
    {
        [SerializeField] private ParticleVFXDefinition _deathEffect;

        public void PlayDeath()
        {
            if (ParticleVFXManager.Instance != null)
                ParticleVFXManager.Instance.Play(_deathEffect, transform.position, Vector2.up);
        }
    }
}
