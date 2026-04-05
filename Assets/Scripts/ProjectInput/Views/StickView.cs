using MVC.Utilities;
using Project.ProjectInput.Views;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectInput.Views {
    [RequireComponent(typeof(Image))]
    [DisallowMultipleComponent]
    public sealed class StickView : MonoBehaviour {
        public float radius => _radius;
        
        [field: SerializeField]
        private float _radiusOffset;
        
        [field: SerializeField]
        private RectTransform _root;
        
        [field: SerializeField]
        private SubStickView _subStick;
        
        [field: SerializeField]
        public Color showedColor { get; private set; }
        
        [field: SerializeField]
        public Color hiddenColor { get; private set; }
        
        [field: SerializeField]
        private RectTransform _thisRectTransform;
        
        [field: SerializeField]
        private Image _thisImage;
        
        private Vector2 _aspect;
        private float _radius;
        private Vector2 _startPosition;
        
        public void Init() {
            _aspect = _root.sizeDelta / new Vector2(Screen.width, Screen.height);
            _radius = _thisRectTransform.sizeDelta.x * 0.5f + _radiusOffset;
            _startPosition = _thisRectTransform.anchoredPosition;
        }
        
        public void SetVisibility(bool isVisible) => gameObject.SetActive(isVisible);
        
        public void HideAndResetPosition() {
            Hide();
            ResetPositions();
        }
        
        public void Hide() {
            _thisImage.color = hiddenColor;
            _subStick.Hide();
        }
        
        public void Show() {
            _thisImage.color = showedColor;
            _subStick.Show();
        }
        
        public void SetPosition(Vector2 newPosition) {
        #if UNITY_EDITOR
            _aspect = _root.sizeDelta / new Vector2(Screen.width, Screen.height);
        #endif
            
            _thisRectTransform.anchoredPosition = newPosition * _aspect;
        }
        
        public void ResetPositions() {
            _thisRectTransform.anchoredPosition = _startPosition;
            ResetSubStickPosition();
        }
        
        public void ResetSubStickPosition() => _subStick.ResetPosition();
        
        public void SetSubStickPosition(Vector2 direction, float force) => _subStick.SetPosition(direction * (_radius * force));
        
    #if UNITY_EDITOR
        
        [ContextMenu(InspectorNames.SOFT_RESET)]
        public void Reset() {
            _thisRectTransform = GetComponent<RectTransform>();
            _thisImage = GetComponent<Image>();
            _subStick = GetComponentInChildren<SubStickView>();
            
            if (_subStick != null) {
                _subStick.Reset();
            }
            
            UnityEditor.EditorUtility.SetDirty(this);
        }
        
    #endif
    }
}