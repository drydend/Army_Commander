using System.Collections.Generic;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Extensions;
using MVC.Loop;
using Units.Models;

namespace Units.Controllers {
    public abstract class UnitController<T> : IController, IBeginPlay, IApplyResolving, IUnload where T : UnitModel, new() {
        protected readonly UnitsModel _units;
        private readonly Dictionary<UnitModel, IController[]> _controllers;
        
        public UnitController() {
            ProjectContext.data.Get(out _units);
            _controllers = new Dictionary<UnitModel, IController[]>();
        }
        
        public void ApplyResolving() {
            _units.all.AddOnAddListener(AddControllers);
            _units.all.AddOnRemoveListener(RemoveControllers);
        }
        
        public void BeginPlay() {
            for (int unitId = 0; unitId < _units.all.count; unitId++) {
                AddControllers(_units.all[unitId]);
            }
        }
        
        public void Unload() {
            _units.all.RemoveOnAddListener(AddControllers);
            _units.all.RemoveOnRemoveListener(RemoveControllers);
        }
        
        private void RemoveControllers(UnitModel model) {
            if (model is not T targetModel) {
                return;
            }
            
            if (_controllers.Remove(model, out IController[] handlers)) {
                this.Disconnect(handlers);
            }
        }
        
        private void AddControllers(UnitModel model) {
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