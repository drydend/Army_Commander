using Global;
using MVC;
using Reactivity.Fields;

namespace ProjectCamera.Models {
    public class CameraFollowModel : IDependency {
        public Observed<IPosition> target;
    }
}