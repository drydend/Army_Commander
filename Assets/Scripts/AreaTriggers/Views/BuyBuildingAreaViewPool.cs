using System;
using AreaTriggers.Models;
using MVC;
using MVC.Contexts;
using MVC.Loop;
using MVC.Utilities;
using MVC.Views;
using UnityEngine;

namespace AreaTriggers.Views {
    public class BuyBuildingAreaViewPool : View, IApplyResolving, IGeneratedSceneContext, IDependency {
        [field: SerializeField]
        public BuyBuildingAreaView[] views;
        
        private BuyBuildingsAreaModel _model;
        
        public void ApplyResolving() {
            ProjectContext.data.Get(out _model);
            
            for (int i = 0; i < views.Length; i++) {
                BuyBuildingAreaView view = views[i];
                view.Construct(_model.all[i]);
                this.Connect(view);
            }
        }
        
    #if UNITY_EDITOR
        [ContextMenu(InspectorNames.SOFT_RESET)]
        public override void Reset() {
            views = FindObjectsByType<BuyBuildingAreaView>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            
            for (int buildingId = 0; buildingId < views.Length; buildingId++) {
                views[buildingId].Reset();
            }
            
            base.Reset();
        }
    #endif
    }
}