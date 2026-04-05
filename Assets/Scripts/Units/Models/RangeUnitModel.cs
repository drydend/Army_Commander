using Bullets.Models;
using Reactivity.Fields;
using Units.Views;
using Weapon.Models;

namespace Units.Models {
    public class RangeUnitModel : UnitModel, IBulletEmitter {
        public RangeUnitConfig rangeConfig;
        public WeaponModel weapon;
        public Observed<State> state;
        public bool attackCompleted;
        public InputListener shootCompleted;
        
        public enum State {
            Idle = 0,
            Move = 1,
            Attack = 2,
            Dead = 3,
        }
    }
}