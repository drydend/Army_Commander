using System.Collections.Generic;
using AssemblyArea.Bind;
using AssemblyArea.Models;
using AssemblyArea.Views;
using Barracks.Binds;
using Barracks.Views;
using Buildings.Models;
using Buildings.Views;
using MVC.Bind;
using MVC.Contexts;
using Reactivity.Fields;

namespace Buildings.Binds {
    public class BuildingsBind : Binder<BuildingsModel> {
        private readonly BuildingsViewPool _views;
        
        public BuildingsBind() {
            ProjectContext.data.Get(out _views);
        }
        
        protected override void Bind(BuildingsModel model) {
            model.all = new ObservedList<BuildingModel>(_views.views.Length);
            
            for (int buildingId = 0; buildingId < _views.views.Length; buildingId++) {
                model.all.Add(Bind(_views.views[buildingId]));
            }
            
            model.assemblyAreas = new List<AssemblyAreaModel>();
            
            for (int i = 0; i < model.all.count; i++) {
                if (model.all[i] is AssemblyAreaModel area) {
                    model.assemblyAreas.Add(area);
                }
            }
        }
        
        private BuildingModel Bind(BuildingView view) {
            switch (view) {
                case BarrackView barrackView: return new BarrackBind(barrackView).Bind();
                case AssemblyAreaView assemblyAreaView: return new AssemblyAreaBind(assemblyAreaView).Bind();
            }
            
            return null;
        }
    }
}