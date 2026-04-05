using Coins.Models;
using Economy;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Loop;
using Units.Models;

namespace Units.Controllers {
    public class UnitDeathRewardController : IController, IApplyResolving, IUnload {
        private readonly UnitModel _model;
        private readonly CoinsModel _coins;
        
        public UnitDeathRewardController(UnitModel model) {
            _model = model;
            ProjectContext.data.Get(out _coins);
        }
        
        public void ApplyResolving() => _model.onDied.AddListener(CreateReward);
        
        public void Unload() => _model.onDied.RemoveListener(CreateReward);
        
        private void CreateReward() {
            for (int i = 0; i < _model.data.deathReward.gold; i++) {
                _coins.createCoinFromUnit.Send(_model, new Money(MoneyType.Gold, 1, 0));
            }
            
            for (int i = 0; i < _model.data.deathReward.silver; i++) {
                _coins.createCoinFromUnit.Send(_model, new Money(MoneyType.Silver, 0, 1));
            }
        }
    }
}