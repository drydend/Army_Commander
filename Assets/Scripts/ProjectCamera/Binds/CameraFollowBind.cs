using System;
using Global;
using MVC.Bind;
using MVC.Contexts;
using Player.Models;
using ProjectCamera.Models;
using Reactivity.Fields;

namespace ProjectCamera.Binds {
    public class CameraFollowBind : Binder<CameraFollowModel> {
        private readonly PlayerModel _player;
        
        public CameraFollowBind() {
            ProjectContext.data.Get(out _player);
        }
        
        protected override void Bind(CameraFollowModel model) {
            model.target = new Observed<IPosition>(_player);
        }
    }
}