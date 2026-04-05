using System;
using System.Collections.Generic;
using MVC.Controllers;
using MVC.Extensions;
using MVC.Loop;

namespace MVC.Contexts {
    public abstract class ControllersContext : IController {
        public readonly List<IController> systems;
        
        private readonly Dictionary<IController, List<IController>> _systems;
        
        public List<Action> initLazyList;
        
        protected ControllersContext() {
            initLazyList = new List<Action>();
            systems = new List<IController>();
            _systems = new Dictionary<IController, List<IController>>();
        }
        
        public void CreateControllers() => Create();
        
        public void Init() {
            foreach (Action listener in initLazyList) {
                listener.Invoke();
            }
            
            initLazyList = null;
        }
        
        public void BeginPlay() => systems.TryBeginPlay();
        
        public void CheckAndAdd<T>(List<T> list) {
            for (int systemId = 0; systemId < systems.Count; systemId++) {
                if (systems[systemId] is T controller) {
                    list.Add(controller);
                }
            }
        }
        
        public void Connect<T1, T2>(T2 system, T1 controller, Action<ILoop> connectLoop) where T1 : IController where T2 : IController {
            if (controller is IInit init) {
                init.Init();
            }
            
            if (controller is IApplyResolving apply) {
                apply.ApplyResolving();
            }
            
            if (controller is IBeginPlay beginPlay) {
                beginPlay.BeginPlay();
            }
            
            if (controller is ILoop loop) {
                connectLoop(loop);
            }
            
            if (_systems.TryGetValue(system, out List<IController> controllers)) {
                controllers.Add(controller);
            } else {
                _systems.Add(system, new List<IController>() { controller });
            }
        }
        
        public void Disconnect<T1, T2>(T2 system, T1 controller, Action<ILoop> disconnectLoop) where T1 : IController where T2 : IController {
            if (controller is ILoop loop) {
                disconnectLoop(loop);
            }
            
            if (controller is IUnload unload) {
                unload.Unload();
            }
            
            if (_systems.TryGetValue(system, out List<IController> controllers)) {
                if (_systems.TryGetValue(controller, out List<IController> subControllers)) {
                    for (int controllerId = 0; controllerId < subControllers.Count; controllerId++) {
                        Disconnect(controller, subControllers[controllerId], disconnectLoop);
                    }
                }
                
                controllers.Remove(controller);
            }
        }
        
        public void Unload() {
            foreach (List<IController> controllers in _systems.Values) {
                controllers.TryUnload();
            }
            
            systems.TryUnload();
        }
        
        protected void Add<T>() where T : IController, new() => initLazyList.Add(() => systems.Add(new T()));
        
        protected abstract void Create();
    }
}