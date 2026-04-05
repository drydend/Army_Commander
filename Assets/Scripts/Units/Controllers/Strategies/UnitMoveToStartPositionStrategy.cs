using Behaviour.Nodes;
using Behaviour.Strategy;
using Reactivity.Fields;
using Units.Models;
using UnityEngine;

namespace Units.Controllers.Strategies {
    public class UnitMoveToStartPositionStrategy  : IStrategy {
        private readonly RangeUnitModel _model;
        private readonly float _stopingDistance;
        
        public UnitMoveToStartPositionStrategy(RangeUnitModel model, float stopingDistance = 0.25f) {
            _model = model;
            _stopingDistance = stopingDistance;
        }
        
        public Node.Status Process() {
            _model.agent.isStopped = false;
            
            if (Vector3.Distance(_model.position, _model.spawnPosition.position) < _stopingDistance) {
                _model.agent.isStopped = true;
                return Node.Status.Success;
            } else {
                _model.agent.isStopped = false;
                _model.state.TrySet(RangeUnitModel.State.Move);
                _model.agent.SetDestination(_model.spawnPosition.position);
                
                return Node.Status.Running;
            }
        }
        
        public void Reset() {
            _model.agent.isStopped = true;
        }
    }
}