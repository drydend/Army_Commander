using System;
using DG.Tweening;
using Global.Views;
using MVC.Loop;
using MVC.Views;
using Units.Models;
using UnityEngine;
using UnityEngine.AI;

namespace Units.Views {
    public abstract class UnitView : View, IUnload {
        [field: SerializeField]
        public Collider collider { get; private set; }
        
        [field: SerializeField]
        public UnitConfig baseConfig { get; private set; }
        
        [field: SerializeField]
        public NavMeshAgent navMeshAgent { get; private set; }
        
        [field: SerializeField]
        public int groupId { get; private set; }
        
        [field: SerializeField]
        public Animator animator { get; private set; }
        
        [field: SerializeField]
        public DamageableView damageableView { get; private set; }
        
        public abstract void Unload();
        
        public void SetGroup(int groupId) => this.groupId = groupId;
        
        protected virtual void ToDead() {
            collider.enabled = false;
            int layer = LayerMask.GetMask("Floor");
            Vector3 floorPosition = transform.position;
            
            if (Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, out RaycastHit hitInfo, 10f, layer)) {
                floorPosition = hitInfo.point;
            }
            
            transform.DOMove(floorPosition - Vector3.one * 2f, baseConfig.deathAnimationDuration)
                     .SetEase(Ease.Linear)
                     .SetDelay(0.5f)
                     .OnComplete(() => gameObject.SetActive(false));
        }
    }
    
    public abstract class UnitView<T> : UnitView where T : UnitModel {
        protected T _model;
        
        public virtual void Construct(T model) {
            _model = model;
            
            damageableView.Construct(_model);
            ApplyLookDirection(_model.lookDirection);
            
            _model.lookDirection.AddListener(ApplyLookDirection);
        }
        
        public override void Unload() {
            _model.lookDirection.RemoveListener(ApplyLookDirection);
        }
        
        private void ApplyLookDirection(Vector3 lookDirection) {
            if (lookDirection == Vector3.zero) {
                Debug.Log("Set Look Direction to zero");
            }
            
            transform.forward = lookDirection;
        }
    }
}