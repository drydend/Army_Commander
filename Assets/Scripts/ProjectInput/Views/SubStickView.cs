using MVC.Utilities;
using ProjectInput.Views;
using UnityEngine;
using UnityEngine.UI;

namespace Project.ProjectInput.Views {
    [RequireComponent(typeof(Image))]
    [DisallowMultipleComponent]
    public sealed class SubStickView : MonoBehaviour {
        [field: SerializeField]
        private Color _showedColor;
        
        [field: SerializeField]
        private Color _hiddenColor;
        
        [field: SerializeField]
        private RectTransform _thisRectTransform;
        
        [field: SerializeField]
        private Image _thisImage;
        
        public void Show() => _thisImage.color = _showedColor;
        
        public void Hide() => _thisImage.color = _hiddenColor;
        
        public void ResetPosition() => _thisRectTransform.anchoredPosition = Vector2.zero;
        
        public void SetPosition(Vector2 newPosition) => _thisRectTransform.anchoredPosition = newPosition;
        
    #if UNITY_EDITOR
        
        [ContextMenu(InspectorNames.SOFT_RESET)]
        public void Reset() {
            _thisRectTransform = GetComponent<RectTransform>();
            _thisImage = GetComponent<Image>();
            
            StickView stickView = GetComponentInParent<StickView>();
            
            if (stickView != null) {
                _showedColor = stickView.showedColor;
                _hiddenColor = stickView.hiddenColor;
            }
            
            UnityEditor.EditorUtility.SetDirty(this);
        }
        
    #endif
    }
}