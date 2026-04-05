using Bullets.Models;
using MVC.Controllers;
using MVC.Loop;
using UnityEngine;

namespace Bullets.Controllers {
    public class BulletLifeTimeController : IController, ITick {
        private BulletModel _model;
        
        public BulletLifeTimeController(BulletModel model) {
            _model = model;
        }
        
        public void Tick() {
            if (_model.lifeTime >= BulletModel.MAX_LIFE_TIME) {
                _model.destroy.Send();
                return;
            }
            
            _model.lifeTime += Time.deltaTime;
        }
    }
}