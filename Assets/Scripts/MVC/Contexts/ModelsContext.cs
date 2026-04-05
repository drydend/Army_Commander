using System.Collections.Generic;
using MVC.Bind;
using MVC.Extensions;

namespace MVC.Contexts {
    public abstract class ModelsContext {
        private string _key;
        
        public readonly List<IDependency> dependencies;
        
        protected ModelsContext() {
            dependencies = new List<IDependency>();
        }
        
        public void CreateModels(string key) {
            _key = key;
            Bind();
            Add(dependencies);
        }
        
        public void Unload() {
            dependencies.TryUnload();
        }
        
        protected void Add(Binder binder) {
            IDependency dependency = binder.BindDependency();
            ProjectContext.data.Add(_key, dependency);
            dependencies.Add(dependency);
        }
        
        protected abstract void Bind();
        
        public virtual void Add(List<IDependency> parameters) { }
    }
}