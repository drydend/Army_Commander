using System;
using UnityEngine;

namespace Weapon.Views {
    [Serializable]
    public class WeaponConfig {
        [field: SerializeField]
        public Transform bulletSourcePosition { get; private set; }
        
        [field: SerializeField]
        public float attackRadius { get; private set; }
        
        [field: SerializeField]
        public float spreading { get; private set; }
    }
}