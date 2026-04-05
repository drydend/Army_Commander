using MVC.Controllers;
using Units.Controllers.Behaviour;
using Units.Controllers.Range;
using Units.Models;

namespace Units.Controllers {
    public class RangeUnitController : UnitController<RangeUnitModel> {
        protected override IController[] CreateControllers(RangeUnitModel model) {
            return new IController[] {
                new RangeUnitBehaviourController(model),
                new UnitDeathRewardController(model),
                new UnitHealthController(model),
                new RangeUnitAttackController(model),
                new RangeUnitAttackTargetController(model),
            };
        }
    }
}