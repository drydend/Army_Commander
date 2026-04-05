using System.Collections.Generic;
using Coins.Models;
using Global;
using MVC.Bind;
using MVC.Contexts;
using Player.Models;
using Player.Views;
using Reactivity.Fields;
using Units.Models;
using UnityEngine;
using Weapon.Binds;

namespace Player.Binds {
    public class PlayerBind : Binder<PlayerModel> {
        private readonly PlayerView _view;
        private readonly PlayerSpawnPointView _spawnPoint;
        
        public PlayerBind() {
            ProjectContext.data.Get(out _view);
            ProjectContext.data.Get(out _spawnPoint);
        }
        
        protected override void Bind(PlayerModel model) {
            _view.transform.position = _spawnPoint.transform.position;
            
            model.data = _view.config;
            model.transform = _view.transform;
            
            model.currentHealth = new Observed<int>(100);
            model.group = new Observed<GroupType>(GroupType.Player);
            model.lookDirection = new Observed<Vector3>(_view.transform.forward);
            model.moveDeltaNormalized = new Observed<Vector3>();
            
            model.state = new Observed<PlayerModel.State>(PlayerModel.State.Idle);
            model.characterController = new Observed<CharacterController>(_view.characterController);
            model.weapon = new WeaponBind(_view.weapon).Bind();
            model.target = new Observed<ITarget>();
            model.coinStackParent = _view.coinStackPosition;
            model.collectedCoins = new List<CoinModel>();
            
            model.takeDamage = new InputListener<int>();
        }
    }
}