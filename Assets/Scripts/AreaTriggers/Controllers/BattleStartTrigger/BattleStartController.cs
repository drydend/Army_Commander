using System;
using System.Threading;
using AreaTriggers.Models;
using Cysharp.Threading.Tasks;
using Level.Model;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Loop;
using Reactivity.Fields;
using Sounds.Service;
using Units.Models;
using UnityEngine;

namespace AreaTriggers.Controllers {
    public class BattleStartController : IController, IApplyResolving, IUnload {
        private readonly BattleAreaTriggerModel _model;
        private readonly LevelModel _level;
        private readonly UnitsModel _units;
        
        private CancellationTokenSource _cancellation;
        
        public BattleStartController() {
            ProjectContext.data.Get(out _model);
            ProjectContext.data.Get(out _level);
            ProjectContext.data.Get(out _units);
        }
        
        public void ApplyResolving() {
            _model.onPlayerEnter.AddListener(OnPlayerEnter);
            _model.onPlayerExit.AddListener(OnPlayerExit);
        }
        
        public void Unload() {
            _model.onPlayerEnter.RemoveListener(OnPlayerEnter);
            _model.onPlayerExit.RemoveListener(OnPlayerExit);
        }
        
        private void OnPlayerEnter() {
            TryStartBattle();
        }
        
        private void OnPlayerExit() {
            _model.timeToStartLeft.Set(_model.timeToStartDelay);
            _cancellation?.Cancel();
        }
        
        private void TryStartBattle() {
            if (_level.playState.value != LevelModel.PlayState.Idle) {
                return;
            }
            
            if (_units.GetAliveFriendlyUnitsCount() <= 0) {
                return;
            }
            
            _cancellation?.Cancel();
            _cancellation = new CancellationTokenSource();
            TryStartBattle(_cancellation.Token).Forget();
        }
        
        private async UniTask TryStartBattle(CancellationToken cancellation) {
            _model.timeToStartLeft.Set(_model.timeToStartDelay);
            
            while (_model.timeToStartLeft.value > 0) {
                _model.timeToStartLeft.SubtractValue(Time.deltaTime);
                await UniTask.Yield(cancellation);
            }
            
            SoundService.instance.PlaySfx(SoundService.parameters.battleStart);
            _level.playState.Set(LevelModel.PlayState.Battle);
        }
    }
}