using System;
using UnityEngine;
using Weapon.Views;

namespace Units.Views {
    [Serializable]
    public class RangeUnitConfig {
        [field: SerializeField]
        public float detectionRadius { get; private set; } = 7f;
    }
}