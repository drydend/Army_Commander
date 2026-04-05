using Economy;
using MVC;
using Reactivity.Fields;
using UnityEngine;

namespace Coins.Models {
    public class CoinModel : IDependency {
        public Transform transform;
        public Money value;
        public Observed<State> state;
        
        public enum State {
            Drop,
            Landed,
            FlingsToTarget,
            Collected,
        }
    }
}