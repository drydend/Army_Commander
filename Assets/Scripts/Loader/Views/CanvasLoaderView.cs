using System;
using DG.Tweening;
using Loader.Models;
using MVC.Contexts;
using MVC.Loop;
using UI;
using UnityEngine;

namespace Loader.Views {
    public class CanvasLoaderView : CanvasUI, IApplyResolving, IUnload, IDontDestroyOnLoad {
        [field: SerializeField]
        public CanvasGroup canvasGroup { get; private set; }
        
        [field: SerializeField]
        public float hideDuration { get; private set; }
        
        [field: SerializeField]
        public Ease easing { get; private set; }
        
        private LoaderModel _loader;
        
        public void ApplyResolving() {
            ProjectContext.data.Get(out _loader);
            
            _loader.close.AddListener(Close);
            _loader.open.AddListener(Show);
        }
        
        public void Unload() {
            _loader.close.RemoveListener(Close);
            _loader.open.RemoveListener(Show);
        }
        
        private void Close() {
            canvasGroup.DOFade(0, hideDuration).SetEase(easing).SetUpdate(true).OnComplete(() => gameObject.SetActive(false));
        }

        private void Show() {
            gameObject.SetActive(true);
            canvasGroup.alpha = 0;
            canvasGroup.DOFade(1, hideDuration).SetEase(easing).SetUpdate(true).OnComplete(OnShowCompleted);
        }
        
        private void OnShowCompleted() => _loader.openCompleted.Send();
    }
}