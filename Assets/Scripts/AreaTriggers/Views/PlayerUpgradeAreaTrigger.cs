using System;
using AreaTriggers.Models;
using DG.Tweening;
using Economy;
using MVC;
using MVC.Contexts;
using MVC.Loop;
using MVC.Views;
using Player.Views;
using PlayerLevel.Models;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AreaTriggers.Views {
    public class PlayerUpgradeAreaTrigger : View, IApplyResolving, IUnload, IGeneratedSceneContext, IDependency {
        [field: SerializeField]
        public Transform goldMoneyTarget { get; private set; }
        
        [field: SerializeField]
        public Transform silverMoneyTarget { get; private set; }
        
        [field: SerializeField]
        public GameObject silver { get; private set; }
        
        [field: SerializeField]
        public TextMeshProUGUI countSilverLeft { get; private set; }
        
        [field: SerializeField]
        public GameObject gold { get; private set; }
        
        [field: SerializeField]
        public TextMeshProUGUI countGoldLeft { get; private set; }
        
        [field: SerializeField]
        public Image fill { get; private set; }
        
        private PlayerLevelModel _level;
        private PlayerUpgradeAreaTriggerModel _model;
        
        public void ApplyResolving() {
            ProjectContext.data.Get(out _level);
            ProjectContext.data.Get(out _model);
            
            OnMoneyCountChanged();
            OnCurrentLevelChanged();
            _model.targetMoney.AddListener(OnMoneyCountChanged);
            _model.storage.AddListener(OnMoneyCountChanged);
            _level.level.AddListener(OnCurrentLevelChanged);
        }
        
        public void Unload() {
            _model.targetMoney.RemoveListener(OnMoneyCountChanged);
            _model.storage.RemoveListener(OnMoneyCountChanged);
            _level.level.RemoveListener(OnCurrentLevelChanged);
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
        
        private void OnCurrentLevelChanged() {
            if (_level.IsMaxLevel()) {
                gameObject.SetActive(false);
            } else {
                gameObject.SetActive(true);
            }
        }
        
        private void OnMoneyCountChanged() {
            transform.DOKill();
            transform.localScale = Vector3.one;
            transform.DOPunchScale(Vector3.one * 0.2f, 0.15f, 1, 1).SetEase(Ease.OutBounce);
            
            float fillAmount = Mathf.Clamp01(_model.storage.value.TotalValue() / (float)_model.targetMoney.value.TotalValue());
            this.fill.fillAmount = fillAmount;
            
            int goldLeft = _model.targetMoney.value.gold - _model.storage.value.gold;
            gold.SetActive(_model.targetMoney.value.type.HasFlag(MoneyType.Gold) && goldLeft > 0);
            countGoldLeft.text = Mathf.Max(0, goldLeft).ToString();
            
            int silverLeft = _model.targetMoney.value.silver - _model.storage.value.silver;
            silver.SetActive(_model.targetMoney.value.type.HasFlag(MoneyType.Silver) && silverLeft > 0);
            countSilverLeft.text = Mathf.Max(0, silverLeft).ToString();
        }
    }
}