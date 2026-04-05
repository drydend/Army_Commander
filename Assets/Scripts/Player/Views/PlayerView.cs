using System;
using Global.Views;
using MVC;
using MVC.Contexts;
using MVC.Loop;
using MVC.Utilities;
using MVC.Views;
using Player.Models;
using UnityEngine;
using Weapon.Views;

namespace Player.Views {
    public class PlayerView : View, IDependency, IApplyResolving, IUnload {
        [field: SerializeField]
        public PlayerConfig config { get; private set; }
        
        [field: SerializeField]
        public Animator animator { get; private set; }
        
        [field: SerializeField]
        public CharacterController characterController { get; private set; }
        
        [field: SerializeField]
        public DamageableView damageableView { get; private set; }
        
        [field: SerializeField]
        public WeaponView weapon { get; private set; }
        
        [field: SerializeField]
        public Transform coinStackPosition { get; private set; }
        
        private PlayerAnimatorHandler _animation;
        
        private PlayerModel _player;
        
        public void ApplyResolving() {
            ProjectContext.data.Get(out _player);
            
            this.ConnectWeapon(weapon, _player.weapon);
            damageableView.Construct(_player);
            _animation = new PlayerAnimatorHandler(_player, animator);
            
            ApplyLookDirection(_player.lookDirection);
            _player.lookDirection.AddListener(ApplyLookDirection);
            _player.state.AddListener(ApplyState);
        }
        
        public void Unload() {
            _player.state.RemoveListener(ApplyState);
            _player.lookDirection.RemoveListener(ApplyLookDirection);
        }
        
        private void ApplyLookDirection(Vector3 value) {
            Quaternion rotation = Quaternion.LookRotation(value);
            transform.rotation = rotation;
        }
        
        private void ApplyState(PlayerModel.State state) {
            switch (state) {
                case PlayerModel.State.Idle: _animation.ApplyState(PlayerAnimatorHandler.State.Idle); break;
                case PlayerModel.State.Run: _animation.ApplyState(PlayerAnimatorHandler.State.Run); break;
                case PlayerModel.State.Attack: _animation.ApplyState(PlayerAnimatorHandler.State.Attack); break;
                case PlayerModel.State.PowerUp: _animation.ApplyState(PlayerAnimatorHandler.State.PowerUp); break;
                case PlayerModel.State.Dead: _animation.ApplyState(PlayerAnimatorHandler.State.Dead); break;
                case PlayerModel.State.Victory: _animation.ApplyState(PlayerAnimatorHandler.State.Victory); break;
            }
        }
        
    #if UNITY_EDITOR
        [ContextMenu(InspectorNames.SOFT_RESET)]
        public override void Reset() {
            characterController = GetComponent<CharacterController>();
            
            base.Reset();
        }
    #endif
    }
}