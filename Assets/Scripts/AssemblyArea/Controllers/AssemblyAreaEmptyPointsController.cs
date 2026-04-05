using System;
using AssemblyArea.Models;
using Buildings.Models;
using Level.Model;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Loop;
using PlayerLevel.Models;

namespace AssemblyArea.Controllers {
    public class AssemblyAreaEmptyPointsController : IController, IApplyResolving, IBeginPlay, IUnload {
        private readonly AssemblyAreaModel _model;
        private readonly LevelModel _level;
        
        public AssemblyAreaEmptyPointsController(AssemblyAreaModel model) {
            _model = model;
            ProjectContext.data.Get(out _level);
        }
        
        public void ApplyResolving() {
            _model.areaLevel.AddListener(OnCurrentLevelChanged);
            _level.playState.AddListener(OnStateChanged);
        }
        
        public void BeginPlay() => ResetSpawnPoints();
        
        public void Unload() {
            _model.areaLevel.RemoveListener(OnCurrentLevelChanged);
            _level.playState.RemoveListener(OnStateChanged);
        }
        
        private void OnStateChanged(LevelModel.PlayState previous, LevelModel.PlayState current) {
            if (previous == LevelModel.PlayState.Battle && current == LevelModel.PlayState.Idle) {
                ResetSpawnPoints();
            }
        }
        
        private void OnCurrentLevelChanged(int previous, int current) {
            for (int areaLevel = previous + 1; areaLevel <= current; areaLevel++) {
                _model.emptySpawnPoints.AddRange(_model.levels[areaLevel].points);
            }
        }
        
        private void ResetSpawnPoints() {
            _model.emptySpawnPoints.Clear();
            
            if (_model.state.value != BuildingModel.State.Active) {
                return;
            }
            
            for (int levelId = 0; levelId <= _model.areaLevel && levelId < _model.levels.Length; levelId++) {
                _model.emptySpawnPoints.AddRange(_model.levels[levelId].points);
            }
        }
    }
}