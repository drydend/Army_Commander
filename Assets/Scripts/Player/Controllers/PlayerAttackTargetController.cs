using System;
using Global;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Loop;
using Player.Models;
using Units.Models;
using UnityEngine;

namespace Player.Controllers {
    public class PlayerAttackTargetController : IController, ITick {
        private readonly UnitsModel _units;
        private readonly PlayerModel _model;
        
        public PlayerAttackTargetController() {
            ProjectContext.data.Get(out _units);
            ProjectContext.data.Get(out _model);
        }
        
        public void Tick() {
            if (TryGetTargetAtAttackRange(_model.group, out ITarget target)) {
                _model.target.Set(target);
                return;
            }
            
            _model.target.Set(null);
        }
        
        private bool TryGetTargetAtAttackRange(GroupType group, out ITarget target) {
            ITarget closestTarget = null;
            
            for (int unitId = 0; unitId < _units.all.count; unitId++) {
                if (!IsValid(_units.all[unitId], group)) {
                    continue;
                }
                
                closestTarget = GetClosestTargetAtAttackRange(_units.all[unitId], closestTarget);
            }
            
            target = closestTarget;
            return target != null;
        }
        
        private ITarget GetClosestTargetAtAttackRange(ITarget target, ITarget current) {
            float distance = Vector3.Distance(target.position, _model.position);
            
            if (distance > _model.weapon.config.attackRadius) {
                return current;
            }
            
            if (current == null || distance < Vector3.Distance(current.position, _model.position)) {
                current = target;
            }
            
            return current;
        }
        
        private bool IsValid(UnitModel target, GroupType group) {
            if (target.group == group) {
                return false;
            }
            
            if(target.currentHealth <= 0) {
                return false;
            }
            
            return true;
        }
    }
}