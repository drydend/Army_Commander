using MVC.Bind;
using Units.Models;
using Units.Views;

namespace Units.Binds {
    public class UnitBind : Binder<UnitModel> {
        private readonly UnitView _view;
        
        public UnitBind(UnitView view) {
            _view = view;
        }
        
        protected override UnitModel New() {
            switch (_view) {
                case RangeUnitView rangeUnitView: return new RangeUnitBind(rangeUnitView, rangeUnitView.transform.position).Bind(); break;
            }
            
            return null;
        }
    }
}