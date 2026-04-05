using Economy;
using MVC;
using Reactivity.Fields;
using UnityEngine;

namespace Buildings.Models {
    public class BuildingModel : IDependency {
        public View view;
        public Transform sourcePosition;
        
        public Observed<Money> cost;
        public Observed<State> state;
        
        public enum State {
            Inactive,
            Active,
        }
    }
}