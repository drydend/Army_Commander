using AreaTriggers.Models;
using AreaTriggers.Views;
using Economy;
using MVC.Bind;
using MVC.Contexts;
using Reactivity.Fields;

namespace AreaTriggers.Binds {
    public class PlayerUpgradeAreBind : Binder<PlayerUpgradeAreaTriggerModel> {
        private PlayerUpgradeAreaTrigger _view;
        
        public PlayerUpgradeAreBind() {
            ProjectContext.data.Get(out _view);
        }
        
        protected override void Bind(PlayerUpgradeAreaTriggerModel model) {
            base.Bind(model);
            
            model.coinTarget = _view.goldMoneyTarget;
            model.storage = new Observed<Money>();
            model.targetMoney = new Observed<Money>();
            model.predictedStorage = new Observed<Money>();
            
            model.onPlayerEnter = new InputListener();
            model.onPlayerExit = new InputListener();
        }
    }
}