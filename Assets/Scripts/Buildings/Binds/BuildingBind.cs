using Buildings.Models;
using Buildings.Views;
using Economy;
using MVC.Bind;
using Reactivity.Fields;

namespace Buildings.Binds {
    public class BuildingBind<T> : Binder<T> where T : BuildingModel, new() {
        private readonly BuildingView _view;
        
        public BuildingBind(BuildingView view) {
            _view = view;
        }
        
        protected override void Bind(T model) {
            model.view = _view;
            model.sourcePosition = _view.transform;
            model.cost = new Observed<Money>(_view.buildingConfig.cost);
            model.state = new Observed<BuildingModel.State>(_view.buildingConfig.defaultState);
        }
    }
}