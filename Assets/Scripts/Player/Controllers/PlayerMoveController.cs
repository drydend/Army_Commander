using MVC.Contexts;
using MVC.Controllers;
using MVC.Loop;
using Player.Models;
using ProjectInput.Models;
using UnityEngine;

namespace Player.Controllers {
    public class PlayerMoveController : IController, IApplyResolving, IUnload {
        private readonly InputModel _input;
        private readonly PlayerModel _player;
        
        public PlayerMoveController() {
            ProjectContext.data.Get(out _input);
            ProjectContext.data.Get(out _player);
        }
        
        public void ApplyResolving() {
            _input.onMoveFinish.AddListener(MoveEnd);
            _input.onMove.AddListener(OnMove);
        }
        
        public void Unload() {
            _input.onMove.RemoveListener(OnMove);
            _input.onMoveFinish.RemoveListener(MoveEnd);
        }
        
        private void MoveEnd() {
            _player.moveDeltaNormalized.Set(Vector3.zero);
        }
        
        private void OnMove(Vector2 direction, float velocity) {
            if (_player.state.value == PlayerModel.State.Dead) {
                _player.moveDeltaNormalized.Set(Vector3.zero);
                return;
            }
            
            if (direction == Vector2.zero) {
                return;
            }
            
            Vector3 direction3 = new Vector3(direction.x, 0, direction.y);
            direction3 = Quaternion.AngleAxis(45, Vector3.up) * direction3;
            
            Vector3 moveDelta = direction3 * velocity * _player.data.speed * Time.deltaTime;
            
            _player.characterController.Move(moveDelta);
            _player.moveDeltaNormalized.Set(moveDelta.normalized);
        }
    }
}