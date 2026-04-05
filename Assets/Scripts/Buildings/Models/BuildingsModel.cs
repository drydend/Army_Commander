using System.Collections.Generic;
using AssemblyArea.Models;
using MVC;
using Reactivity.Fields;

namespace Buildings.Models {
    public class BuildingsModel : IDependency {
        public List<AssemblyAreaModel> assemblyAreas;
        
        public ObservedList<BuildingModel> all;
    }
}