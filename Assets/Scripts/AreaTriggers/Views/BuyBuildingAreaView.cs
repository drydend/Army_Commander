using AreaTriggers.Models;
using Buildings.Models;
using Buildings.Views;
using DG.Tweening;
using Economy;
using MVC.Contexts;
using MVC.Loop;
using Player.Views;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AreaTriggers.Views {
    public class BuyBuildingAreaView : View, IUnload {
        [field: SerializeField]
        public MoneyLink price { get; private set; }
        
        [field: SerializeField]
        public BuildingView building { get; private set; }
        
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
        
        private BuyBuildingAreaModel _model;
        
        public void Construct(BuyBuildingAreaModel model) {
            _model = model;
            
            OnMoneyCountChanged();
            OnBuildingStateChanged();
            _model.targetMoney.AddListener(OnMoneyCountChanged);
            _model.storage.AddListener(OnMoneyCountChanged);
            _model.building.state.AddListener(OnBuildingStateChanged);
        }
        
        public void Unload() {
            _model.targetMoney.RemoveListener(OnMoneyCountChanged);
            _model.storage.RemoveListener(OnMoneyCountChanged);
            _model.building.state.RemoveListener(OnBuildingStateChanged);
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
        
        private void OnBuildingStateChanged() {
            if (_model.building.state.value == BuildingModel.State.Inactive) {
                gameObject.SetActive(true);
            } else {
                gameObject.SetActive(false);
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