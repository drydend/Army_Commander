using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Level.Model;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Loop;
using Player.Models;
using PlayerLevel.Parameters;
using Sounds.Service;
using Units.Models;
using UnityEngine;

namespace Level.Controllers {
    public class LevelWinController : IController, IApplyResolving, IUnload {
        private readonly PlayerParameters _parameters;
        private readonly PlayerModel _player;
        private readonly UnitsModel _units;
        private readonly LevelWinWindowModel _winWindow;
        
        private readonly List<UnitModel> _enemyUnits;
        private CancellationTokenSource _cancellation;
        
        public LevelWinController() {
            ProjectContext.data.Get(out _player);
            ProjectContext.data.Get(out _units);
            ProjectContext.data.Get(out _parameters);
            ProjectContext.data.Get(out _winWindow);
            _enemyUnits = new List<UnitModel>();
        }
        
        public void ApplyResolving() {
            for (int unitId = 0; unitId < _units.all.count; unitId++) {
                if (_units.all[unitId].group.value == GroupType.Enemy) {
                    _enemyUnits.Add(_units.all[unitId]);
                    _units.all[unitId].onDied.AddListener(OnDied);
                }
            }
        }
        
        public void Unload() {
            for (int unitId = 0; unitId < _enemyUnits.Count; unitId++) {
                _enemyUnits[unitId].onDied.RemoveListener(OnDied);
            }
            
            _cancellation?.Cancel();
        }
        
        private void OnDied() {
            if (IsAllDead()) {
                _cancellation?.Cancel();
                _cancellation = new CancellationTokenSource();
                Win(_cancellation.Token).Forget();
            }
        }
        
        private bool IsAllDead() {
            for (int i = 0; i < _enemyUnits.Count; i++) {
                if (_enemyUnits[i].currentHealth.value > 0) {
                    return false;
                }
            }
            
            return true;
        }
        
        private async UniTask Win(CancellationToken cancellation) {
            SoundService.instance.PlaySfx(SoundService.parameters.winSound);
            
            for (int particleId = 0; particleId < _parameters.winParticlesCount; particleId++) {
                Vector2 randomDirection = Random.insideUnitCircle;
                
                Vector3 position = _player.transform.position + new Vector3(randomDirection.x, 0, randomDirection.y) * _parameters.winParticleSpawnDistance;
                ParticleSystem instance = Object.Instantiate(_parameters.winParticle, position, _parameters.winParticle.transform.rotation);
                instance.Play();
                Object.Destroy(instance.gameObject, 5f);
            }
            
            await UniTask.Delay(3000, cancellationToken: cancellation, ignoreTimeScale: true);
            
            Time.timeScale = 0;
            _winWindow.isVisible.Set(true);
        }
    }
}