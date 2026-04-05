using Barracks.Models;
using Barracks.Views;
using Buildings.Binds;
using Reactivity.Fields;

namespace Barracks.Binds {
    public class BarrackBind : BuildingBind<BarrackModel> {
        private BarrackView _view;
        
        public BarrackBind(BarrackView view) : base(view) {
            _view = view;
        }
        
        protected override void Bind(BarrackModel model) {
            base.Bind(model);
            
            model.config = _view.barrackConfig;
            model.timeLeft = new Observed<float>();
            model.onSpawn = new InputListener();
        }
    }
}