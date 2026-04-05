using System.Collections.Generic;
using Boot.Systems;
using Coins.Parameters;
using Loader.Binds;
using MVC;
using MVC.Contexts;
using PlayerLevel.Parameters;
using ProjectCamera.Binds;
using ProjectCamera.Parameters;
using Sounds.Controllers;

namespace Boot.Contexts {
    public class MainContext : SceneContext<ViewsContext>, IGlobalContext {
        private class Controllers : ControllersContext {
            protected override void Create() {
                Add<SoundServiceInitController>();
                Add<FirstSceneLoadController>();
            }
        }
        
        private class Models : ModelsContext {
            protected override void Bind() {
                Add(new CameraBind());
                Add(new LoaderBind());
            }
            
            public override void Add(List<IDependency> parameters) {
                parameters.Add(CameraParameters.LoadFromResources());
                parameters.Add(PlayerParameters.LoadFromResources());
                parameters.Add(CoinParameters.LoadFromResources());
            }
        }
        
        protected override ControllersContext CreateControllers() => new Controllers();
        
        protected override ModelsContext CreateModels() => new Models();
    }
}