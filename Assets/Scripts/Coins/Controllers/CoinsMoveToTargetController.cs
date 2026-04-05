using System;
using Coins.Models;
using Coins.Parameters;
using DG.Tweening;
using Economy;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Loop;
using Sounds.Service;
using UnityEngine;

namespace Coins.Controllers {
    public class CoinsMoveToTargetController : IController, IApplyResolving, IUnload {
        private readonly CoinParameters _parameters;
        private readonly CoinsModel _coins;
        
        public CoinsMoveToTargetController() {
            ProjectContext.data.Get(out _parameters);
            ProjectContext.data.Get(out _coins);
        }
        
        public void ApplyResolving() => _coins.moveToTarget.AddListener(MoveCoin);
        
        public void Unload() => _coins.moveToTarget.RemoveListener(MoveCoin);
        
        private void MoveCoin(CoinModel coin, IMoneyConsumer consumer) {
            coin.transform.parent = null;
            coin.state.Set(CoinModel.State.FlingsToTarget);
            coin.transform.DOMove(consumer.storagePosition, _parameters.collectDuration).SetEase(Ease.Linear).OnComplete(() => OnCoinCollected(coin, consumer));
            coin.transform.DORotateQuaternion(Quaternion.identity, _parameters.collectDuration).SetEase(Ease.Linear);
        }
        
        private void OnCoinCollected(CoinModel coin, IMoneyConsumer consumer) {
            SoundService.instance.PlaySfx(SoundService.parameters.coinSpend);
            consumer.storage.Set(consumer.storage.value + coin.value);
            _coins.all.Remove(coin);
        }
    }
}