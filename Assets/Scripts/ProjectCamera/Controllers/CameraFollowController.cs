using System;
using Global;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Loop;
using ProjectCamera.Models;
using ProjectCamera.Parameters;
using UnityEngine;

namespace ProjectCamera.Controllers {
    public class CameraFollowController : IController, IBeginPlay, ITick {
        private readonly CameraFollowModel _model;
        
        private readonly CameraModel _camera;
        
        private readonly CameraParameters _parameters;
        
        public CameraFollowController() {
            ProjectContext.data.Get(out _model);
            ProjectContext.data.Get(out _camera);
            ProjectContext.data.Get(out _parameters);
        }
        
        public void BeginPlay() {
            _camera.rotation.Set(Quaternion.Euler(_parameters.defaultRotation));
        }
        
        public void Tick() {
            if (_model.target.value == null) {
                return;
            }
            
            ApplyPosition(_model.target.value.position);
        }
        
        private void ApplyPosition(Vector3 targetPosition) {
            Vector3 actualPosition = targetPosition;
            actualPosition.y = 0;
            actualPosition += _parameters.followOffset;
            
            _camera.position.Set(actualPosition);
        }
    }
}