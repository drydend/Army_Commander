using MVC;
using Reactivity.Fields;

namespace Loader.Models {
    public class LoaderModel : IDependency {
        public InputListener open;
        public InputListener openCompleted;
        public InputListener close;
    }
}