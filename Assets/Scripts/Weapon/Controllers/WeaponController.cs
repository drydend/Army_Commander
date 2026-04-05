using MVC;
using MVC.Controllers;
using Reactivity.Fields;
using Units.Models;

namespace Weapon.Controllers {
    public abstract class WeaponController : IController {
        protected readonly IDependency _source;
        protected readonly Observed<GroupType> _group;
        
        protected WeaponController(Observed<GroupType> group, IDependency source) {
            _group = group;
            _source = source;
        }
    }
}