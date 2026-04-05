using System;
using Buildings.Models;
using DG.Tweening;
using MVC.Loop;
using Sounds.Service;
using UnityEngine;

namespace Buildings.Views {
    public abstract class BuildingView : View, IUnload {
        [field: SerializeField]
        public BuildingConfig buildingConfig { get; private set; }
        
        public abstract void Unload();
    }
    
    public abstract class BuildingView<T> : BuildingView where T : BuildingModel {
        protected T _model;
        
        public virtual void Construct(T model) {
            _model = model;
            
            if (_model.state.value == BuildingModel.State.Active) {
                gameObject.SetActive(true);
            } else {
                gameObject.SetActive(false);
            }
            
            _model.state.AddListener(OnStateChanged);
        }
        
        public override void Unload() {
            _model.state.RemoveListener(OnStateChanged);
        }
        
        private void OnStateChanged(BuildingModel.State state) {
            switch (state) {
                case BuildingModel.State.Inactive: ToInactive(); break;
                case BuildingModel.State.Active: ToActive(); break;
            }
        }
        
        protected virtual void ToInactive() {
            gameObject.SetActive(false);
        }
        
        protected virtual void ToActive() {
            gameObject.SetActive(true);
            
            transform.localScale = Vector3.zero;
            transform.DOScale(Vector3.one, buildingConfig.scaleAnimationDuration).SetEase(Ease.OutBounce);
            
            Vector3 jumpPosition = transform.position + Vector3.up * buildingConfig.jumpAnimationHeight;
            transform.DOJump(jumpPosition, buildingConfig.jumpAnimationHeight, 1, buildingConfig.scaleAnimationDuration).SetEase(Ease.OutBounce);
            CreateSpawnEffect();
            SoundService.instance.PlaySfx(SoundService.parameters.buildingSpawnSound);
        }
        
        private void CreateSpawnEffect() {
            Quaternion rotation = buildingConfig.activationParticle.transform.rotation;
            ParticleSystem effectInstance = Instantiate(buildingConfig.activationParticle, transform.position + Vector3.up * 0.5f,  rotation);
            effectInstance.Play();
            Destroy(effectInstance.gameObject, 5f);
        }
    }
}