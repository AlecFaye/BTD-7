using Assets.Game.Core.Targeting;
using Assets.Game.Platform.Inputs;
using Assets.Game.Tower;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Misc
{
    public class TowerTester : MonoBehaviour
    {
        [SerializeField] private PlayerInputSystem _inputSystem;
        [SerializeField] private TowerDefinition _towerDefinition;

        [SerializeField] private Button _closestButton;
        [SerializeField] private Button _farthestButton;

        private readonly List<TowerHandle> _towerHandles = new();

        private void Start()
        {
            _inputSystem.OnSelected += InputSystem_OnSelected;

            _closestButton.onClick.AddListener(() =>
            {
                foreach (TowerHandle handle in _towerHandles)
                {
                    handle.SetTargetingStrategy(TargetingStrategyType.Closest);
                }
            });

            _farthestButton.onClick.AddListener(() =>
            {
                foreach (TowerHandle handle in _towerHandles)
                {
                    handle.SetTargetingStrategy(TargetingStrategyType.Farthest);
                }
            });
        }

        private void InputSystem_OnSelected(object sender, Vector2 e)
        {
            Vector3 spawnPoint = Camera.main.ScreenToWorldPoint(e);

            TowerHandle handle = TowerManager.Instance.Play(_towerDefinition, spawnPoint);
            _towerHandles.Add(handle);
        }
    }
}
