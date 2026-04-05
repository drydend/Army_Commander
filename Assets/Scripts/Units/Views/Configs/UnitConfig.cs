using System;
using Economy;
using Units.Models;
using UnityEngine;

namespace Units.Views {
    [Serializable]
    public class UnitConfig {
        [field: SerializeField]
        public GroupType group { get; private set; }
        
        [field: SerializeField]
        public float moveSpeed { get; private set; }
        
        [field: SerializeField]
        public int health { get; private set; }
        
        [field: SerializeField]
        public float deathAnimationDuration { get; private set; }
        
        [field: SerializeField]
        public MoneyLink deathReward { get; private set; }
    }
}