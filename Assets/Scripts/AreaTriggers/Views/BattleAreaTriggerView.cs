using System;
using AreaTriggers.Models;
using DG.Tweening;
using Level.Model;
using MVC;
using MVC.Contexts;
using MVC.Loop;
using MVC.Views;
using Player.Views;
using UnityEngine;
using UnityEngine.UI;

namespace AreaTriggers.Views {
    public class BattleAreaTriggerView : View, IDependency, IGeneratedSceneContext, IApplyResolving, IUnload {
        [field: SerializeField]
        public ParticleSystem[] battleStartParticle { get; private set; }
        
        [field: SerializeField]
        public GameObject chargeState { get; private set; }
        
        [field: SerializeField]
        public GameObject battleState { get; private set; }
        
        [field: SerializeField]
        public Image fill { get; private set; }
        
        private BattleAreaTriggerModel _model;
        private LevelModel _level;
        
        public void ApplyResolving() {
            ProjectContext.data.Get(out _model);
            ProjectContext.data.Get(out _level);
            
            OnTimeChanged(_model.timeToStartDelay);
            _level.playState.AddListener(OnStateChanged);
            _model.timeToStartLeft.AddListener(OnTimeChanged);
        }
        
        public void Unload() {
            _level.playState.RemoveListener(OnStateChanged);
            _model.timeToStartLeft.RemoveListener(OnTimeChanged);
        }
        
        private void OnTriggerEnter(Collider other) {
            if (_model == null) {
                return;
            }
            
            if (other.TryGetComponent(out PlayerView player)) {
                _model.onPlayerEnter.Send();
            }
        }
        
        private void OnTriggerExit(Collider other) {
            if (_model == null) {
                return;
            }
            
            if (other.TryGetComponent(out PlayerView player)) {
                _model.onPlayerExit.Send();
            }
        }
        
        private void OnTimeChanged(float timeToStartLeft) {
            fill.fillAmount = 1 - Mathf.Clamp01(timeToStartLeft / _model.timeToStartDelay);
        }
        
        private void OnStateChanged(LevelModel.PlayState state) {
            if (state == LevelModel.PlayState.Battle) {
                chargeState.SetActive(false);
                battleState.SetActive(true);
                transform.DOKill();
                transform.localScale = Vector3.one;
                transform.DOPunchScale(Vector3.one * 0.2f, 0.2f, 1, 1).SetEase(Ease.OutBounce);
                
                for (int particleId = 0; particleId < battleStartParticle.Length; particleId++) {
                    ParticleSystem particle = battleStartParticle[particleId];
                    particle.Play();
                }
            } else {
                battleState.SetActive(false);
                chargeState.SetActive(true);
            }
        }
    }
}