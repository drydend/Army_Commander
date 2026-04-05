using System;
using MVC.Controllers;
using MVC.Extensions;
using MVC.Loop;
using Units.Models;
using Weapon.Controllers;
using Weapon.Models;

namespace Units.Controllers.Range {
    public class RangeUnitAttackController : IController, IApplyResolving, IUnload {
        private readonly RangeUnitModel _model;
        
        public RangeUnitAttackController(RangeUnitModel model) {
            _model = model;
        }
        
        public void ApplyResolving() {
            AddWeaponController();
            
            _model.shootCompleted.AddListener(AttackCompleted);
        }
        
        public void Unload() {
            _model.shootCompleted.RemoveListener(AttackCompleted);
        }
        
        private void AttackCompleted() => _model.attackCompleted = true;
        
        private void AddWeaponController() => this.Connect(CreateWeaponController(_model.weapon));
        
        private IController CreateWeaponController(WeaponModel model) {
            switch (model) {
                case RifleModel rifleModel: return new RifleShootController(_model, _model.group, rifleModel);
            }
            
            return null;
        }
    }
}