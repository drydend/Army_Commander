using Behaviour.Nodes;
using Behaviour.Strategy;
using Reactivity.Fields;
using Units.Models;
using UnityEngine;

namespace Units.Controllers.Strategies {
    public class RangeUnitFollowStrategy : IStrategy {
        private readonly RangeUnitModel _model;
        private readonly float _stopingDistance;
        
        public RangeUnitFollowStrategy(RangeUnitModel model, float stopingDistance = 0.5f) {
            _model = model;
            _stopingDistance = stopingDistance;
        }
        
        public Node.Status Process() {
            if (_model.target.value == null) {
                return Node.Status.Failure;
            }
            
            _model.agent.isStopped = false;
            
            if (Vector3.Distance(_model.position, _model.target.value.position) < _stopingDistance) {
                _model.agent.isStopped = true;
                return Node.Status.Success;
            } else {
                _model.agent.isStopped = false;
                _model.state.TrySet(RangeUnitModel.State.Move);
                _model.agent.SetDestination(_model.target.value.position);
                
                return Node.Status.Running;
            }
        }
        
        public void Reset() {
            _model.agent.isStopped = true;
        }
    }
}