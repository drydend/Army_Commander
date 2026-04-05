using System;
using System.Collections.Generic;
using MVC.Dependencies;

namespace MVC {
    public sealed class ProjectData {
        public DependencyContainer viewsContainer;
        
        public readonly Dictionary<string, DependencyContainer> contexts;
        
        private const int _CAPACITY = 16;
        private const string _GLOBAL_APPLICATION_CONTEXT = "GlobalApplicationContext";
        
        internal ProjectData() {
            contexts = new Dictionary<string, DependencyContainer>(_CAPACITY);
        }
        
        public void Add(List<IDependency> dependencies) => Add(_GLOBAL_APPLICATION_CONTEXT, dependencies);
        
        public void Add(string contextKey, List<IDependency> dependencies) {
            if (contexts.TryGetValue(contextKey, out DependencyContainer container)) {
                foreach (IDependency dependency in dependencies) {
                    container.Update(dependency);
                }
            } else {
                container = new DependencyContainer(dependencies);
                contexts.Add(contextKey, container);
            }
        }
        
        public void Add(IDependency dependencies) => Add(_GLOBAL_APPLICATION_CONTEXT, dependencies);
        
        public void Add(string contextKey, IDependency dependency) {
            if (contexts.TryGetValue(contextKey, out DependencyContainer container)) {
                container.Update(dependency);
            } else {
                container = new DependencyContainer(dependency);
                contexts.Add(contextKey, container);
            }
        }
        
        public void Remove<T>(T dependency) where T : IDependency => Remove(_GLOBAL_APPLICATION_CONTEXT, dependency);
        
        public void Remove<T>(string contextKey, T dependency) where T : IDependency {
            Type type = dependency.GetType();
            
            if (viewsContainer != null) {
                viewsContainer.dependencies.Remove(type);
            }
            
            if (contexts.TryGetValue(contextKey, out DependencyContainer container)) {
                container.dependencies.Remove(type);
            }
        }
        
        public void Remove(string contextKey) {
            if (contexts.TryGetValue(contextKey, out DependencyContainer container) == false) {
                return;
            }
            
            contexts.Remove(contextKey);
        }
        
        public bool Get<T>(out T dependency) where T : IDependency {
            Type type = typeof(T);
            
            if (viewsContainer != null && viewsContainer.dependencies.TryGetValue(type, out IDependency tempValue)) {
                dependency = (T)tempValue;
                return true;
            }
            
            foreach (DependencyContainer container in contexts.Values) {
                if (container.dependencies.TryGetValue(type, out IDependency value)) {
                    dependency = (T)value;
                    return true;
                }
            }
            
            dependency = default;
            return false;
        }
    }
}