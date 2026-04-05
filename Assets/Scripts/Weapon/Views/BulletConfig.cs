using System;
using Bullets.Views;
using UnityEngine;

namespace Weapon.Views {
    [Serializable]
    public class BulletConfig {
        [field: SerializeField]
        public BulletView view { get; private set; }
        
        [field: SerializeField]
        public float speed { get; private set; }
        
        [field: SerializeField]
        public int damage { get; private set; }
    }
}