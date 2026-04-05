using Bullets.Models;
using MVC;
using MVC.Bind;
using Reactivity.Fields;
using Units.Models;
using UnityEngine;
using Weapon.Views;

namespace Bullets.Binds {
    public class BulletBind : Binder<BulletModel> {
        private readonly BulletConfig _config;
        private readonly IDependency _source;
        private readonly GroupType _group;
        
        public BulletBind(BulletConfig config, IDependency source, GroupType group) {
            _config = config;
            _source = source;
            _group = group;
        }
        
        protected override void Bind(BulletModel model) {
            model.config = _config;
            
            model.group = _group;
            model.source = _source;
            model.position = new Observed<Vector3>(Vector3.zero);
            model.direction = new Observed<Vector3>(Vector3.forward);
            
            model.onHit = new InputListener<RaycastHit>();
            model.destroy = new InputListener();
        }
    }
}