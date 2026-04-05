using System;
using System.Collections.Generic;
using MVC.Extensions;
using MVC.Loop;
using MVC.Views;
using UnityEngine;
using UnityObject = UnityEngine.Object;

namespace MVC.Contexts {
    [Serializable]
    public class ViewsContext {
        public List<View> mainViews { get; private set; }
        public List<View> dynamicViews { get; private set; }
        
        [field: SerializeField]
        public View[] generatedViews { get; private set; }
        
        [field: SerializeField]
        private View[] _viewsToCreate;
        
        public void Instantiate() {
            mainViews = new List<View>(_viewsToCreate.Length);
            
            for (int assetId = 0; assetId < _viewsToCreate.Length; assetId++) {
                mainViews.Add(UnityObject.Instantiate(_viewsToCreate[assetId]));
            }
        }
        
        public void GetDependencies(List<IDependency> dependencies) {
            for (int assetId = 0; assetId < mainViews.Count; assetId++) {
                if (mainViews[assetId] is IDependency dependency) {
                    dependencies.Add(dependency);
                }
            }
        }
        
        public void CreateViews() {
            dynamicViews = new List<View>();
            
            mainViews.AddRange(generatedViews);
        }
        
        
        public void Init() => mainViews.TryInit();
        
        public void BeginPlay() => mainViews.TryBeginPlay();
        
        public void CheckAndAdd<T>(List<T> list) {
            for (int viewId = 0; viewId < mainViews.Count; viewId++) {
                if (mainViews[viewId] is T view) {
                    list.Add(view);
                }
            }
        }
        
        public void ApplyDontDestroyOnLoad() {
            for (int viewId = 0; viewId < mainViews.Count; viewId++) {
                if (mainViews[viewId] is IDontDestroyOnLoad && mainViews[viewId] is MonoBehaviour monoView) {
                    UnityObject.DontDestroyOnLoad(monoView);
                }
            }
        }
        
        public void Connect(View view, Action<ILoop> connectLoop) {
            if (view is IInit init) {
                init.Init();
            }
            
            if (view is IApplyResolving apply) {
                apply.ApplyResolving();
            }
            
            if (view is IBeginPlay beginPlay) {
                beginPlay.BeginPlay();
            }
            
            if (view is ILoop loop) {
                connectLoop(loop);
            }
            
            dynamicViews.Add(view);
        }
        
        public void Disconnect(View view, Action<ILoop> disconnectLoop) {
            if (view is ILoop loop) {
                disconnectLoop(loop);
            }
            
            if (view is IUnload unload) {
                unload.Unload();
            }
            
            dynamicViews.Remove(view);
        }
        
        public void Unload() {
            dynamicViews.TryUnload();
            mainViews.TryUnload();
            
            mainViews.Clear();
            dynamicViews.Clear();
        }
        
        public void Generate() {
            View[] views = UnityObject.FindObjectsByType<View>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            List<View> generated = new List<View>();
            
            for (int viewId = 0; viewId < views.Length; viewId++) {
                if (views[viewId] is IGeneratedSceneContext) {
                    generated.Add(views[viewId]);
                }
            }
            
            for (int viewId = 0; viewId < generated.Count; viewId++) {
                views[viewId].Reset();
            }
            
            generatedViews = new View[generated.Count];
            generated.CopyTo(generatedViews);
        }
    }
}