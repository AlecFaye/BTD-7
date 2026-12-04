using UnityEngine;

namespace Assets.Game.Projectile
{
    public class ProjectileVisual : MonoBehaviour
    {
        [SerializeField] private Transform _projectileVisual;
        [SerializeField] private ProjectileController _projectile;

        private void Update()
        {
            UpdateProjectileRotation();
        }

        private void UpdateProjectileRotation()
        {
            Vector3 projectileMoveDirection = _projectile.ProjectileMoveDirection;

            _projectileVisual.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(projectileMoveDirection.y, projectileMoveDirection.x) * Mathf.Rad2Deg);
        }
    }
}
