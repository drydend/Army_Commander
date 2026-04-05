using System;
using Coins.Models;
using Coins.Views;
using Economy;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Loop;
using Units.Models;

namespace Coins.Controllers {
    public class CoinsCreationController : IController, IApplyResolving, IUnload {
        private readonly CoinsModel _coins;
        private readonly CoinsViewPool _pool;
        
        public CoinsCreationController() {
            ProjectContext.data.Get(out _coins);
            ProjectContext.data.Get(out _pool);
        }
        
        public void ApplyResolving() {
            _coins.createCoinFromUnit.AddListener(CreateCoin);
        }
        
        public void Unload() {
            _coins.createCoinFromUnit.RemoveListener(CreateCoin);
        }
        
        private void CreateCoin(UnitModel unit, Money money) {
            CoinModel model = _pool.CreateCoin(money, unit.position);
            _coins.all.Add(model);
        }
    }
}