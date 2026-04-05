using System;
using Barracks.Models;
using Buildings.Views;
using UnityEngine;

namespace Barracks.Views {
    public class BarrackView : BuildingView<BarrackModel> {
        [field: SerializeField]
        public BarrackConfig barrackConfig { get; private set; }
        
        public override void Construct(BarrackModel model) {
            base.Construct(model);
            
            _model.onSpawn.AddListener(OnSpawn);
        }
        
        public override void Unload() {
            base.Unload();
            
            _model.onSpawn.RemoveListener(OnSpawn);
        }
        
        private void OnSpawn() {
            ParticleSystem effectInstance = Instantiate(barrackConfig.unitSpawnEffect, barrackConfig.spawnPoint.position, Quaternion.identity);
            effectInstance.Play();
            Destroy(effectInstance.gameObject, 5f);
        }
    }
}