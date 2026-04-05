using AssemblyArea.Models;
using AssemblyArea.Views;
using Barracks.Models;
using Barracks.Views;
using Buildings.Models;
using MVC;
using MVC.Contexts;
using MVC.Loop;
using MVC.Utilities;
using MVC.Views;
using UnityEngine;

namespace Buildings.Views {
    public class BuildingsViewPool : View, IDependency, IApplyResolving, IGeneratedSceneContext {
        [field: SerializeField]
        public BuildingView[] views;
        
        private BuildingsModel _models;
        
        public void ApplyResolving() {
            ProjectContext.data.Get(out _models);
            
            for (int buildingId = 0; buildingId < views.Length; buildingId++) {
                ConnectBuilding(views[buildingId], _models.all[buildingId]);
            }
        }
        
        private void ConnectBuilding(BuildingView view, BuildingModel model) {
            switch (view) {
                case BarrackView barrackView: barrackView.Construct(model as BarrackModel); break;
                case AssemblyAreaView assemblyAreaView: assemblyAreaView.Construct(model as AssemblyAreaModel); break;
            }
            
            this.Connect(view);
        }
        
    #if UNITY_EDITOR
        [ContextMenu(InspectorNames.SOFT_RESET)]
        public override void Reset() {
            base.Reset();
            
            views = FindObjectsByType<BuildingView>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            
            for (int buildingId = 0; buildingId < views.Length; buildingId++) {
                views[buildingId].Reset();
            }
            
        }
    #endif
    }
}