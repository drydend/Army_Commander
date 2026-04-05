using Barracks.Models;
using Buildings.Controllers;
using MVC.Controllers;

namespace Barracks.Controllers {
    public class BarracksController : BuildingController<BarrackModel> {
        protected override IController[] CreateControllers(BarrackModel model) {
            return new IController[] {
                new BarrackSpawnController(model),
            };
        }
    }
}