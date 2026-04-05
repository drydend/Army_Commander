using System;
using Cysharp.Threading.Tasks;
using Loader.Models;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Loop;

namespace Loader.Controllers {
    public class LevelStartLoaderController : IController, IBeginPlay {
        private readonly LoaderModel _model;
        
        public LevelStartLoaderController() {
            ProjectContext.data.Get(out _model);
        }
        
        public void BeginPlay() => WaitLoadingAndCloseLoader().Forget();
        
        private async UniTask WaitLoadingAndCloseLoader() {
            await UniTask.DelayFrame(5);
            _model.close.Send();
        }
    }
}