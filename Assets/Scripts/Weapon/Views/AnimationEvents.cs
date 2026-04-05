using System;
using UnityEngine;

namespace Weapon.Views {
    public class AnimationEvents : MonoBehaviour {
        public event Action onShoot;
        public event Action onShootCompleted;
        
        public void OnShoot() => onShoot?.Invoke();
        
        public void OnShootCompleted() => onShootCompleted?.Invoke();
    }
}