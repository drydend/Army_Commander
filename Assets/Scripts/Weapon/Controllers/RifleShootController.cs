using System;
using Bullets.Binds;
using Bullets.Models;
using MVC;
using MVC.Contexts;
using MVC.Loop;
using Reactivity.Fields;
using Units.Models;
using UnityEngine;
using Weapon.Models;

namespace Weapon.Controllers {
    public class RifleShootController : WeaponController, IApplyResolving, IUnload {
        private readonly IBulletEmitter _bulletEmitter;
        private readonly RifleModel _model;
        private readonly BulletsModel _bullets;
        
        
        public RifleShootController(IBulletEmitter bulletEmitter, Observed<GroupType> group, RifleModel model) : base(group, bulletEmitter) {
            _bulletEmitter = bulletEmitter;
            _model = model;
            ProjectContext.data.Get(out _bullets);
        }
        
        public void ApplyResolving() => _model.shoot.AddListener(ShootBullet);
        
        public void Unload() => _model.shoot.RemoveListener(ShootBullet);
        
        private void ShootBullet() {
            BulletModel bullet = new BulletBind(_model.bullet, _source, _group).Bind();
            bullet.position.Set(_model.config.bulletSourcePosition.position);
            
            if (_bulletEmitter.target.value != null) {
                Vector3 direction = _bulletEmitter.target.value.position - bullet.position.value;
                direction.y += _model.config.spreading;
                
                if (direction.magnitude < 0.1f) {
                    return;
                }
                
                bullet.direction.Set(direction.normalized);
            } else {
                if (_bulletEmitter.lookDirection.value.magnitude < 0.1f) {
                    return;
                }
                
                Vector3 direction = _bulletEmitter.lookDirection.value.normalized;
                direction.y = -0.2f;
                
                bullet.direction.Set(direction);
            }
            
            _bullets.all.Add(bullet);
        }
    }
}