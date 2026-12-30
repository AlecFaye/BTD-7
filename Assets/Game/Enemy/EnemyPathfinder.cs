using Pathfinding;
using UnityEngine;

namespace Assets.Game.Enemy
{
    [RequireComponent(typeof(FollowerEntity), typeof(AIDestinationSetter))]
    public class EnemyPathfinder : MonoBehaviour
    {
        public Vector2 DesiredDirection => _destinationSetter.target != null && _agent.maxSpeed > 0f
            ? _desiredVelocity / _agent.maxSpeed
            : Vector2.zero;

        private FollowerEntity _agent;
        private AIDestinationSetter _destinationSetter;
        private Vector2 _desiredVelocity;

        private void Awake()
        {
            _agent = GetComponent<FollowerEntity>();
            _destinationSetter = GetComponent<AIDestinationSetter>();
        }

        private void Start()
        {
            if (AstarPath.active == null)
                Debug.LogWarning($"{nameof(EnemyPathfinder)}: no {nameof(AstarPath)} in the scene, so this enemy can't find a path and won't chase.", this);
        }

        private void OnDisable()
        {
            _desiredVelocity = Vector2.zero;
            transform.localPosition = Vector3.zero;
        }

        // The agent moves this child, not the Rigidbody2D, so its step is read as steering and then undone to keep it on the body.
        private void LateUpdate()
        {
            if (Time.deltaTime <= 0f)
                return;

            Vector2 step = transform.position - transform.parent.position;
            _desiredVelocity = step / Time.deltaTime;
            transform.localPosition = Vector3.zero;
        }

        public void Configure(float maxSpeed, float stoppingDistance)
        {
            _agent.maxSpeed = maxSpeed;
            _agent.stopDistance = stoppingDistance;
        }

        public void SetTarget(Transform target)
        {
            _destinationSetter.target = target;
        }
    }
}
