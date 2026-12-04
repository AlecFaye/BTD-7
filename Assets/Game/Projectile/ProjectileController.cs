using UnityEngine;

namespace Assets.Game.Projectile
{
    public class ProjectileController : MonoBehaviour
    {
        public Vector3 ProjectileMoveDirection { get; private set; }

        public void SetProjectileMoveDirection(Vector3 projectileMoveDirection)
        {
            ProjectileMoveDirection = projectileMoveDirection;
        }
    }
}
