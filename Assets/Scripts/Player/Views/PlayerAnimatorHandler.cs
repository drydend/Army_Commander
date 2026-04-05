using System;
using MVC.Loop;
using Player.Models;
using UnityEngine;

namespace Player.Views {
    public class PlayerAnimatorHandler : IUnload {
        private static readonly int _state = Animator.StringToHash("State");
        private static readonly int _moveX = Animator.StringToHash("MoveX");
        private static readonly int _moveY = Animator.StringToHash("MoveY");
        private readonly PlayerModel _player;
        private readonly Animator _animator;
        
        public PlayerAnimatorHandler(PlayerModel player, Animator animator) {
            _player = player;
            _animator = animator;
            
            _animator.SetFloat(_moveX, 0);
            _animator.SetFloat(_moveY, 0);
            
            _player.lookDirection.AddListener(ApplyMoveDelta);
            _player.moveDeltaNormalized.AddListener(ApplyMoveDelta);
        }
        
        public void Unload() {
            _player.lookDirection.RemoveListener(ApplyMoveDelta);
            _player.moveDeltaNormalized.RemoveListener(ApplyMoveDelta);
        }
        
        private void ApplyMoveDelta() {
            if (_player.moveDeltaNormalized.value == Vector3.zero) {
                _animator.SetFloat(_moveX, 0);
                _animator.SetFloat(_moveY, 0);
                return;
            }
            
            
            Quaternion rotation = Quaternion.FromToRotation(Vector3.forward, _player.lookDirection.value);
            Vector3 localMove = Quaternion.Inverse(rotation) * _player.moveDeltaNormalized.value;
            
            _animator.SetFloat(_moveX, localMove.x);
            _animator.SetFloat(_moveY, localMove.z);
        }
        
        public void ApplyState(State state) {
            _animator.SetInteger(_state, (int)state);
        }
        
        public enum State {
            Idle = 0,
            Run = 1,
            Attack = 2,
            PowerUp = 3,
            Dead = 4,
            Victory = 5
        }
    }
}