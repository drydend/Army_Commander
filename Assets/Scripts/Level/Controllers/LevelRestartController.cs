using Cysharp.Threading.Tasks;
using Level.Model;
using Loader.Models;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Loop;
using UnityEngine.SceneManagement;

namespace Level.Controllers {
    public class LevelRestartController : IController, IApplyResolving, IUnload {
        private readonly LevelWinWindowModel _window;
        private readonly LoaderModel _loader;
        
        public LevelRestartController() {
            ProjectContext.data.Get(out _window);
            ProjectContext.data.Get(out _loader);
        }
        
        public void ApplyResolving() => _window.restart.AddListener(Restart);
        
        public void Unload() {
            _loader.openCompleted.RemoveListener(ReloadScene);
            _window.restart.RemoveListener(Restart);
        }
        
        private void Restart() {
            _loader.openCompleted.AddListener(ReloadScene);
            _loader.open.Send();
        }
        
        private void ReloadScene() {
            _loader.openCompleted.RemoveListener(ReloadScene);
            ProjectContext.LoadScene(SceneManager.GetActiveScene().buildIndex).Forget();
        }
    }
}