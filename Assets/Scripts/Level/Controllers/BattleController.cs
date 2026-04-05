using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Level.Model;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Loop;
using Units.Models;

namespace Level.Controllers {
    public class BattleController : IController, IApplyResolving, IUnload {
        private readonly LevelModel _level;
        private readonly UnitsModel _units;
        
        private readonly List<UnitModel> _friendlyUnits;
        
        private CancellationTokenSource _cancellation;
        
        public BattleController() {
            ProjectContext.data.Get(out _level);
            ProjectContext.data.Get(out _units);
            _friendlyUnits = new List<UnitModel>();
        }
        
        public void ApplyResolving() {
            _level.playState.AddListener(OnStateChanged);
        }
        
        public void Unload() {
            _cancellation?.Cancel();
            _level.playState.RemoveListener(OnStateChanged);
        }
        
        private void OnStateChanged(LevelModel.PlayState state) {
            if (state == LevelModel.PlayState.Battle) {
                _cancellation?.Cancel();
                _cancellation = new CancellationTokenSource();
                FillUnits();
                BattleProcess(_cancellation);
            }
        }
        
        private async void BattleProcess(CancellationTokenSource cancellation) {
            while (true) {
                if (IsAllFriendlyUnitsDead()) {
                    break;
                }
                
                await UniTask.Yield(cancellation.Token);
            }
            
            _level.playState.Set(LevelModel.PlayState.Idle);
        }
        
        private bool IsAllFriendlyUnitsDead() {
            for (int unitId = 0; unitId < _friendlyUnits.Count; unitId++) {
                if (_friendlyUnits[unitId].currentHealth.value > 0) {
                    return false;
                }
            }
            
            return true;
        }
        
        private void FillUnits() {
            for (int i = 0; i < _units.all.count; i++) {
                if (_units.all[i].group != GroupType.Player) {
                    continue;
                }
                
                if (_units.all[i].currentHealth <= 0) {
                    continue;
                }
                
                _friendlyUnits.Add(_units.all[i]);
            }
        }
    }
}