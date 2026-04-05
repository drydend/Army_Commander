using AreaTriggers.Models;
using Cysharp.Threading.Tasks;
using Economy;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Loop;
using PlayerLevel.Models;
using PlayerLevel.Parameters;
using Reactivity.Fields;

namespace AreaTriggers.Controllers {
    public class PlayerUpgradeAreaTargetController : IController, IApplyResolving, IUnload {
        private readonly PlayerUpgradeAreaTriggerModel _model;
        private readonly PlayerLevelModel _level;
        private readonly PlayerParameters _parameters;
        
        public PlayerUpgradeAreaTargetController(PlayerUpgradeAreaTriggerModel model) {
            _model = model;
            
            ProjectContext.data.Get(out _level);
            ProjectContext.data.Get(out _parameters);
        }
        
        public void ApplyResolving() {
            ApplyTarget();
            _model.storage.AddListener(OnStorageChanged);
        }
        
        public void Unload() {
            _model.storage.RemoveListener(OnStorageChanged);
        }
        
        private void OnStorageChanged(Money money) {
            if (_model.targetMoney.value > money) {
                return;
            }
            
            if (_level.IsMaxLevel()) {
                return;
            }
            
            IncreaseLevel().Forget();
        }
        
        private async UniTask IncreaseLevel() {
            await UniTask.Yield();
            _level.level.Increment();
            ApplyTarget();
        }
        
        private void ApplyTarget() {
            if (_level.IsMaxLevel()) {
                return;
            }
            
            _model.targetMoney.Set(_parameters.levels[_level.level.value].cost);
            _model.storage.Set(new Money(_model.targetMoney.value.type, 0, 0));
            _model.predictedStorage.Set(new Money(_model.targetMoney.value.type, 0, 0));
        }
    }
}