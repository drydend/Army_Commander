using AreaTriggers.Models;
using AreaTriggers.Views;
using Buildings.Models;
using Economy;
using MVC.Bind;
using MVC.Contexts;
using Reactivity.Fields;

namespace AreaTriggers.Binds {
    public class BuyBuildingAreaBind : Binder<BuyBuildingAreaModel> {
        private readonly BuildingsModel _buildings;
        private readonly BuyBuildingAreaView _view;
        
        public BuyBuildingAreaBind(BuyBuildingAreaView view) {
            _view = view;
            ProjectContext.data.Get(out _buildings);
        }
        
        protected override void Bind(BuyBuildingAreaModel model) {
            base.Bind(model);
            Money price = _view.price;
            model.price = price;
            model.building = _buildings.GetModel(_view.building);
            
            model.coinTarget = _view.goldMoneyTarget;
            model.targetMoney = new Observed<Money>(price);
            model.storage = new Observed<Money>(new Money(price.type, 0, 0));
            model.predictedStorage = new Observed<Money>(new Money(price.type, 0, 0));
            
            model.onPlayerEnter = new InputListener();
            model.onPlayerExit = new InputListener();
        }
    }
}