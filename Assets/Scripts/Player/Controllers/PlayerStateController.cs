using MVC.Contexts;
using MVC.Controllers;
using MVC.Loop;
using Player.Models;
using Reactivity.Fields;

namespace Player.Controllers {
    public class PlayerStateController : IController, ILateTick {
        private PlayerModel _model;
        
        public PlayerStateController() {
            ProjectContext.data.Get(out _model);
        }
        
        public void LateTick() {
            if (_model.target.value != null) {
                _model.state.TrySet(PlayerModel.State.Attack);
            } else if (_model.moveDeltaNormalized.value.sqrMagnitude > 0) {
                _model.state.TrySet(PlayerModel.State.Run);
            } else {
                _model.state.TrySet(PlayerModel.State.Idle);
            }
        }
    }
}