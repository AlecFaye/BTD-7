using Assets.Game.Core.Movement;
using UnityEngine;

namespace Assets.Game.Enemy
{
    [RequireComponent(typeof(EnemyController))]
    public class DisplaceEnemy : MonoBehaviour
    {
        private EnemyController _controller;
        private IMovable _movement;

        private void Awake()
        {
            _controller = GetComponent<EnemyController>();
            _movement = GetComponent<IMovable>();

            if (_movement == null)
            {
                Debug.LogError($"{nameof(DisplaceEnemy)}: needs an {nameof(IMovable)} on this object.", this);
                enabled = false;
            }
        }

        public void Displace(Vector2 sourcePosition)
        {
            float resistance = _controller.Definition != null ? _controller.Definition.KnockbackResistance : 0f;
            if (!enabled || resistance >= 1f)
                return;

            Vector2 away = _movement.Position - sourcePosition;
            Vector2 direction = away.sqrMagnitude > 0f ? away.normalized : Vector2.right;
            direction = AddRandomAngle(direction);

            float speed = _controller.Definition != null ? _controller.Definition.DisplaceSpeed : _movement.MaxSpeed;

            _controller.StartDisplaced();
            _movement.Launch(direction * speed * (1f - resistance));

            Debug.Log("enemy displaced", this);
        }

        private Vector2 AddRandomAngle(Vector2 direction)
        {
            float variance = _controller.Definition != null ? _controller.Definition.DisplaceAngleVariance : 0f;
            float angle = Random.Range(-variance, variance);
            return Quaternion.Euler(0f, 0f, angle) * direction;
        }
    }
}
