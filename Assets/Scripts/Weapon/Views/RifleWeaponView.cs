using MVC.Loop;
using Sounds.Service;
using UnityEngine;
using Weapon.Models;

namespace Weapon.Views {
    public class RifleWeaponView : WeaponView<RifleModel>, IUnload {
        [field: SerializeField]
        public BulletConfig bulletConfig { get; private set; }
        
        [field: SerializeField]
        private AnimationEvents _events;
        
        private RifleModel _model;
        
        public override void Construct(RifleModel model) {
            _model = model;
            
            _events.onShoot += Shoot;
        }
        
        public override void Unload() => _events.onShoot -= Shoot;
        
        private void Shoot() {
            SoundService.instance.PlaySfx(SoundService.parameters.shoot);
            _model.shoot.Send();
        }
    }
}