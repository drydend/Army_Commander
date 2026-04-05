using Bullets.Models;
using MVC.Controllers;
using MVC.Loop;
using UnityEngine;

namespace Bullets.Controllers {
    public class BulletMoveController : IController, ITick {
        private readonly BulletModel _model;
        private readonly int _layer;
        
        public BulletMoveController(BulletModel model, int layer) {
            _model = model;
            _layer = layer;
        }
        
        public void Tick() {
            Vector3 targetPosition = _model.position.value + _model.direction.value * (_model.config.speed * Time.deltaTime);
            
            if (Physics.Linecast(_model.position.value, targetPosition, out RaycastHit hit, _layer)) {
                _model.onHit.Send(hit);
                return;
            }
            
            _model.position.Set(targetPosition);
        }
    }
}