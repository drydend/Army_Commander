using MVC.Bind;
using MVC.Contexts;
using PlayerLevel.Models;
using PlayerLevel.Parameters;
using Reactivity.Fields;

namespace PlayerLevel.Binds {
    public class PlayerLevelModelBind : Binder<PlayerLevelModel> {
        private readonly PlayerParameters _parameters;
        
        public PlayerLevelModelBind() {
            ProjectContext.data.Get(out _parameters);
        }
        
        protected override void Bind(PlayerLevelModel model) {
            model.levelConfigs = _parameters.levels;
            
            model.level = new Observed<int>(0);
        }
    }
}