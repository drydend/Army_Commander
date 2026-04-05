using MVC.Bind;
using Reactivity.Fields;
using Weapon.Models;
using Weapon.Views;

namespace Weapon.Binds {
    public class RifleBind : Binder<RifleModel> {
        private readonly RifleWeaponView _view;
        
        public RifleBind(RifleWeaponView view) {
            _view = view;
        }
        
        protected override void Bind(RifleModel model) {
            
            model.bullet = _view.bulletConfig;
            model.config = _view.baseConfig;
            
            model.shoot = new InputListener();
        }
    }
}