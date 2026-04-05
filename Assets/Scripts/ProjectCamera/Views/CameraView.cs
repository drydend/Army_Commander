using Boot.Contexts;
using MVC;
using MVC.Contexts;
using MVC.Loop;
using MVC.Views;
using ProjectCamera.Models;
using UnityEngine;

namespace ProjectCamera.Views {
    public class CameraView : View, IApplyResolving, IUnload, IDependency, IDontDestroyOnLoad {
        [field: SerializeField]
        public Camera mainCamera { get; private set; }
        
        [field: SerializeField]
        public Camera uiCamera { get; private set; }
        
        private CameraModel _model;
        
        public void ApplyResolving() {
            ProjectContext.data.Get(out _model);
            
            _model.position.AddListener(ApplyPosition);
            _model.rotation.AddListener(ApplyRotation);
        }
        
        public void Unload() {
            _model.position.RemoveListener(ApplyPosition);
            _model.rotation.RemoveListener(ApplyRotation);
        }
        
        private void ApplyPosition(Vector3 position) => transform.position = position;
        
        private void ApplyRotation(Quaternion rotation) => transform.rotation = rotation;
    }
}