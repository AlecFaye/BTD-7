using Assets.Game.Hit;
using UnityEngine;

namespace Assets.Game.Projectile
{
    public class ProjectileInstance
    {
        private const float _distanceToTargetToDestroyProjectile = 0.5f; // TODO: Look into moving this else where on hit destroy

        public int Generation { get; private set; }
        public bool IsActive => _controller != null && _controller.transform.gameObject.activeSelf;

        private readonly ProjectileController _controller;

        private ProjectileDefinition _definition;
        private Transform _target;
        private float _trajectoryMaxRelativeHeight;
        private float _moveSpeed;
        private Vector3 _trajectoryStartPoint;

        public ProjectileInstance(ProjectileController controller)
        {
            _controller = controller;
        }

        public void Begin(ProjectileDefinition definition, Vector3 position, Transform target)
        {
            Generation++;

            _definition = definition;
            _target = target;
            _trajectoryStartPoint = position;

            float xDistanceToTarget = _target.position.x - position.x;
            _trajectoryMaxRelativeHeight = Mathf.Abs(xDistanceToTarget) * _definition.MaxHeight;

            // TODO: Set up initial projectile stuff here
            _controller.transform.position = position;
            _controller.transform.gameObject.SetActive(true);
        }

        public bool Tick(float deltaTime)
        {
            if (!IsActive)
                return false;

            UpdateProjectilePosition(deltaTime);

            // The projectile is close enough to the target, so do something
            if (Vector3.Distance(_controller.transform.position, _target.position) < _distanceToTargetToDestroyProjectile)
            {
                foreach (HitDefinition hitDefinition in _definition.HitDefinitions)
                    hitDefinition.Apply(_target.gameObject, _controller.gameObject, _controller.transform.position);
                _controller.transform.gameObject.SetActive(false);
            }

            return IsActive;
        }
        
        public void Stop()
        {
            if (!IsActive)
                return;

            _controller.SetProjectileMoveDirection(Vector3.zero);
            _controller.transform.gameObject.SetActive(false);
        }

        public void ResetForPool()
        {
            if (IsActive)
                _controller.transform.gameObject.SetActive(false);

            _definition = null;
            _target = null;
        }

        #region Helper

        private void UpdateProjectilePosition(float deltaTime)
        {
            Vector3 trajectoryRange = _target.position - _trajectoryStartPoint;

            // Prevent divide by zero errors
            if (trajectoryRange.x == 0)
                trajectoryRange.x = 0.001f;

            if (trajectoryRange.y == 0)
                trajectoryRange.y = 0.001f;

            // The projectile will be curved on the x-axis
            if (Mathf.Abs(trajectoryRange.normalized.x) < Mathf.Abs(trajectoryRange.normalized.y))
            {
                if (trajectoryRange.y < 0)
                    _moveSpeed = -_moveSpeed;

                UpdatePositionWithXCurve(trajectoryRange, deltaTime);
            }
            // The projectile will be curved on the y-axis
            else
            {
                if (trajectoryRange.x < 0)
                    _moveSpeed = -_moveSpeed;

                UpdatePositionWithYCurve(trajectoryRange, deltaTime);
            }
        }

        private void UpdatePositionWithXCurve(Vector3 trajectoryRange, float deltaTime)
        {
            float nextPositionY = _controller.transform.position.y + _moveSpeed * deltaTime;
            float nextPositionYNormalized = (nextPositionY - _trajectoryStartPoint.y) / trajectoryRange.y;

            float nextPositionXNormalized = _definition.TrajectoryAnimationCurve.Evaluate(nextPositionYNormalized);

            float nextXTrajectoryPosition = nextPositionXNormalized * _trajectoryMaxRelativeHeight;

            float nextPositionXCorrectionNormalized = _definition.AxisCorrectionAnimationCurve.Evaluate(nextPositionYNormalized);
            float nextPositionXCorrectionAbsolute = nextPositionXCorrectionNormalized * trajectoryRange.x;

            if (trajectoryRange.x > 0 && trajectoryRange.y > 0)
                nextXTrajectoryPosition = -nextXTrajectoryPosition;
            else if (trajectoryRange.x < 0 && trajectoryRange.y < 0)
                nextXTrajectoryPosition = -nextXTrajectoryPosition;

            float nextPositionX = _trajectoryStartPoint.x + nextXTrajectoryPosition + nextPositionXCorrectionAbsolute;

            Vector3 newPosition = new(nextPositionX, nextPositionY, 0);

            CalculateNextProjectileSpeed(nextPositionYNormalized);

            Vector3 projectileMoveDirection = newPosition - _controller.transform.position;
            _controller.SetProjectileMoveDirection(projectileMoveDirection);

            _controller.transform.position = newPosition;
        }

        private void UpdatePositionWithYCurve(Vector3 trajectoryRange, float deltaTime)
        {
            float nextPositionX = _controller.transform.position.x + _moveSpeed * deltaTime;
            float nextPositionXNormalized = (nextPositionX - _trajectoryStartPoint.x) / trajectoryRange.x;

            float nextPositionYNormalized = _definition.TrajectoryAnimationCurve.Evaluate(nextPositionXNormalized);

            float nextPositionYCorrectionNormalized = _definition.AxisCorrectionAnimationCurve.Evaluate(nextPositionXNormalized);
            float nextPositionYCorrectionAbsolute = nextPositionYCorrectionNormalized * trajectoryRange.y;

            float nextPositionY = _trajectoryStartPoint.y + nextPositionYNormalized * _trajectoryMaxRelativeHeight + nextPositionYCorrectionAbsolute;

            Vector3 newPosition = new(nextPositionX, nextPositionY, 0);

            CalculateNextProjectileSpeed(nextPositionXNormalized);

            Vector3 projectileMoveDirection = newPosition - _controller.transform.position;
            _controller.SetProjectileMoveDirection(projectileMoveDirection);

            _controller.transform.position = newPosition;
        }

        private void CalculateNextProjectileSpeed(float nextPositionXNormalized)
        {
            float nextMoveSpeedNormalized = _definition.ProjectileSpeedAnimationCurve.Evaluate(nextPositionXNormalized);
            _moveSpeed = nextMoveSpeedNormalized * _definition.MaxMoveSpeed;
        }

        #endregion
    }
}
