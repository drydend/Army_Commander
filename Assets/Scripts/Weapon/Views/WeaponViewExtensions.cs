using Weapon.Models;

namespace Weapon.Views {
    public static class WeaponViewExtensions {
        public static void ConnectWeapon(this View parent, WeaponView view, WeaponModel model) {
            switch (view) {
                case RifleWeaponView rifleWeaponView:
                    rifleWeaponView.Construct(model as RifleModel);
                    parent.Connect(rifleWeaponView);
                    break;
            }
        }
    }
}