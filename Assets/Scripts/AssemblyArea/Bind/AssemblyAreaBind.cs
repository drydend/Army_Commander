using System.Collections.Generic;
using AssemblyArea.Models;
using AssemblyArea.Views;
using Buildings.Binds;
using Reactivity.Fields;
using UnityEngine;

namespace AssemblyArea.Bind {
    public class AssemblyAreaBind : BuildingBind<AssemblyAreaModel> {
        private readonly AssemblyAreaView _view;
        
        public AssemblyAreaBind(AssemblyAreaView view) : base(view) {
            _view = view;
        }
        
        protected override void Bind(AssemblyAreaModel model) {
            base.Bind(model);
            
            model.areaLevel = new Observed<int>(0);
            
            model.emptySpawnPoints = new List<Transform>();
            
            model.levels = _view.levels;
        }
    }
}