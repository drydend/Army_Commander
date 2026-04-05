using MVC.Contexts;
using MVC.Loop;
using MVC.Utilities;
using ProjectInput.Models;
using Reactivity.Fields;
using UI;
using UnityEngine;

namespace ProjectInput.Views {
    [RequireComponent(typeof(Canvas))]
    public sealed class InputCanvasView : CanvasUI, IInit, IApplyResolving, ITick, IUnload {
        [field: SerializeField]
        private StickView _stick;
        
        [field: SerializeField]
        private StickInputArea _stickInput;
        
        private InputModel _input;
        
        public void Init() {
            _stick.Init();
            _stickInput.Init(_stick.radius);
        }
        
        public void ApplyResolving() {
            ProjectContext.data.Get(out _input);
            
            _stickInput.SetState(_input.enabled.value);
            UpdateStickVisibility(_input.stickVisibility.value);
            
            _input.enabled.AddListener(SetActiveState);
            _input.clearInput.AddListener(_stickInput.ClearInput);
            
            _input.onMoveStart.AddListener(_stick.Show);
            _input.onMove.AddListener(_stick.SetSubStickPosition);
            _input.onMoveFinish.AddListener(_stick.HideAndResetPosition);
            
            _input.stickVisibility.AddListener(UpdateStickVisibility);
            
            _stickInput.Contruct(OnDown, OnHold, OnMoveEnd);
        }
        
        public override void BeginPlay() {
            base.BeginPlay();
            _stick.Hide();
        }
        
        public void Tick() => _stickInput.Tick();
        
        public void Unload() {
            _input.enabled.RemoveListener(SetActiveState);
            _input.clearInput.RemoveListener(_stickInput.ClearInput);
            
            _input.onMoveStart.RemoveListener(_stick.Show);
            _input.onMove.RemoveListener(_stick.SetSubStickPosition);
            _input.onMoveFinish.RemoveListener(_stick.HideAndResetPosition);
            
            _input.stickVisibility.RemoveListener(UpdateStickVisibility);
        }
        
        private void SetActiveState(bool isActive) {
            _stickInput.SetInteractable(isActive);
            _stickInput.SetState(isActive);
            UpdateStickVisibility(isActive);
        }
        
        private void UpdateStickVisibility(bool isActive) {
            if (_input.stickVisibility.value == false) {
                _stick.SetVisibility(false);
            } else {
                _stick.SetVisibility(isActive);
            }
        }
        
        private void OnDown(Vector2 newPosition) {
            _stick.Show();
            _stick.SetPosition(newPosition);
            _stick.ResetSubStickPosition();
            _input.onMoveStart.Send();
        }
        
        private void OnHold(Vector2 direction, float force) {
            _input.hasInput.TrySet(direction != Vector2.zero);
            _input.onMove.Send(direction, force);
        }
        
        private void OnMoveEnd() {
            _input.hasInput.TrySet(false);
            _input.onMoveFinish.Send();
        }
        
    #if UNITY_EDITOR
        [ContextMenu(InspectorNames.SOFT_RESET)]
        public override void Reset() {
            _stick = GetComponentInChildren<StickView>();
            _stickInput = GetComponentInChildren<StickInputArea>();
            base.Reset();
        }
    #endif
    }
}