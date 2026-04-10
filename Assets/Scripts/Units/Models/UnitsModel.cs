using MVC;
using Reactivity.Fields;

namespace Units.Models {
    public class UnitsModel : IDependency {
        public ObservedList<UnitModel> all;
    }
}