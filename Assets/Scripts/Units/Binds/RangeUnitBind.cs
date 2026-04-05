using Reactivity.Fields;
using Units.Models;
using Units.Views;
using UnityEngine;
using Weapon.Binds;

namespace Units.Binds {
    public class RangeUnitBind : UnitBaseBind<RangeUnitModel> {
        private readonly RangeUnitView _view;
        
        public RangeUnitBind(RangeUnitView view, Vector3 spawnPoint) :base(view, spawnPoint) {
            _view = view;
        }
        
        protected override void Bind(RangeUnitModel model) {
            base.Bind(model);
            
            model.state = new Observed<RangeUnitModel.State>(RangeUnitModel.State.Idle);
            model.rangeConfig = _view.rangeUnitConfig;
            model.weapon = new WeaponBind(_view.weapon).Bind();
            
            model.attackCompleted = false;
            model.shootCompleted = new InputListener();
        }
    }
}