using MVC;
using PlayerLevel.Parameters;
using Reactivity.Fields;

namespace PlayerLevel.Models {
    public class PlayerLevelModel : IDependency {
        public PlayerParameters.LevelConfig[] levelConfigs;
        
        public Observed<int> level;
    }
}