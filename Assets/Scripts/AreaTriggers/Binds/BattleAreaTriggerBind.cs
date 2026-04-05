using AreaTriggers.Models;
using MVC.Bind;
using Reactivity.Fields;

namespace AreaTriggers.Binds {
    public class BattleAreaTriggerBind : Binder<BattleAreaTriggerModel> {
        protected override void Bind(BattleAreaTriggerModel model) {
            base.Bind(model);
            
            model.timeToStartDelay = 2f;
            model.timeToStartLeft = new Observed<float>(0);
            
            model.onPlayerEnter = new InputListener();
            model.onPlayerExit = new InputListener();
        }
    }
}