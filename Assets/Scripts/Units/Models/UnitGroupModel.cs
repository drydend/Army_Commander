using MVC;
using Reactivity.Fields;

namespace Units.Models {
    public class UnitGroupModel : IDependency {
        public Observed<State> state;
        public ObservedList<UnitModel> units;
        
        public enum State {
            Idle,
            Attacking,
        }
    }
}