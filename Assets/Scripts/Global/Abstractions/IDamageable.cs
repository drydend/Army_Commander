using Reactivity.Fields;
using Units.Models;

namespace Global {
    public interface IDamageable {
        Observed<GroupType> group { get; set; }
        Observed<int> currentHealth { get; set; }
        InputListener<int> takeDamage { get; set; }
    }
}