using MVC;
using Reactivity.Fields;
using UnityEngine;

namespace ProjectInput.Models {
    public sealed class InputModel : IDependency {
        public Observed<bool> hasInput;
        public Observed<bool> enabled;
        public Observed<bool> stickVisibility;
        
        public InputListener onMoveStart;
        public InputListener<Vector2, float> onMove;
        public InputListener onMoveFinish;
        
        public InputListener clearInput;
    }
}