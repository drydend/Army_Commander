using System;
using AssemblyArea.Models;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Loop;
using PlayerLevel.Models;
using Reactivity.Fields;
using Sounds.Service;

namespace AssemblyArea.Controllers {
    public class AssemblyAreaLevelController : IController, IBeginPlay, IApplyResolving, IUnload {
        private PlayerLevelModel _playerLevel;
        private AssemblyAreaModel _model;
        
        public AssemblyAreaLevelController(AssemblyAreaModel model) {
            _model = model;
            ProjectContext.data.Get(out _playerLevel);
        }
        
        public void ApplyResolving() => _playerLevel.level.AddListener(RecalculateCurrentLevel);
        
        public void Unload() => _playerLevel.level.RemoveListener(RecalculateCurrentLevel);
        
        public void BeginPlay() => RecalculateCurrentLevel();
        
        private void RecalculateCurrentLevel() {
            if (_model.areaLevel.TrySet(CalculateCurrentLevel())) {
                SoundService.instance.PlaySfx(SoundService.parameters.upgradeSound);
            }
        }
        
        private int CalculateCurrentLevel() {
            int currentLevelId = 0;
            
            for (int i = 0; i < _model.levels.Length; i++) {
                if (_model.levels[i].playerLevel <= _playerLevel.level) {
                    currentLevelId = i;
                } else {
                    break;
                }
            }
            
            return currentLevelId;
        }
    }
}