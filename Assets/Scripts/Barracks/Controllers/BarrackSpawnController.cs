using AssemblyArea.Models;
using Barracks.Models;
using Buildings.Models;
using Level.Model;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Loop;
using Reactivity.Fields;
using Units.Binds;
using Units.Models;
using Units.Views;
using Units.Views.Pools;
using UnityEngine;

namespace Barracks.Controllers {
    public class BarrackSpawnController : IController, ITick {
        private readonly UnitsModel _units;
        private readonly BarrackModel _model;
        private readonly UnitsViewPool _unitsPool;
        private readonly BuildingsModel _buildings;
        
        private LevelModel _level;
        
        public BarrackSpawnController(BarrackModel model) {
            _model = model;
            ProjectContext.data.Get(out _units);
            ProjectContext.data.Get(out _unitsPool);
            ProjectContext.data.Get(out _level);
            ProjectContext.data.Get(out _buildings);
        }
        
        public void Tick() {
            if (!IsActive()) {
                return;
            }
            
            if (_model.timeLeft.value <= 0) {
                Spawn();
                _model.timeLeft.Set(_model.config.cooldown);
                return;
            }
            
            _model.timeLeft.SubtractValue(Time.deltaTime);
        }
        
        private void Spawn() {
            if (!_buildings.TryGetEmptySpawnPoint(out Transform unitBasePoint)) {
                return;
            }
            
            Quaternion rotation = Quaternion.LookRotation(_model.config.spawnPoint.forward);
            UnitView instance = Object.Instantiate(_model.config.unit, _model.config.spawnPoint.position, rotation);
            
            
            UnitModel model = new UnitBind(instance).Bind();
            model.spawnPosition.position = unitBasePoint.position;
            _unitsPool.ConnectUnit(instance, model);
            
            _units.all.Add(model);
            _model.onSpawn.Send();
        }
        
        private bool IsActive() {
            if (_model.state.value != BuildingModel.State.Active) {
                return false;
            }
            
            if (_level.playState.value == LevelModel.PlayState.Battle) {
                return false;
            }
            
            if (!_buildings.IsHaveEmptySpawnPoint()) {
                return false;
            }
            
            return true;
        }
    }
}