using Assets.Game.Presentation.VFX;
using UnityEngine;

namespace Assets.Game.Enemy
{
    public class EnemyBleedVisual : MonoBehaviour
    {
        [SerializeField] private ParticleVFXDefinition _bloodEffect;

        public void Bleed(Vector2 direction)
        {
            if (ParticleVFXManager.Instance != null)
                ParticleVFXManager.Instance.Play(_bloodEffect, transform.position, direction);
        }
    }
}
