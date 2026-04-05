using Coins.Models;
using Coins.Parameters;
using DG.Tweening;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Loop;
using Player.Models;
using Sounds.Service;
using UnityEngine;

namespace Player.Controllers {
    public class PlayerCoinCollectController : IController, ITick {
        private readonly PlayerModel _model;
        private readonly CoinsModel _coins;
        private readonly CoinParameters _coinParameters;
        
        public PlayerCoinCollectController() {
            ProjectContext.data.Get(out _model);
            ProjectContext.data.Get(out _coins);
            ProjectContext.data.Get(out _coinParameters);
        }
        
        
        public void Tick() {
            for (int i = 0; i < _coins.all.count; i++) {
                if (IsValid(_coins.all[i])) {
                    CollectCoin(_coins.all[i]);
                }
            }
        }
        
        private bool IsValid(CoinModel model) {
            if (model.state.value != CoinModel.State.Landed) {
                return false;
            }
            
            return (model.transform.position - _model.transform.position).sqrMagnitude <= _model.data.coinCollectRadius;
        }
        
        private void CollectCoin(CoinModel coin) {
            coin.state.Set(CoinModel.State.FlingsToTarget);
            
            coin.transform.parent = _model.coinStackParent;
            int id = GetLastCoinId(coin);
            _model.collectedCoins.Insert(id, coin);
            
            Vector3 targetLocalPosition = Vector3.up * (id * _model.data.coinStackSpacing);
            
            SoundService.instance.PlaySfx(SoundService.parameters.coinCollect);
            coin.transform.DOLocalMove(targetLocalPosition, _coinParameters.collectDuration).SetEase(Ease.Linear).OnComplete(() => OnCollected(coin, id));
            coin.transform.DOLocalRotateQuaternion(Quaternion.identity, _coinParameters.collectDuration).SetEase(Ease.Linear);
        }
        
        private void OnCollected(CoinModel coin, int coinId) {
            for (int id = coinId + 1; id < _model.collectedCoins.Count; id++) {
                Vector3 targetLocalPosition = Vector3.up * (id * _model.data.coinStackSpacing);
                _model.collectedCoins[id].transform.localPosition = targetLocalPosition;
            }
            
            
            coin.state.Set(CoinModel.State.Collected);
        }
        
        private int GetLastCoinId(CoinModel model) {
            int id = _model.collectedCoins.Count;
            
            for (int i = 0; i < _model.collectedCoins.Count; i++) {
                if (model.value.type == _model.collectedCoins[i].value.type) {
                    id = i;
                }
            }
            
            
            return id;
        }
    }
}