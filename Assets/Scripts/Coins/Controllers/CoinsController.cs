using System.Collections.Generic;
using Coins.Models;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Extensions;
using MVC.Loop;

namespace Coins.Controllers {
    public class CoinsController : IController, IApplyResolving, IUnload {
        private readonly Dictionary<CoinModel, IController[]> _controllers;
        private readonly CoinsModel _coins;
        
        public CoinsController() {
            ProjectContext.data.Get(out _coins);
            _controllers = new Dictionary<CoinModel, IController[]>();
        }
        
        public void ApplyResolving() {
            _coins.all.AddOnAddListener(AddController);
            _coins.all.AddOnRemoveListener(RemoveController);
        }
        
        public void Unload() {
            _coins.all.RemoveOnAddListener(AddController);
            _coins.all.RemoveOnRemoveListener(RemoveController);
        }
        
        private void RemoveController(CoinModel value) {
            if (_controllers.Remove(value, out IController[] controllers)) {
                this.Disconnect(controllers);
            }   
        }
        
        private void AddController(CoinModel coin) => this.Connect(CreateControllers(coin));
        
        private IController[] CreateControllers(CoinModel coin) {
            return new IController[] {
                new CoinSpawnAnimationController(coin),
            };
        }
    }
}