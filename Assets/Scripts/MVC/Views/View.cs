using System.Collections.Generic;
using MVC.Contexts;
using UnityEngine;

public abstract class View : MonoBehaviour {
    public View root { get; internal set; }
    public ConnectState connectState { get; internal set; }
    
    private readonly List<View> _connections = new List<View>();
    
    public enum ConnectState : byte {
        Disconnected,
        Connected
    }
    
    public T Connect<T>(T view) where T : View => Connect(view, ProjectContext.scene.key);
    
    public T Connect<T>(T view, string contextKey) where T : View {
        if (ProjectContext.TryGetContext(contextKey, out SceneContext context)) {
            view.root = this;
            view.connectState = ConnectState.Connected;
            _connections.Add(view);
            context.Connect(view);
        }
        
        return view;
    }
    
    public void Connect<T>(params T[] views) where T : View {
        Connect(ProjectContext.scene.key, views);
    }
    
    public void Connect<T>(T[] views, string contextKey) where T : View {
        if (ProjectContext.TryGetContext(contextKey, out SceneContext context) == false) {
            return;
        }
        
        for (int viewId = 0; viewId < views.Length; viewId++) {
            views[viewId].root = this;
            views[viewId].connectState = ConnectState.Connected;
            _connections.Add(views[viewId]);
            context.Connect(views[viewId]);
        }
    }
    
    public void Connect<T>(string contextKey, params T[] views) where T : View {
        if (ProjectContext.TryGetContext(contextKey, out SceneContext context) == false) {
            return;
        }
        
        for (int viewId = 0; viewId < views.Length; viewId++) {
            views[viewId].root = this;
            views[viewId].connectState = ConnectState.Connected;
            _connections.Add(views[viewId]);
            context.Connect(views[viewId]);
        }
    }
    
    public T Disconnect<T>(T view) where T : View => Disconnect(view, ProjectContext.scene.key);
    
    public T Disconnect<T>(T view, string contextKey) where T : View {
        if (ProjectContext.TryGetContext(contextKey, out SceneContext context)) {
            view.root = null;
            view.connectState = View.ConnectState.Disconnected;
            _connections.Remove(view);
            context.Disconnect(view);
        }
        
        return view;
    }
    
    public void DisconnectAll() {
        if (_connections.Count == 0) {
            return;
        }
        
        if (ProjectContext.TryGetContext(ProjectContext.scene.key, out SceneContext context)) {
            for (int connectionId = 0; connectionId < _connections.Count; connectionId++) {
                View view = _connections[connectionId];
                
                view.root = null;
                view.connectState = View.ConnectState.Disconnected;
                context.Disconnect(view);
            }
            
            _connections.Clear();
        }
    }
    
#if UNITY_EDITOR
    
    public virtual void Reset() => UnityEditor.EditorUtility.SetDirty(this);
    
#endif
}