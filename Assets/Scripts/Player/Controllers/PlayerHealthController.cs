using System;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Loop;
using Player.Models;
using Reactivity.Fields;

namespace Player.Controllers {
    public class PlayerHealthController : IController, IApplyResolving, IUnload {
        private PlayerModel _model;
        
        public PlayerHealthController() {
            ProjectContext.data.Get(out _model);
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
                _model.state.Set(PlayerModel.State.Dead);
            }
        }
        
        private void TakeDamage(int damage) => _model.currentHealth.SubtractValueLimit(damage);
    }
}