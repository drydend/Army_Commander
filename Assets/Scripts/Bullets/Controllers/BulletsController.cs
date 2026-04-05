using System.Collections.Generic;
using Bullets.Models;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Extensions;
using MVC.Loop;
using UnityEngine;

namespace Bullets.Controllers {
    public class BulletsController : IController, IApplyResolving, IUnload {
        private readonly Dictionary<BulletModel, IController[]> _controllers;
        private readonly BulletsModel _bullets;
        private readonly int _layerMask;
        
        public BulletsController() {
            _controllers = new Dictionary<BulletModel, IController[]>();
            ProjectContext.data.Get(out _bullets);
            _layerMask = LayerMask.GetMask("Default", "Player", "Unit", "Floor");
        }
        
        public void ApplyResolving() {
            _bullets.all.AddOnAddListener(AddControllers);
            _bullets.all.AddOnRemoveListener(RemoveControllers);
        }
        
        public void Unload() {
            _bullets.all.RemoveOnAddListener(AddControllers);
            _bullets.all.RemoveOnRemoveListener(RemoveControllers);
        }
        
        private void RemoveControllers(BulletModel model) {
            if (_controllers.Remove(model, out IController[] controllers)) {
                this.Disconnect(controllers);
            }
        }
        
        private void AddControllers(BulletModel model) {
            IController[] controllers = CreateControllers(model);
            _controllers.Add(model, controllers);
            this.Connect(controllers);
        }
        
        private IController[] CreateControllers(BulletModel model) {
            return new IController[] {
                new BulletMoveController(model, _layerMask),
                new BulletHitController(model),
                new BulletLifeTimeController(model),
                new BulletDestroyController(model, _bullets),
            };
        }
    }
}