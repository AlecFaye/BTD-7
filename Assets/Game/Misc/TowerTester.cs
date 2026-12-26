using Assets.Game.Core.Economy;
using Assets.Game.Platform.Inputs;
using Assets.Game.Tower;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Game.Misc
{
    public class TowerTester : MonoBehaviour
    {
        [SerializeField] private PlayerInputSystem _inputSystem;
        [SerializeField] private TowerDefinition _towerDefinition;

        private readonly List<TowerHandle> _towerHandles = new();

        private void Start()
        {
            _inputSystem.OnSelected += InputSystem_OnSelected;
        }

        private void InputSystem_OnSelected(object sender, Vector2 e)
        {
            if (_towerHandles.Count > 0)
                return;

            int placementCost = _towerDefinition.PlacementCost;
            if (!MoneyManager.Instance.CanAfford(placementCost))
                return;

            Vector3 spawnPoint = Camera.main.ScreenToWorldPoint(e);

            TowerHandle handle = TowerManager.Instance.Play(_towerDefinition, spawnPoint);
            if (!handle.IsValid)
                return;

            MoneyManager.Instance.TrySpend(placementCost);
            _towerHandles.Add(handle);
        }
    }
}
