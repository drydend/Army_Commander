using MVC;
using Reactivity.Fields;

namespace Units.Models {
    public class UnitsModel : IDependency {
        public UnitGroupModel[] groups;
        
        public ObservedList<UnitModel> all;
    }
}