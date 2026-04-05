using System.Collections.Generic;
using Bullets.Models;
using Coins.Models;
using Global;
using MVC;
using Player.Views;
using Reactivity.Fields;
using Units.Models;
using UnityEngine;
using Weapon.Models;

namespace Player.Models {
    public class PlayerModel : ITarget, IDamageable, IBulletEmitter {
        public PlayerConfig data;
        public Transform transform;
        
        public Vector3 position => transform.position;
        public Observed<Vector3> moveDeltaNormalized;
        public Observed<Vector3> lookDirection { get; set; }
        
        public Observed<int> currentHealth { get; set; }
        public Observed<GroupType> group { get; set; }
        
        public Observed<State> state;
        public Observed<ITarget> target { get; set; }
        
        public CharacterController characterController;
        
        public Transform coinStackParent;
        public List<CoinModel> collectedCoins;
        
        public WeaponModel weapon;
        public InputListener<int> takeDamage { get; set; }
        
        public enum State {
            Idle,
            Run,
            Attack,
            PowerUp,
            Dead,
            Victory
        }
    }
}