using AreaTriggers.Models;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Extensions;
using MVC.Loop;

namespace AreaTriggers.Controllers.BuyBuildingArea {
    public class BuyBuildingAreasController : IController, IBeginPlay {
        private readonly BuyBuildingsAreaModel _model;
        
        public BuyBuildingAreasController() {
            ProjectContext.data.Get(out _model);
        }
        
        public void BeginPlay() {
            for (int triggerId = 0; triggerId < _model.all.Length; triggerId++) {
                this.Connect(new MoneyTriggerController<BuyBuildingAreaModel>(_model.all[triggerId]));
                this.Connect(new BuyBuildingAreaController(_model.all[triggerId]));
            }
        }
    }
}