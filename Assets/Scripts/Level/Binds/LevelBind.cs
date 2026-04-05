using Level.Model;
using MVC.Bind;
using Reactivity.Fields;

namespace Level.Binds {
    public class LevelBind : Binder<LevelModel> {
        protected override void Bind(LevelModel model) {
            model.playState = new Observed<LevelModel.PlayState>();
        }
    }
}