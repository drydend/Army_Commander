using System;
using Behaviour.Nodes;
using Global;
using MVC.Controllers;
using MVC.Loop;
using Units.Controllers.Strategies;
using Units.Models;
using UnityEngine;

namespace Units.Controllers.Behaviour {
    public class RangeUnitBehaviourController : IController, IBeginPlay, ITick, IUnload {
        private readonly RangeUnitModel _model;
        private BehaviourTree _tree;
        
        public RangeUnitBehaviourController(RangeUnitModel model) {
            _model = model;
        }
        
        public void BeginPlay() => _tree = CreateBehaviourTree();
        
        public void Unload() => _tree = null;
        
        public void Tick() {
            if (_model.state.value == RangeUnitModel.State.Dead) {
                return;
            }
            
            if (_tree == null) {
                return;
            }
            
            _tree.Process();
        }
        
        private BehaviourTree CreateBehaviourTree() {
            BehaviourTree root = new BehaviourTree();
            
            Selector selector = new Selector();
            
            Sequence attackSequence = new Sequence(abortType: AbortType.LowerPriority);
            
            attackSequence.AddChild(new AbortCondition(HasAttackTarget));
            attackSequence.AddChild(new Leaf(new RangeUnitFollowStrategy(_model, _model.weapon.config.attackRadius)));
            attackSequence.AddChild(new Condition(CanAttackTarget));
            attackSequence.AddChild(new Leaf(new UnitRotateTowardsTargetStrategy(_model)));
            attackSequence.AddChild(new Leaf(new RangeUnitAttackStrategy(_model)));
            
            Sequence idleSequence = new Sequence(abortType: AbortType.LowerPriority);
            idleSequence.AddChild(new Leaf(new UnitMoveToStartPositionStrategy(_model)));
            idleSequence.AddChild(new Leaf(new UnitRotateToDefaultDirection(_model)));
            idleSequence.AddChild(new Leaf(new RangeUnitIdleStrategy(_model)));
            
            selector.AddChild(attackSequence);
            selector.AddChild(idleSequence);
            
            root.AddChild(selector);
            
            return root;
        }
        
        private bool HasAttackTarget() {
            if (_model.target.value == null) {
                return false;
            }
            
            if (_model.target.value is not IDamageable damageable) {
                return false;
            }
            
            return true;
        }
        
        private bool CanAttackTarget() {
            if (_model.target.value == null) {
                return false;
            }
            
            if (_model.target.value is not IDamageable damageable) {
                return false;
            }
            
            return Vector3.Distance(_model.position, _model.target.value.position) < _model.weapon.config.attackRadius;
        }
    }
}