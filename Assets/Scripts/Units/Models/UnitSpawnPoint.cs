using Global;
using Reactivity.Fields;
using UnityEngine;

namespace Units.Models {
    public class UnitSpawnPoint : ITarget {
        public Vector3 position { get; set; }
        
        public UnitSpawnPoint(Vector3 position) => this.position = position;
    }
}