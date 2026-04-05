using AreaTriggers.Models;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Extensions;
using MVC.Loop;

namespace AreaTriggers.Controllers {
    public class PlayerUpgradeAreaController : IController, IBeginPlay {
        private readonly PlayerUpgradeAreaTriggerModel _model;
        
        public PlayerUpgradeAreaController() {
            ProjectContext.data.Get(out _model);
        }
        
        public void BeginPlay() {
            this.Connect(new MoneyTriggerController<PlayerUpgradeAreaTriggerModel>(_model));
            this.Connect(new PlayerUpgradeAreaTargetController(_model));
        }
    }
}