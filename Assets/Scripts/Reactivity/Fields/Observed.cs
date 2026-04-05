namespace Reactivity.Fields {
    public class Observed<T> {
        public T value => _value;
        
        protected T _value;
        
        private readonly LazyList<ActionListener> _listeners;
        private readonly LazyList<ActionListener<T>> _listenersValue;
        private readonly LazyList<ActionListener<T, T>> _listenersChange;
        
        public Observed(T data) {
            _value = data;
            _listeners = new LazyList<ActionListener>();
            _listenersValue = new LazyList<ActionListener<T>>();
            _listenersChange = new LazyList<ActionListener<T, T>>();
        }
        
        public Observed() {
            _value = default;
            _listeners = new LazyList<ActionListener>();
            _listenersValue = new LazyList<ActionListener<T>>();
            _listenersChange = new LazyList<ActionListener<T, T>>();
        }
        
        public void SetSilent(T newValue) => _value = newValue;
        
        public virtual void Set(T newValue) {
            T current = _value;
            _value = newValue;
            
            if (_listeners.isDirty) {
                _listeners.Apply();
            }
            
            if (_listenersValue.isDirty) {
                _listenersValue.Apply();
            }
            
            if (_listenersChange.isDirty) {
                _listenersChange.Apply();
            }
            
            for (int i = 0; i < _listeners.count; i++) {
                _listeners[i].Invoke();
            }
            
            for (int i = 0; i < _listenersValue.count; i++) {
                _listenersValue[i].Invoke(newValue);
            }
            
            for (int i = 0; i < _listenersChange.count; i++) {
                _listenersChange[i].Invoke(current, newValue);
            }
        }
        
        public Observed<T> AddListener(ActionListener listener) {
            _listeners.Add(listener);
            return this;
        }
        
        public Observed<T> AddListener(ActionListener<T> listener) {
            _listenersValue.Add(listener);
            return this;
        }
        
        public Observed<T> AddListener(ActionListener<T, T> listener) {
            _listenersChange.Add(listener);
            return this;
        }
        
        public Observed<T> RemoveListener(ActionListener listener) {
            _listeners.Remove(listener);
            return this;
        }
        
        public Observed<T> RemoveListener(ActionListener<T> listener) {
            _listenersValue.Remove(listener);
            return this;
        }
        
        public Observed<T> RemoveListener(ActionListener<T, T> listener) {
            _listenersChange.Remove(listener);
            return this;
        }
        
        public static implicit operator T(Observed<T> observed) => observed.value;
        
        public override string ToString() => $"{value}";
    }
}