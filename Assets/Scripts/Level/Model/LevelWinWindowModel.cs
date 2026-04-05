using MVC;
using Reactivity.Fields;

namespace Level.Model {
    public class LevelWinWindowModel : IDependency {
        public Observed<bool> isVisible;
        
        public InputListener restart;
    }
}