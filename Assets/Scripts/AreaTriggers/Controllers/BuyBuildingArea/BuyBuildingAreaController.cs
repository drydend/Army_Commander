using System;
using AreaTriggers.Models;
using Buildings.Models;
using Economy;
using MVC.Controllers;
using MVC.Loop;
using Sounds.Service;

namespace AreaTriggers.Controllers.BuyBuildingArea {
    public class BuyBuildingAreaController : IController, IApplyResolving, IUnload {
        private BuyBuildingAreaModel _model;
        
        public BuyBuildingAreaController(BuyBuildingAreaModel model) {
            _model = model;
        }
        
        public void ApplyResolving() {
            _model.storage.AddListener(OnMoneyChanged);
        }
        
        public void Unload() {
            _model.storage.RemoveListener(OnMoneyChanged);
        }
        
        private void OnMoneyChanged(Money currentMoney) {
            if (currentMoney < _model.targetMoney) {
                return;
            }
            
            if (_model.building.state.value == BuildingModel.State.Inactive) {
                _model.building.state.Set(BuildingModel.State.Active);
            }
        }
    }
}