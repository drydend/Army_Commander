using MVC;
using Reactivity.Fields;

namespace Level.Model {
    public class LevelModel : IDependency {
        public Observed<PlayState> playState;
        
        public enum PlayState {
            Idle,
            Battle,
        }
    }
}