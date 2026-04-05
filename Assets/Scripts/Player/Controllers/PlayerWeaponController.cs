using MVC.Contexts;
using MVC.Controllers;
using MVC.Extensions;
using MVC.Loop;
using Player.Models;
using Weapon.Controllers;
using Weapon.Models;

namespace Player.Controllers {
    public class PlayerWeaponController : IController, IApplyResolving {
        private readonly PlayerModel _model;
        
        public PlayerWeaponController() {
            ProjectContext.data.Get(out _model);
        }
        
        public void ApplyResolving() {
            AddWeaponController();
        }
        
        private void AddWeaponController() => this.Connect(CreateWeaponController(_model.weapon));
        
        private IController CreateWeaponController(WeaponModel model) {
            switch (model) {
                case RifleModel rifleModel: return new RifleShootController(_model, _model.group, rifleModel);
            }
            
            return null;
        }
    }
}