using Bullets.Models;
using MVC.Bind;
using Reactivity.Fields;

namespace Bullets.Binds {
    public class BulletsBind : Binder<BulletsModel> {
        protected override void Bind(BulletsModel model) {
            model.all = new ObservedList<BulletModel>();
        }
    }
}