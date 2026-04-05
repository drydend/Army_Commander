using System;
using System.Collections.Generic;
using Bullets.Models;
using MVC.Contexts;
using MVC.Loop;
using MVC.Views;
using UnityEngine;

namespace Bullets.Views {
    public class BulletViewPool : View, IGeneratedSceneContext, IApplyResolving, IUnload {
        private Dictionary<BulletModel, BulletView> _bullets;
        
        private BulletsModel _model;
        
        public void ApplyResolving() {
            ProjectContext.data.Get(out _model);
            
            _bullets = new Dictionary<BulletModel, BulletView>();
            
            _model.all.AddOnAddListener(AddView);
            _model.all.AddOnRemoveListener(RemoveView);
        }
        
        public void Unload() {
            _model.all.RemoveOnAddListener(AddView);
            _model.all.RemoveOnRemoveListener(RemoveView);
            
            foreach (BulletView bullet in _bullets.Values) {
                bullet.Unload();
            }
        }
        
        private void RemoveView(BulletModel model) {
            if (_bullets.TryGetValue(model, out BulletView view)) {
                view.Unload();
                Destroy(view.gameObject);
                _bullets.Remove(model);
            }
        }
        
        private void AddView(BulletModel model) {
            Quaternion rotation = Quaternion.FromToRotation(Vector3.forward, model.direction);
            BulletView instance = Instantiate(model.config.view, model.position, rotation, transform);
            instance.Construct(model);
            _bullets.Add(model, instance);
        }
    }
}