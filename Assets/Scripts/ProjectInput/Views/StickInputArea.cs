using System;
using MVC.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityInput = UnityEngine.Input;

namespace ProjectInput.Views {
    [RequireComponent(typeof(Image))]
    [DisallowMultipleComponent]
    public sealed class StickInputArea : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler {
        [field: SerializeField]
        private Image _thisImage;
        
        private float _radius;
        private Action<Vector2> _onDown;
        private Action<Vector2, float> _onMove;
        private Action _onUp;
        
        private Vector2 _startPosition;
        private Vector2 _direction;
        private float _force;
        private int _pointerId;
        private bool _isPointerMove;
        
        private bool _isActive;
        
        public void Init(float radius) {
            _radius = radius;
            
            _startPosition = new Vector2(Screen.width * 0.5f, Screen.width * 0.5f);
            _direction = Vector2.up;
            _force = 0f;
            
            _isPointerMove = false;
        }
        
        public void SetState(bool isActive) => _isActive = isActive;
        
        public void SetInteractable(bool isVisible) => _thisImage.enabled = isVisible;
        
        public void Tick() {
            if (!_isActive) {
                return;
            }
            
            if (_isPointerMove) {
                _onMove(_direction, _force);
            }
        }
        
        public void Contruct(Action<Vector2> onDown, Action<Vector2, float> onMove, Action onUp) {
            _onDown = onDown;
            _onMove = onMove;
            _onUp = onUp;
        }
        
        public void ClearInput() {
            _isPointerMove = false;
            _direction = Vector2.zero;
            _force = 0;
            _onMove(Vector2.zero, 0);
            _onUp();
        }
        
        public void OnDrag(PointerEventData eventData) {
            if (eventData.pointerId != _pointerId) {
                return;
            }
            
        #if UNITY_EDITOR
            Vector2 position = eventData.position;
        #else
            Vector2 position;
            
            if (_pointerId < Input.touchCount && _pointerId >= 0) {
                position = Input.touches[_pointerId].position;
            } else {
                position = Input.mousePosition;
            }
        #endif
            
            _direction = (Vector2.MoveTowards(_startPosition, position, _radius) - _startPosition).normalized;
            _force = Math.Min(Vector2.Distance(_startPosition, position) * 2, _radius) / _radius;
        }
        
        public void OnPointerDown(PointerEventData eventData) {
            if (_isPointerMove) {
                return;
            }
            
            _isPointerMove = true;
            _startPosition = eventData.pressPosition;
            _pointerId = eventData.pointerId;
            _onDown(_startPosition);
        }
        
        public void OnPointerUp(PointerEventData eventData) {
            if (eventData.pointerId != _pointerId) {
                return;
            }
            
            if (!_isPointerMove) {
                return;
            }
            
            _direction = Vector2.zero;
            _force = 0;
            _isPointerMove = false;
            _onUp();
        }
        
    #if UNITY_EDITOR
        
        [ContextMenu(InspectorNames.SOFT_RESET)]
        private void Reset() {
            _thisImage = GetComponent<Image>();
            
            UnityEditor.EditorUtility.SetDirty(this);
        }
        
    #endif
    }
}