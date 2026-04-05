using Level.Model;
using MVC.Bind;
using Reactivity.Fields;

namespace Level.Binds {
    public class WinWindowBind : Binder<LevelWinWindowModel> {
        protected override void Bind(LevelWinWindowModel model) {
            model.isVisible = new Observed<bool>(false);
            model.restart = new InputListener();
        }
    }
}