using UnityEngine;

namespace Units.Views.Pools {
    public class UnitsGroupView : View {
        [field: SerializeField]
        public UnitView[] units;
        
        public void SetGroupId(int id) {
            for (int unitId = 0; unitId < units.Length; unitId++) {
                units[unitId].SetGroup(id);
            }
        }
    }
}