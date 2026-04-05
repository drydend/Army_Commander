using System.Threading;
using AreaTriggers.Models;
using Coins.Models;
using Cysharp.Threading.Tasks;
using Economy;
using MVC;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Loop;
using Player.Models;

namespace AreaTriggers.Controllers {
    public class MoneyTriggerController<T> : IController, IApplyResolving, IUnload where T : IDependency, IMoneyConsumer, IAreaTrigger {
        private readonly T _model;
        private readonly PlayerModel _player;
        private readonly CoinsModel _coins;
        private CancellationTokenSource _cancellation;
        
        public MoneyTriggerController(T model) {
            _model = model;
            ProjectContext.data.Get(out _player);
            ProjectContext.data.Get(out _coins);
        }
        
        public void ApplyResolving() {
            _model.onPlayerEnter.AddListener(OnEnter);
            _model.onPlayerExit.AddListener(OnExit);
        }
        
        public void Unload() {
            _cancellation?.Cancel();
        }
        
        private void OnEnter() {
            _cancellation?.Cancel();
            _cancellation = new CancellationTokenSource();
            ConsumeProcess(_cancellation.Token).Forget();
        }
        
        private void OnExit() {
            _cancellation?.Cancel();
        }
        
        private async UniTask ConsumeProcess(CancellationToken cancellation) {
            while (true) {
                if (_model.predictedStorage.value >= _model.targetMoney.value) {
                    return;
                }
                
                if (_model.targetMoney.value.type.HasFlag(MoneyType.Gold) && _model.targetMoney.value.gold > _model.predictedStorage.value.gold) {
                    if (_player.TryGetCoinOfType(MoneyType.Gold, out CoinModel coin)) {
                        _coins.moveToTarget.Send(coin, _model);
                        _player.RemoveFromStack(coin);
                        _model.predictedStorage.Set(_model.predictedStorage.value + coin.value);
                        await UniTask.Delay((int)(_player.data.coinFillCooldown * 1000), cancellationToken: cancellation);
                        continue;
                    }
                }
                
                if (_model.targetMoney.value.type.HasFlag(MoneyType.Silver) && _model.targetMoney.value.silver > _model.predictedStorage.value.silver) {
                    if (_player.TryGetCoinOfType(MoneyType.Silver, out CoinModel coin)) {
                        _coins.moveToTarget.Send(coin, _model);
                        _player.RemoveFromStack(coin);
                        _model.predictedStorage.Set(_model.predictedStorage.value + coin.value);
                        await UniTask.Delay((int)(_player.data.coinFillCooldown * 1000), cancellationToken: cancellation);
                        continue;
                    }
                }
                
                if (_model.predictedStorage.value >= _model.targetMoney.value) {
                    return;
                }
                
                await UniTask.Yield(cancellation);
            }
        }
    }
}