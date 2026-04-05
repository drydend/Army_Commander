using System;
using Bullets.Models;
using Cysharp.Threading.Tasks;
using MVC.Controllers;
using MVC.Loop;

namespace Bullets.Controllers {
    public class BulletDestroyController : IController, IInit, IUnload {
        private BulletModel _model;
        private BulletsModel _bullets;
        
        private bool _isDestroyed;
        
        public BulletDestroyController(BulletModel model, BulletsModel bullets) {
            _model = model;
            _bullets = bullets;
        }
        
        public void Init() => _model.destroy.AddListener(Destroy);
        
        public void Unload() => _model.destroy.RemoveListener(Destroy);
        
        private void Destroy() {
            if (_isDestroyed) {
                return;
            }
            
            _isDestroyed = true;
            DestroyProcess().Forget();
        }
        
        private async UniTask DestroyProcess() {
            await UniTask.Yield(PlayerLoopTiming.EarlyUpdate);
            _bullets.all.Remove(_model);
        }
    }
}