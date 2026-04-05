using Behaviour.Nodes;
using Behaviour.Strategy;
using Reactivity.Fields;
using Units.Models;

namespace Units.Controllers.Strategies {
    public class RangeUnitIdleStrategy : IStrategy {
        private readonly RangeUnitModel _model;
        
        public RangeUnitIdleStrategy(RangeUnitModel model) {
            _model = model;
        }
        
        public Node.Status Process() {
            _model.state.TrySet(RangeUnitModel.State.Idle);
            return Node.Status.Success;
        }
    }
}