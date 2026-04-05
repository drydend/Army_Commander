using System.Collections.Generic;
using Coins.Binds;
using Coins.Models;
using Economy;
using MVC;
using MVC.Contexts;
using MVC.Loop;
using MVC.Views;
using UnityEngine;

namespace Coins.Views {
    public class CoinsViewPool : View, IDependency, IApplyResolving, IUnload, IGeneratedSceneContext {
        [field: SerializeField]
        public CoinView goldCoin { get; private set; }
        
        [field: SerializeField]
        public CoinView silverCoin { get; private set; }
        
        private Dictionary<CoinModel, CoinView> _views;
        
        private CoinsModel _coins;
        
        public void ApplyResolving() {
            ProjectContext.data.Get(out _coins);
            _views = new Dictionary<CoinModel, CoinView>();
            _coins.all.AddOnRemoveListener(DestroyCoin);
        }
        
        public void Unload() {
            _coins.all.RemoveOnRemoveListener(DestroyCoin);
        }
        
        public CoinModel CreateCoin(Money money, Vector3 position) {
            CoinView instance = Instantiate(GetPrefab(money), position, Quaternion.identity, transform);
            CoinModel model = new CoinBind(instance, money).Bind();
            _views.Add(model, instance);
            return model;
        }
        
        private void DestroyCoin(CoinModel value) {
            if (_views.Remove(value, out CoinView view)) {
                Destroy(view.gameObject);
            }
        }
        
        private CoinView GetPrefab(Money money) {
            if (money.type.HasFlag(MoneyType.Gold)) {
                return goldCoin;
            }
            
            if (money.type.HasFlag(MoneyType.Silver)) {
                return silverCoin;
            }
            
            return null;
        }
    }
}