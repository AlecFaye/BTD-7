using Assets.Game.Core.Events;
using Assets.Game.Platform.Inputs;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Game.Core.Selectable
{
    public class SelectionManager : MonoBehaviour
    {
        [Header("Reference")]
        [SerializeField] private Camera _worldCamera;
        [SerializeField] private PlayerInputSystem _playerInputSystem;

        [Header("Configuration")]
        [SerializeField] private LayerMask _selectableMask;

        private ISelectable _current;

        private bool _isPointerOverUI = false;

        private EventBinding<UpgradeTowerSuccessEvent> _upgradeTowerSuccessEventBinding;
        private EventBinding<SellTowerSuccessEvent> _sellTowerSuccessEventBinding;

        #region Pipeline

        private void Awake()
        {
            if (_worldCamera == null)
                _worldCamera = Camera.main;
        }

        private void Start()
        {
            _playerInputSystem.OnSelected += PlayerInputSystem_OnSelected;
            _playerInputSystem.OnDeselected += PlayerInputSystem_OnDeselected;
        }

        private void Update()
        {
            _isPointerOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }

        private void OnEnable()
        {
            _upgradeTowerSuccessEventBinding = new EventBinding<UpgradeTowerSuccessEvent>(HandleUpgradeTowerSuccessEvent);
            _sellTowerSuccessEventBinding = new EventBinding<SellTowerSuccessEvent>(HandleSellTowerSuccessEvent);

            EventBus<UpgradeTowerSuccessEvent>.Register(_upgradeTowerSuccessEventBinding);
            EventBus<SellTowerSuccessEvent>.Register(_sellTowerSuccessEventBinding);
        }

        private void OnDisable()
        {
            EventBus<UpgradeTowerSuccessEvent>.Deregister(_upgradeTowerSuccessEventBinding);
            EventBus<SellTowerSuccessEvent>.Deregister(_sellTowerSuccessEventBinding);
        }

        #endregion

        #region Events

        private void PlayerInputSystem_OnSelected(object sender, Vector2 pointerPosition)
        {
            if (_isPointerOverUI)
                return;

            Vector2 worldPosition = Camera.main.ScreenToWorldPoint(pointerPosition);
            ISelectable candidate = FindSelectableAt(worldPosition);
            if (candidate == null)
            {
                Deselect();
                return;
            }

            Select(candidate);
        }

        private void PlayerInputSystem_OnDeselected(object sender, Vector2 e)
        {
            Deselect();
        }

        private void HandleSellTowerSuccessEvent(SellTowerSuccessEvent e)
        {
            Deselect();
        }

        private void HandleUpgradeTowerSuccessEvent(UpgradeTowerSuccessEvent e)
        {
            Deselect();
        }

        #endregion

        #region Helpers

        private ISelectable FindSelectableAt(Vector2 worldPosition)
        {
            foreach (var hit in Physics2D.OverlapPointAll(worldPosition, _selectableMask))
            {
                if (hit.TryGetComponent(out ISelectable candidate))
                    return candidate;
            }

            return null;
        }

        private void Select(ISelectable target)
        {
            if (target == _current)
                return;

            _current?.Deselect();
            _current = target;
            _current?.Select();
        }

        private void Deselect()
        {
            _current?.Deselect();
            _current = null;
            EventBus<DeselectEvent>.Raise(new DeselectEvent());
        }

        #endregion
    }
}
