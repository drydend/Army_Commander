using MVC;
using Reactivity.Fields;

namespace Bullets.Models {
    public class BulletsModel : IDependency {
        public ObservedList<BulletModel> all;
    }
}