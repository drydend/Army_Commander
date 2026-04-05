using Cysharp.Threading.Tasks;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Loop;

namespace Boot.Systems {
    public class FirstSceneLoadController : IController, IBeginPlay {
        private const int _ACTIVE_SCENE_ID = 1;
        
        public void BeginPlay() {
            ProjectContext.LoadScene(_ACTIVE_SCENE_ID).Forget();
        }
    }
}