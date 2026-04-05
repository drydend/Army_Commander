using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using MVC.Controllers;
using MVC.Dependencies;
using MVC.Extensions;
using MVC.Loop;
using MVC.Views;
using UnityEngine;

namespace MVC.Contexts {
    [DisallowMultipleComponent]
    public abstract class SceneContext<TViews> : SceneContext where TViews : ViewsContext {
        [field: SerializeField]
        public new TViews views { get; private set; }
        
        public override ViewsContext viewsInternal { get => views; set => views = value as TViews; }
        
        private const int _DEPENDENCIES_CAPACITY = 64;
        
        public override void Create() {
            controllers = CreateControllers();
            models = CreateModels();
            
            views.Instantiate();
            
            controllers.CreateControllers();
            
            views.CreateViews();
            
            if (this is IGlobalContext) {
                views.ApplyDontDestroyOnLoad();
                DontDestroyOnLoad(this);
            }
        }
        
        public override void Init() {
            views.Init();
            
            Resolve();
            
            controllers.BeginPlay();
            views.BeginPlay();
            
            controllers.CheckAndAdd(fixedTicks);
            controllers.CheckAndAdd(ticks);
            controllers.CheckAndAdd(lateTicks);
            
            views.CheckAndAdd(fixedTicks);
            views.CheckAndAdd(ticks);
            views.CheckAndAdd(lateTicks);
        }
        
        public void Unload() {
            controllers.Unload();
            views.Unload();
            models.Unload();
        }
        
        protected abstract ControllersContext CreateControllers();
        
        protected abstract ModelsContext CreateModels();
        
        private void Resolve() {
            List<IDependency> dependenciesViews = new List<IDependency>(_DEPENDENCIES_CAPACITY);
            
            views.GetDependencies(dependenciesViews);
            ProjectContext.data.viewsContainer = new DependencyContainer(dependenciesViews);
            
            models.CreateModels(key);
            ProjectContext.data.Add(key, models.dependencies);
            
            controllers.Init();
            controllers.systems.TryResolve();
            views.mainViews.TryResolve();
        }
        
    #if UNITY_EDITOR
        [ContextMenu("Generate")]
        public void Reset() {
            if (views != null) {
                views.Generate();
            }
            
            UnityEditor.EditorUtility.SetDirty(this);
        }
        
    #endif
    }
    
    [DefaultExecutionOrder(-100)]
    public abstract class SceneContext : MonoBehaviour {
        public string key { get; private set; }
        
        public ViewsContext views { get => viewsInternal; internal set => viewsInternal = value; }
        
        public virtual ViewsContext viewsInternal { get; set; }
        
        public List<IFixedTick> fixedTicks { get; private set; }
        public List<ITick> ticks { get; private set; }
        public List<ILateTick> lateTicks { get; private set; }
        
        public ControllersContext controllers;
        public ModelsContext models;
        
        private void Awake() {
            key = gameObject.name;
            
            fixedTicks = new List<IFixedTick>();
            ticks = new List<ITick>();
            lateTicks = new List<ILateTick>();
            
            ProjectContext.AddContext(this, gameObject.scene.buildIndex);
        }
        
        private void FixedUpdate() {
            for (int tickId = 0; tickId < fixedTicks.Count; tickId++) {
                try {
                    fixedTicks[tickId].FixedTick();
                } catch (Exception exception) {
                    Debug.LogError(exception);
                }
            }
        }
        
        private void Update() {
            for (int tickId = 0; tickId < ticks.Count; tickId++) {
                try {
                    ticks[tickId].Tick();
                } catch (Exception exception) {
                    Debug.LogError(exception);
                }
            }
        }
        
        private void LateUpdate() {
            for (int tickId = 0; tickId < lateTicks.Count; tickId++) {
                try {
                    lateTicks[tickId].LateTick();
                } catch (Exception exception) {
                    Debug.LogError(exception);
                }
            }
        }
        
        private void OnDestroy() {
            Remove();
        }
        
        public void Remove() {
            fixedTicks.Clear();
            ticks.Clear();
            lateTicks.Clear();
            StopAllCoroutines();
            
            ProjectContext.RemoveContext(this, gameObject.scene.buildIndex);
        }
        
        
        public abstract void Create();
        
        public abstract void Init();
        
        public void ConnectLoop(ILoop loop) {
            if (loop is IFixedTick fixedTick) {
                fixedTicks.Add(fixedTick);
            }
            
            if (loop is ITick tick) {
                ticks.Add(tick);
            }
            
            if (loop is ILateTick lateTick) {
                lateTicks.Add(lateTick);
            }
        }
        
        public void DisconnectLoop(ILoop loop) {
            if (loop is IFixedTick fixedTick) {
                fixedTicks.Remove(fixedTick);
            }
            
            if (loop is ITick tick) {
                ticks.Remove(tick);
            }
            
            if (loop is ILateTick lateTick) {
                lateTicks.Remove(lateTick);
            }
        }
        
        public void Connect(View view) => views.Connect(view, ConnectLoop);
        
        public void Connect<T1, T2>(T2 system, T1 controller) where T1 : IController where T2 : IController {
            controllers.Connect(system, controller, ConnectLoop);
        }
        
        public void Disconnect(View view) => views.Disconnect(view, DisconnectLoop);
        
        public void Disconnect<T1, T2>(T2 system, T1 controller) where T1 : IController where T2 : IController {
            controllers.Disconnect(system, controller, DisconnectLoop);
        }
    }
}