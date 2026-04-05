using Behaviour.Nodes;
using Behaviour.Strategy;
using Units.Models;
using UnityEngine;

namespace Units.Controllers.Strategies {
    public class UnitRotateTowardsTargetStrategy : IStrategy {
        private const float _STOPING_ANGLE = 5f;
        
        private readonly UnitModel _model;
        
        public UnitRotateTowardsTargetStrategy(UnitModel model) {
            _model = model;
        }
        
        public Node.Status Process() {
            if (_model.target.value == null) {
                return Node.Status.Failure;
            }
            
            Vector3 targetDir = _model.target.value.position - _model.position;
            targetDir.y = 0f;
            
            if (targetDir == Vector3.zero) {
                return Node.Status.Success;
            }
            
            Vector3 current = _model.lookDirection.value;
            current.y = 0f;
            
            if (current == Vector3.zero) {
                current = Vector3.forward;
            }
            
            current.Normalize();
            targetDir.Normalize();
            
            float angle = Vector3.SignedAngle(current, targetDir, Vector3.up);
            
            if (Mathf.Abs(angle) <= _STOPING_ANGLE) {
                return Node.Status.Success;
            }
            
            float maxDelta = _model.agent.angularSpeed * Time.deltaTime;
            float clamped = Mathf.Clamp(angle, -maxDelta, maxDelta);
            
            Quaternion rotation = Quaternion.AngleAxis(clamped, Vector3.up);
            Vector3 result = rotation * current;
            
            _model.lookDirection.Set(result.normalized);
            
            return Node.Status.Running;
        }
    }
}