using System;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

namespace Reactivity.Fields {
    public sealed class InputListener {
        private readonly LazyList<ActionListener> _listeners;
        
        public InputListener() {
            _listeners = new LazyList<ActionListener>();
        }
        
        public InputListener(ActionListener action) : this() => AddListener(action);
        
        public void Send() {
            if (_listeners.isDirty) {
                _listeners.Apply();
            }
            
            for (int i = 0; i < _listeners.count; i++) {
                _listeners[i].Invoke();
            }
        }
        
        public InputListener AddListener(ActionListener listener) {
            _listeners.Add(listener);
            return this;
        }
        
        public InputListener RemoveListener(ActionListener listener) {
            _listeners.Remove(listener);
            return this;
        }
    }
    
    public sealed class InputListener<T> {
        private readonly LazyList<ActionListener> _listeners;
        private readonly LazyList<ActionListener<T>> _listenersValue;
        
        public InputListener() {
            _listeners = new LazyList<ActionListener>();
            _listenersValue = new LazyList<ActionListener<T>>();
        }
        
        public InputListener(ActionListener action) : this() => AddListener(action);
        
        public InputListener(ActionListener<T> action) : this() => AddListener(action);
        
        public void Send(T value) {
            if (_listeners.isDirty) {
                _listeners.Apply();
            }
            
            if (_listenersValue.isDirty) {
                _listenersValue.Apply();
            }
            
            for (int i = 0; i < _listeners.count; i++) {
                _listeners[i].Invoke();
            }
            
            for (int i = 0; i < _listenersValue.count; i++) {
                _listenersValue[i].Invoke(value);
            }
        }
        
        public void Send(params T[] values) {
            if (_listeners.isDirty) {
                _listeners.Apply();
            }
            
            if (_listenersValue.isDirty) {
                _listenersValue.Apply();
            }
            
            for (int i = 0; i < _listeners.count; i++) {
                _listeners[i].Invoke();
            }
            
            for (int valueId = 0; valueId < values.Length; valueId++) {
                T value = values[valueId];
                
                for (int i = 0; i < _listenersValue.count; i++) {
                    _listenersValue[i].Invoke(value);
                }
            }
        }
        
        public InputListener<T> AddListener(ActionListener listener) {
            _listeners.Add(listener);
            return this;
        }
        
        public InputListener<T> AddListener(ActionListener<T> listener) {
            _listenersValue.Add(listener);
            return this;
        }
        
        public InputListener<T> RemoveListener(ActionListener listener) {
            _listeners.Remove(listener);
            return this;
        }
        
        public InputListener<T> RemoveListener(ActionListener<T> listener) {
            _listenersValue.Remove(listener);
            return this;
        }
    }
    
    public sealed class InputListener<T1, T2> {
        private readonly LazyList<ActionListener> _listeners;
        private readonly LazyList<ActionListener<T1, T2>> _listenersValue;
        
        public InputListener() {
            _listeners = new LazyList<ActionListener>();
            _listenersValue = new LazyList<ActionListener<T1, T2>>();
        }
        
        public InputListener(ActionListener action) : this() => AddListener(action);
        
        public InputListener(ActionListener<T1, T2> action) : this() => AddListener(action);
        
        public void Send(T1 value1, T2 value2) {
            if (_listeners.isDirty) {
                _listeners.Apply();
            }
            
            if (_listenersValue.isDirty) {
                _listenersValue.Apply();
            }
            
            for (int i = 0; i < _listeners.count; i++) {
                _listeners[i].Invoke();
            }
            
            for (int i = 0; i < _listenersValue.count; i++) {
                _listenersValue[i].Invoke(value1, value2);
            }
        }
        
        public InputListener<T1, T2> AddListener(ActionListener listener) {
            _listeners.Add(listener);
            return this;
        }
        
        public InputListener<T1, T2> AddListener(ActionListener<T1, T2> listener) {
            _listenersValue.Add(listener);
            return this;
        }
        
        [HideInCallstack, IgnoredByDeepProfiler]
        public InputListener<T1, T2> RemoveListener(ActionListener listener) {
            _listeners.Remove(listener);
            return this;
        }
        
        public InputListener<T1, T2> RemoveListener(ActionListener<T1, T2> listener) {
            _listenersValue.Remove(listener);
            return this;
        }
    }
}