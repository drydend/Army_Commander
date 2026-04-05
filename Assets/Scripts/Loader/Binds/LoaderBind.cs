using Loader.Models;
using MVC.Bind;
using Reactivity.Fields;

namespace Loader.Binds {
    public class LoaderBind : Binder<LoaderModel> {
        protected override void Bind(LoaderModel model) {
            model.open = new InputListener();
            model.openCompleted = new InputListener();
            model.close = new InputListener();
        }
    }
}