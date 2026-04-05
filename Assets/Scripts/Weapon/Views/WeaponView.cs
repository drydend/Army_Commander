using System;
using MVC.Loop;
using MVC.Views;
using UnityEngine;
using Weapon.Models;

namespace Weapon.Views {
    public abstract class WeaponView : View, IUnload {
        [field: SerializeField]
        public WeaponConfig baseConfig { get; private set; }
        
        public abstract void Unload();
    }
    
    public abstract class WeaponView<T> : WeaponView {
        public abstract void Construct(T model);
    }
}