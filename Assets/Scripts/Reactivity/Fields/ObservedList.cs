using System.Collections;
using System.Collections.Generic;

namespace Reactivity.Fields {
    public sealed class ObservedList<T> : IEnumerable<T> {
        public int count => _list.Count;
        
        private readonly List<T> _list;
        
        private readonly LazyList<ActionListener> _onAdd;
        private readonly LazyList<ActionListener<T>> _onAddValue;
        
        private readonly LazyList<ActionListener> _onRemove;
        private readonly LazyList<ActionListener<T>> _onRemoveValue;
        
        private readonly LazyList<ActionListener> _onClear;
        
        public ObservedList(int capacity = 16) {
            _list = new List<T>(capacity);
            
            _onAdd = new LazyList<ActionListener>();
            _onAddValue = new LazyList<ActionListener<T>>();
            
            _onRemove = new LazyList<ActionListener>();
            _onRemoveValue = new LazyList<ActionListener<T>>();
            
            _onClear = new LazyList<ActionListener>();
        }
        
        public T this[int index] {
            get => _list[index];
            set {
                var old = _list[index];
                _list[index] = value;
                
                InvokeRemove(old);
                InvokeAdd(value);
            }
        }
        
        
        private void ApplyAll() {
            if (_onAdd.isDirty) _onAdd.Apply();
            if (_onAddValue.isDirty) _onAddValue.Apply();
            
            if (_onRemove.isDirty) _onRemove.Apply();
            if (_onRemoveValue.isDirty) _onRemoveValue.Apply();
            
            if (_onClear.isDirty) _onClear.Apply();
        }
        
        private void InvokeAdd(T value) {
            ApplyAll();
            
            for (int i = 0; i < _onAdd.count; i++) {
                _onAdd[i].Invoke();
            }
            
            for (int i = 0; i < _onAddValue.count; i++) {
                _onAddValue[i].Invoke(value);
            }
        }
        
        private void InvokeRemove(T value) {
            ApplyAll();
            
            for (int i = 0; i < _onRemove.count; i++) {
                _onRemove[i].Invoke();
            }
            
            for (int i = 0; i < _onRemoveValue.count; i++) {
                _onRemoveValue[i].Invoke(value);
            }
        }
        
        private void InvokeClear() {
            ApplyAll();
            
            for (int i = 0; i < _onClear.count; i++) {
                _onClear[i].Invoke();
            }
        }
        
        
        public void Add(T value) {
            _list.Add(value);
            InvokeAdd(value);
        }
        
        public void Add(params T[] values) {
            for (int i = 0; i < values.Length; i++) {
                _list.Add(values[i]);
                InvokeAdd(values[i]);
            }
        }
        
        public bool Remove(T value) {
            if (!_list.Remove(value))
                return false;
            
            InvokeRemove(value);
            return true;
        }
        
        public void RemoveAt(int index) {
            T value = _list[index];
            _list.RemoveAt(index);
            InvokeRemove(value);
        }
        
        public void Clear() {
            if (_list.Count == 0)
                return;
            
            _list.Clear();
            InvokeClear();
        }
        
        public bool Contains(T value) => _list.Contains(value);
        
        public int IndexOf(T value) => _list.IndexOf(value);
        
        public ObservedList<T> AddOnAddListener(ActionListener listener) {
            _onAdd.Add(listener);
            return this;
        }
        
        public ObservedList<T> AddOnAddListener(ActionListener<T> listener) {
            _onAddValue.Add(listener);
            return this;
        }
        
        public ObservedList<T> RemoveOnAddListener(ActionListener listener) {
            _onAdd.Remove(listener);
            return this;
        }
        
        public ObservedList<T> RemoveOnAddListener(ActionListener<T> listener) {
            _onAddValue.Remove(listener);
            return this;
        }
        
        public ObservedList<T> AddOnRemoveListener(ActionListener listener) {
            _onRemove.Add(listener);
            return this;
        }
        
        public ObservedList<T> AddOnRemoveListener(ActionListener<T> listener) {
            _onRemoveValue.Add(listener);
            return this;
        }
        
        public ObservedList<T> RemoveOnRemoveListener(ActionListener listener) {
            _onRemove.Remove(listener);
            return this;
        }
        
        public ObservedList<T> RemoveOnRemoveListener(ActionListener<T> listener) {
            _onRemoveValue.Remove(listener);
            return this;
        }
        
        public ObservedList<T> AddOnClearListener(ActionListener listener) {
            _onClear.Add(listener);
            return this;
        }
        
        public ObservedList<T> RemoveOnClearListener(ActionListener listener) {
            _onClear.Remove(listener);
            return this;
        }
        
        public IEnumerator<T> GetEnumerator() => _list.GetEnumerator();
        
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        
        public override string ToString() => $"ObservedList<{typeof(T).Name}>";
    }
}