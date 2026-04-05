namespace MVC.Bind {
    public abstract class Binder {
        public abstract IDependency BindDependency();
    }
    
    public abstract class Binder<T> : Binder where T : IDependency, new() {
        public T Bind() {
            T model = New();
            Bind(model);
            return model;
        }
        
        protected virtual void Bind(T model) { }
        
        protected virtual T New() => new T();
        
        public override IDependency BindDependency() => Bind();
    }
}