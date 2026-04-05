using DG.Tweening;
using Level.Model;
using MVC.Contexts;
using MVC.Loop;
using UI;
using UnityEngine;

namespace Level.Views {
    public class LevelWinWindow : CanvasUI, IApplyResolving, IUnload {
        [field: SerializeField]
        public CanvasGroup canvasGroup { get; private set; }
        
        [field: SerializeField]
        public View[] components { get; private set; }
        
        private LevelWinWindowModel _model;
        
        public void ApplyResolving() {
            ProjectContext.data.Get(out _model);
            
            OnVisibleStateChanged(_model.isVisible);
            _model.isVisible.AddListener(OnVisibleStateChanged);
        }
        
        public override void BeginPlay() {
            base.BeginPlay();
            this.Connect(components);
        }
        
        public void Unload() {
            _model.isVisible.RemoveListener(OnVisibleStateChanged);
        }
        
        private void OnVisibleStateChanged(bool isOpen) {
            if (isOpen) {
                gameObject.SetActive(true);
                canvasGroup.alpha = 0;
                canvasGroup.DOFade(1, 0.5f).SetEase(Ease.OutQuad).SetUpdate(true);
            } else {
                gameObject.SetActive(false);
            }
        }
    }
}