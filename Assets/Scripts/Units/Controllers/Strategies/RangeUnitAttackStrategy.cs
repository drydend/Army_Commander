using Behaviour.Nodes;
using Behaviour.Strategy;
using Reactivity.Fields;
using Units.Models;
using UnityEngine;

namespace Units.Controllers.Strategies {
    public class RangeUnitAttackStrategy : IStrategy {
        private readonly RangeUnitModel _model;
        
        public RangeUnitAttackStrategy(RangeUnitModel model) {
            _model = model;
        }
        
        public Node.Status Process() {
            _model.state.TrySet(RangeUnitModel.State.Attack);
            
            if (_model.target.value != null) {
                Vector3 lookDirection = _model.target.value.position - _model.position;
                lookDirection.y = 0;
                lookDirection.Normalize();
                
                if (lookDirection != Vector3.zero) {
                    _model.lookDirection.TrySet(lookDirection);
                }
            }
            
            if (_model.attackCompleted) {
                return Node.Status.Success;
            } else {
                return Node.Status.Running;
            }
        }
        
        public void Reset() {
            _model.attackCompleted = false;
        }
    }
}