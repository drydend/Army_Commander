using MVC;
using MVC.Contexts;
using MVC.Loop;
using MVC.Utilities;
using MVC.Views;
using Units.Models;
using UnityEngine;

namespace Units.Views.Pools {
    public class UnitsViewPool : View, IDependency, IApplyResolving, IGeneratedSceneContext {
        [field: SerializeField]
        public UnitView[] units;
        
        private UnitsModel _units;
        
        public void ApplyResolving() {
            ProjectContext.data.Get(out _units);
            
            for (int unitId = 0; unitId < _units.all.count; unitId++) {
                ConnectUnit(units[unitId], _units.all[unitId]);
            }
        }
        
        public void ConnectUnit(UnitView view, UnitModel model) {
            switch (view) {
                case RangeUnitView rangeUnitView: rangeUnitView.Construct(model as RangeUnitModel); break;
            }
            
            this.Connect(view);
        }
        
    #if UNITY_EDITOR
        [ContextMenu(InspectorNames.SOFT_RESET)]
        public override void Reset() {
            units = GetComponentsInChildren<UnitView>();
            
            for (int i = 0; i < units.Length; i++) {
                units[i].Reset();
            }
            
            UnitsGroupView[] groups = GetComponentsInChildren<UnitsGroupView>();
            
            for (int groupId = 0; groupId < groups.Length; groupId++) {
                groups[groupId].SetGroupId(groupId);
            }
            
            base.Reset();
        }
    #endif
    }
}