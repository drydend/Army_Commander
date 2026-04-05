using System;
using AssemblyArea.Models;
using Buildings.Controllers;
using MVC.Controllers;

namespace AssemblyArea.Controllers {
    public class AssembliesController : BuildingController<AssemblyAreaModel> {
        protected override IController[] CreateControllers(AssemblyAreaModel model) {
            return new IController[] {
                new AssemblyAreaLevelController(model),
                new AssemblyAreaEmptyPointsController(model),
            };
        }
    }
}