using System;
using MVC.Contexts;
using MVC.Loop;
using MVC.Views;
using ProjectCamera.Models;
using UnityEngine;

namespace UI {
    public abstract class CanvasUI : View, IBeginPlay {
        [field: SerializeField]
        public Canvas thisCanvas { get; private set; }
        
        public virtual void BeginPlay() {
            ProjectContext.data.Get(out CameraModel camera);
            thisCanvas.worldCamera = camera.uiCamera;
        }
        
    #if UNITY_EDITOR
        public override void Reset() {
            thisCanvas = GetComponent<Canvas>();
            base.Reset();
        }
    #endif
    }
}