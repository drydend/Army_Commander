using System;
using MVC.Bind;
using MVC.Contexts;
using Reactivity.Fields;
using Units.Models;
using Units.Views;
using Units.Views.Pools;

namespace Units.Binds {
    public class UnitsBind : Binder<UnitsModel> {
        private readonly UnitsViewPool _units;
        
        public UnitsBind() {
            ProjectContext.data.Get(out _units);
        }
        
        protected override void Bind(UnitsModel model) {
            model.all = new ObservedList<UnitModel>(_units.units.Length);
            
            for (int unitId = 0; unitId < _units.units.Length; unitId++) {
                model.all.Add(new UnitBind(_units.units[unitId]).Bind());
            }
        }
    }
}