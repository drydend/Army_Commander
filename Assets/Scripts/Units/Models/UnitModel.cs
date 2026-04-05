using Global;
using MVC;
using Reactivity.Fields;
using Units.Views;
using UnityEngine;
using UnityEngine.AI;

namespace Units.Models {
    public class UnitModel : IDependency, ITarget, IDamageable {
        public Transform transform;
        public UnitConfig data;
        
        public Vector3 position => transform.position;
        
        public Observed<GroupType> group { get; set; }
        
        public Observed<int> currentHealth { get; set; }
        public NavMeshAgent agent;
        public Observed<Vector3> lookDirection { get; set; }
        
        public Observed<int> groupId;
        
        public Vector3 defaultLookDirection;
        public UnitSpawnPoint spawnPosition;
        
        public Observed<ITarget> target { get; set; }
        
        public InputListener<int> takeDamage { get; set; }
        public InputListener onDied;
    }
}