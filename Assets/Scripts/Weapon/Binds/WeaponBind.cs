using MVC.Bind;
using Weapon.Models;
using Weapon.Views;

namespace Weapon.Binds {
    public class WeaponBind : Binder<WeaponModel> {
        private readonly WeaponView _view;
        
        public WeaponBind(WeaponView view) {
            _view = view;
        }
        
        protected override WeaponModel New() {
            switch (_view) {
                case RifleWeaponView rifleWeaponView: return new RifleBind(rifleWeaponView).Bind(); break;
            }
            
            return null;
        }
    }
}