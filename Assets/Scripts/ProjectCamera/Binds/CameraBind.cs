using MVC.Bind;
using MVC.Contexts;
using ProjectCamera.Models;
using ProjectCamera.Views;
using Reactivity.Fields;
using UnityEngine;

namespace ProjectCamera.Binds {
    public class CameraBind : Binder<CameraModel> {
        private readonly CameraView _camera;
        
        public CameraBind() {
            ProjectContext.data.Get(out _camera);
        }
        
        protected override void Bind(CameraModel model) {
            model.position = new Observed<Vector3>(_camera.transform.position);
            model.rotation = new Observed<Quaternion>(_camera.transform.rotation);
            
            model.main = _camera.mainCamera;
            model.uiCamera = _camera.uiCamera;
        }
    }
}