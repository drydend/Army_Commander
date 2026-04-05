using MVC;
using Reactivity.Fields;
using Weapon.Views;

namespace Weapon.Models {
    public class WeaponModel : IDependency {
        public WeaponConfig config;
        public InputListener shoot;
    }
}