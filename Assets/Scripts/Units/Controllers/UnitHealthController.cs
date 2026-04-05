using System;
using MVC.Controllers;
using MVC.Loop;
using Reactivity.Fields;
using Units.Models;

namespace Units.Controllers {
    public class UnitHealthController : IController, IApplyResolving, IUnload {
        private readonly UnitModel _model;
        
        public UnitHealthController(UnitModel model) {
            _model = model;
        }
        
        public void ApplyResolving() {
            _model.takeDamage.AddListener(TakeDamage);
            _model.currentHealth.AddListener(OnHealthChanged);
        }
        
        public void Unload() {
            _model.takeDamage.RemoveListener(TakeDamage);
            _model.currentHealth.RemoveListener(OnHealthChanged);
        }
        
        private void OnHealthChanged(int health) {
            if (health <= 0) {
                ToDeadState();
                _model.onDied.Send();
            }
        }
        
        private void TakeDamage(int damage) => _model.currentHealth.SubtractValueLimit(damage);
        
        private void ToDeadState() {
            switch (_model) {
                case RangeUnitModel rangeUnitModel: rangeUnitModel.state.Set(RangeUnitModel.State.Dead); break;
            }
        }
    }
}