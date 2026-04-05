using System.Collections.Generic;
using Buildings.Models;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Extensions;
using MVC.Loop;

namespace Buildings.Controllers {
    public abstract class BuildingController<T> : IController, IBeginPlay, IApplyResolving, IUnload where T : BuildingModel, new() {
        protected readonly BuildingsModel _building;
        private readonly Dictionary<BuildingModel, IController[]> _controllers;
        
        public BuildingController() {
            ProjectContext.data.Get(out _building);
            _controllers = new Dictionary<BuildingModel, IController[]>();
        }
        
        public void ApplyResolving() {
            _building.all.AddOnAddListener(AddControllers);
            _building.all.AddOnRemoveListener(RemoveControllers);
        }
        
        public void BeginPlay() {
            for (int unitId = 0; unitId < _building.all.count; unitId++) {
                AddControllers(_building.all[unitId]);
            }
        }
        
        public void Unload() {
            _building.all.RemoveOnAddListener(AddControllers);
            _building.all.RemoveOnRemoveListener(RemoveControllers);
        }
        
        private void RemoveControllers(BuildingModel model) {
            if (model is not T targetModel) {
                return;
            }
            
            if (_controllers.Remove(model, out IController[] handlers)) {
                this.Disconnect(handlers);
            }
        }
        
        private void AddControllers(BuildingModel model) {
            if (model is not T targetModel) {
                return;
            }
            
            if (_controllers.ContainsKey(targetModel)) {
                return;
            }
            
            IController[] controllers = CreateControllers(targetModel);
            this.Connect(controllers);
            _controllers.Add(model, controllers);
        }
        
        protected abstract IController[] CreateControllers(T model);
    }
}