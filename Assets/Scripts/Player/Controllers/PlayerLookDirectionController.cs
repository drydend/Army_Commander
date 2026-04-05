using MVC.Contexts;
using MVC.Controllers;
using MVC.Loop;
using Player.Models;
using UnityEngine;

namespace Player.Controllers {
    public class PlayerLookDirectionController : IController, ITick {
        private readonly PlayerModel _model;
        
        public PlayerLookDirectionController() {
            ProjectContext.data.Get(out _model);
        }
        
        public void Tick() {
            if (_model.state.value == PlayerModel.State.Dead) {
                return;
            }
            
            float maxDelta = _model.data.rotationSpeed * Time.deltaTime;
            
            Vector3 current = _model.lookDirection;
            current.y = 0f;
            
            if (current == Vector3.zero) {
                current = Vector3.forward;
            }
            
            current.Normalize();
            
            if (_model.target.value == null) {
                Vector3 move = _model.moveDeltaNormalized.value;
                move.y = 0f;
                
                if (move == Vector3.zero) {
                    return;
                }
                
                move.Normalize();
                
                float angle = Vector3.SignedAngle(current, move, Vector3.up);
                float clamped = Mathf.Clamp(angle, -maxDelta, maxDelta);
                
                Quaternion rotation = Quaternion.AngleAxis(clamped, Vector3.up);
                Vector3 result = rotation * current;
                
                _model.lookDirection.Set(result.normalized);
            } else {
                Vector3 targetDir = _model.target.value.position - _model.position;
                targetDir.y = 0f;
                
                if (targetDir == Vector3.zero) {
                    return;
                }
                
                targetDir.Normalize();
                
                float angle = Vector3.SignedAngle(current, targetDir, Vector3.up);
                float clamped = Mathf.Clamp(angle, -maxDelta, maxDelta);
                
                Quaternion rotation = Quaternion.AngleAxis(clamped, Vector3.up);
                Vector3 result = rotation * current;
                
                _model.lookDirection.Set(result.normalized);
            }
        }
    }
}