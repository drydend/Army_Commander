using Barracks.Views;
using Buildings.Models;
using Reactivity.Fields;

namespace Barracks.Models {
    public class BarrackModel : BuildingModel {
        public BarrackConfig config;
        public Observed<float> timeLeft;
        
        public InputListener onSpawn;
    }
}