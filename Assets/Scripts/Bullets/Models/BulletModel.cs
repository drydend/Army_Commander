using MVC;
using Reactivity.Fields;
using Units.Models;
using UnityEngine;
using Weapon.Views;

namespace Bullets.Models {
    public class BulletModel : IDependency {
        public const float MAX_LIFE_TIME = 10f;
        
        public float lifeTime;
        public BulletConfig config;
        
        public IDependency source;
        
        public GroupType group;
        public Observed<Vector3> position;
        public Observed<Vector3> direction;
        
        public InputListener<RaycastHit> onHit;
        public InputListener destroy;
    }
}