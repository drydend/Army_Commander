using MVC.Bind;
using ProjectInput.Models;
using Reactivity.Fields;
using UnityEngine;

namespace ProjectInput.Binds {
    public class InputBind : Binder<InputModel> {
        protected override void Bind(InputModel model) {
            model.hasInput = new Observed<bool>();
            model.enabled = new Observed<bool>(true);
            model.stickVisibility = new Observed<bool>(true);
            
            model.onMoveStart = new InputListener();
            model.onMove = new InputListener<Vector2, float>();
            model.onMoveFinish = new InputListener();
            model.clearInput = new InputListener();
        }
    }
}