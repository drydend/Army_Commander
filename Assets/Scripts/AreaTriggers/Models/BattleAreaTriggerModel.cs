using MVC;
using Reactivity.Fields;

namespace AreaTriggers.Models {
    public class BattleAreaTriggerModel : IDependency {
        public float timeToStartDelay;
        public Observed<float> timeToStartLeft;
        
        public InputListener onPlayerEnter;
        public InputListener onPlayerExit;
    }
}