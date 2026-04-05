using System;
using Units.Models;
using UnityEngine;
using Weapon.Models;
using Weapon.Views;

namespace Units.Views {
    public class RangeUnitView : UnitView<RangeUnitModel> {
        private static readonly int _state = Animator.StringToHash("State");
        
        [field: SerializeField]
        public RangeUnitConfig rangeUnitConfig { get; private set; }
        
        [field: SerializeField]
        public WeaponView weapon { get; private set; }
        
        [field: SerializeField]
        private AnimationEvents _events;
        
        public override void Construct(RangeUnitModel model) {
            base.Construct(model);
            
            ApplyState(_model.state);
            _model.state.AddListener(ApplyState);
            _events.onShootCompleted += _model.shootCompleted.Send;
            
            this.ConnectWeapon(weapon, _model.weapon);
        }
        
        public override void Unload() {
            base.Unload();
            
            _events.onShootCompleted -= _model.shootCompleted.Send;
            _model.state.RemoveListener(ApplyState);
        }
        
        private void ApplyState(RangeUnitModel.State state) {
            if (state == RangeUnitModel.State.Dead) {
                ToDead();
            }
            
            animator.SetInteger(_state, (int)state);
        }
    }
}