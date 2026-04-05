using System;
using Buildings.Models;
using Economy;
using UnityEngine;

namespace Buildings.Views {
    [Serializable]
    public class BuildingConfig {
        [field: SerializeField]
        public BuildingModel.State defaultState { get; private set; }
        
        [field: SerializeField]
        public MoneyLink cost { get; private set; }
        
        [field: SerializeField]
        public float scaleAnimationDuration { get; private set; }
        
        [field: SerializeField]
        public float jumpAnimationHeight { get; private set; }
        
        [field: SerializeField]
        public float jumpAnimationPower { get; private set; }
        
        [field: SerializeField]
        public ParticleSystem activationParticle { get; private set; }
    }
}