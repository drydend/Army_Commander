using Bullets.Models;
using MVC.Loop;
using UnityEngine;

namespace Bullets.Views {
    public class BulletView : View, IUnload {
        [field: SerializeField]
        private ParticleSystem _hitParticle;
        
        private BulletModel _model;
        
        public void Construct(BulletModel model) {
            _model = model;
            
            _model.onHit.AddListener(OnHit);
            _model.position.AddListener(ApplyPosition);
            _model.direction.AddListener(ApplyDirection);
        }
        
        public void Unload() {
            _model.onHit.RemoveListener(OnHit);
            _model.position.RemoveListener(ApplyPosition);
            _model.direction.RemoveListener(ApplyDirection);
        }
        
        private void OnHit() {
            ParticleSystem instance = Instantiate(_hitParticle, transform.position, Quaternion.identity);
            instance.Play();
            Destroy(instance.gameObject, 1f);
        }
        
        private void ApplyPosition(Vector3 position) => transform.position = position;
        
        private void ApplyDirection(Vector3 forward) => transform.forward = forward;
    }
}