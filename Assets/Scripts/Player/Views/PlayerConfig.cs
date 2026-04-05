using System;
using UnityEngine;

namespace Player.Views {
    [Serializable]
    public class PlayerConfig {
        [field: SerializeField]
        public float speed { get; private set; }
        
        [field: SerializeField]
        public float rotationSpeed { get; private set; }
        
        [field: SerializeField]
        public float coinCollectRadius { get; private set; }
        
        [field: SerializeField]
        public float coinStackSpacing { get; private set; }
        
        [field: SerializeField]
        public float coinFillCooldown { get; private set; } = 0.15f;
    }
}