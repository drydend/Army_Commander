using System;
using Units.Views;
using UnityEngine;

namespace Barracks.Views {
    [Serializable]
    public class BarrackConfig {
        [field: SerializeField]
        public UnitView unit { get; private set; }
        
        [field: SerializeField]
        public float cooldown { get; private set; }
        
        [field: SerializeField]
        public Transform spawnPoint { get; private set; }
        
        [field: SerializeField]
        public ParticleSystem unitSpawnEffect { get; private set; }
    }
}