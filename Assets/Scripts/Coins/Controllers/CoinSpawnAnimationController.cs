using System;
using System.Threading;
using Coins.Models;
using Coins.Parameters;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Loop;
using UnityEngine;

namespace Coins.Controllers {
    public class CoinSpawnAnimationController : IController, IBeginPlay, IUnload {
        private readonly CoinModel _coin;
        private readonly CoinParameters _parameters;
        private CancellationTokenSource _cancellation;
        
        public CoinSpawnAnimationController(CoinModel coin) {
            _coin = coin;
            ProjectContext.data.Get(out _parameters);
        }
        
        public void Unload() {
            _cancellation?.Cancel();
        }
        
        public void BeginPlay() {
            if (_coin.state.value == CoinModel.State.Drop) {
                _cancellation?.Cancel();
                _cancellation = new CancellationTokenSource();
                SpawnAnimationProcess(_cancellation.Token).Forget();
            }
        }
        
        private async UniTask SpawnAnimationProcess(CancellationToken cancellation) {
            Vector3 startPos = _coin.transform.position;
            
            Tween tween = _coin.transform.DOJump(startPos, _parameters.jumpPower, _parameters.jumps, _parameters.jumpDuration).SetEase(Ease.OutQuad);
            
            while ( (tween.active && !tween.IsComplete())) {
                await UniTask.Yield(cancellation);
            }
            
            _coin.state.Set(CoinModel.State.Landed);
        }
    }
}