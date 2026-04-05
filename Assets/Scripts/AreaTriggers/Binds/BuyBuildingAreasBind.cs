using AreaTriggers.Models;
using AreaTriggers.Views;
using MVC.Bind;
using MVC.Contexts;

namespace AreaTriggers.Binds {
    public class BuyBuildingAreasBind : Binder<BuyBuildingsAreaModel> {
        private readonly BuyBuildingAreaViewPool _pool;
        
        public BuyBuildingAreasBind() {
            ProjectContext.data.Get(out _pool);
        }
        
        protected override void Bind(BuyBuildingsAreaModel model) {
            model.all = new BuyBuildingAreaModel[_pool.views.Length];
            
            for (int modelId = 0; modelId < _pool.views.Length; modelId++) {
                model.all[modelId] = new BuyBuildingAreaBind(_pool.views[modelId]).Bind();
            }
        }
    }
}