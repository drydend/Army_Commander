using Global;
using MVC.Bind;
using Reactivity.Fields;
using Units.Models;
using Units.Views;
using UnityEngine;

namespace Units.Binds {
    public class UnitBaseBind<T> : Binder<T> where T : UnitModel, new() {
        private readonly UnitView _view;
        private readonly Vector3 _spawnPoint;
        
        public UnitBaseBind(UnitView view, Vector3 spawnPoint) {
            _view = view;
            _spawnPoint = spawnPoint;
        }
        
        protected override void Bind(T model) {
            model.data = _view.baseConfig;
            model.transform = _view.transform;
            
            model.agent = _view.navMeshAgent;
            
            model.spawnPosition = new UnitSpawnPoint(_spawnPoint);
            
            model.target = new Observed<ITarget>(model.spawnPosition);
            
            model.group = new Observed<GroupType>(_view.baseConfig.group);
            model.lookDirection = new Observed<Vector3>(_view.transform.forward);
            
            model.currentHealth = new Observed<int>(_view.baseConfig.health);
            model.takeDamage = new InputListener<int>();
            model.onDied = new InputListener();
        }
    }
}