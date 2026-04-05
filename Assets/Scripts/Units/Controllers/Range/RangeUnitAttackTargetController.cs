using Global;
using Level.Model;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Loop;
using Player.Models;
using Units.Models;
using UnityEngine;

namespace Units.Controllers.Range {
    public class RangeUnitAttackTargetController : IController, ITick {
        private readonly RangeUnitModel _model;
        private readonly PlayerModel _player;
        private readonly UnitsModel _units;
        private readonly LevelModel _level;
        
        public RangeUnitAttackTargetController(RangeUnitModel model) {
            _model = model;
            ProjectContext.data.Get(out _player);
            ProjectContext.data.Get(out _units);
            ProjectContext.data.Get(out _level);
        }
        
        public void Tick() {
            if (_level.playState.value == LevelModel.PlayState.Idle) {
                if (_model.group == GroupType.Enemy) {
                    TryGetPlayerInSpawnRange(out ITarget target);
                    _model.target.Set(target);
                }
            } else {
                if (_model.group == GroupType.Enemy) {
                    TryGetTargetAtAttackRange(_model.group, out ITarget target);
                    _model.target.Set(target);
                } else {
                    TryGetTarget(_model.group, out ITarget target);
                    _model.target.Set(target);
                }
            }
        }
        
        private bool TryGetPlayerInSpawnRange(out ITarget target) {
            target = null;
            
            if (!IsValid(_player)) {
                return false;
            }
            
            float distanceToSpawn = Vector3.Distance(_player.position, _model.spawnPosition.position);
            
            if (distanceToSpawn > _model.rangeConfig.detectionRadius) {
                return false;
            }
            
            float distanceToUnit = Vector3.Distance(_player.position, _model.position);
            
            if (distanceToUnit > _model.weapon.config.attackRadius) {
                return false;
            }
            
            target = _player;
            return true;
        }
        
        private bool TryGetTarget(GroupType group, out ITarget target) {
            ITarget closestTarget = null;
            
            for (int unitId = 0; unitId < _units.all.count; unitId++) {
                if (!IsValid(_units.all[unitId], group)) {
                    continue;
                }
                
                closestTarget = GetClosestTarget(_units.all[unitId], closestTarget);
            }
            
            target = closestTarget;
            return target != null;
        }
        
        private bool TryGetTargetAtAttackRange(GroupType group, out ITarget target) {
            ITarget closestTarget = null;
            
            for (int unitId = 0; unitId < _units.all.count; unitId++) {
                if (!IsValid(_units.all[unitId], group)) {
                    continue;
                }
                
                closestTarget = GetClosestTargetAtAttackRange(_units.all[unitId], closestTarget);
            }
            
            if (IsValid(_player)) {
                closestTarget = GetClosestTargetAtAttackRange(_player, closestTarget);
            }
            
            target = closestTarget;
            return target != null;
        }
        
        private ITarget GetClosestTarget(ITarget target, ITarget current) {
            float distanceSqr = (target.position - _model.position).sqrMagnitude;
            
            if (current == null || distanceSqr < (current.position - _model.position).sqrMagnitude) {
                current = target;
            }
            
            return current;
        }
        
        private ITarget GetClosestTargetAtAttackRange(ITarget target, ITarget current) {
            float distance = Vector3.Distance(target.position, _model.position);
            
            if (distance > _model.rangeConfig.detectionRadius) {
                return current;
            }
            
            if (current == null || distance < Vector3.Distance(current.position, _model.position)) {
                current = target;
            }
            
            return current;
        }
        
        
        private bool IsValid(PlayerModel player) {
            if (player.state.value == PlayerModel.State.Dead) {
                return false;
            }
            
            return true;
        }
        
        private bool IsValid(UnitModel target, GroupType group) {
            if (target.group == group) {
                return false;
            }
            
            if (target.currentHealth <= 0) {
                return false;
            }
            
            return true;
        }
    }
}