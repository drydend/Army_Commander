using Bullets.Models;
using Global;
using Global.Views;
using MVC.Controllers;
using MVC.Loop;
using UnityEngine;

namespace Bullets.Controllers {
    public class BulletHitController : IController, IApplyResolving, IUnload {
        private readonly BulletModel _model;
        
        public BulletHitController(BulletModel model) {
            _model = model;
        }
        
        public void ApplyResolving() => _model.onHit.AddListener(OnHit);
        
        public void Unload() => _model.onHit.RemoveListener(OnHit);
        
        private void OnHit(RaycastHit hit) {
            ApplyDamage(hit);
            
            _model.position.Set(hit.point);
            _model.destroy.Send();
        }
        
        private void ApplyDamage(RaycastHit hit) {
            if (hit.collider.TryGetComponent(out DamageableView damageableView)) {
                IDamageable model = damageableView.damageable;
                
                if (model.group.value == _model.group) {
                    return;
                }
                
                model.takeDamage.Send(_model.config.damage);
            }
        }
    }
}